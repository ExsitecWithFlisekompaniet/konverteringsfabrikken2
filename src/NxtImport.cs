using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Web.Script.Serialization;

namespace Konverteringsfabrikken
{
    /// <summary>Et felt i input-typen til en NXT-tabell (fra introspeksjon av &lt;Tabell&gt;_Input). Type er GraphQL-typen, f.eks. Int, Decimal, String.</summary>
    public class NxtInputFelt
    {
        public string Navn;
        public string Type;
    }

    /// <summary>
    /// Skjemaet til én tabell i Visma Business NXT, slik fabrikken trenger det for å skrive (fra 1.63).
    /// Kolonnene finnes med useModel (sqlName → identifier), og feltene som kan skrives, med introspeksjon av &lt;Identifier&gt;_Input.
    /// Mapping-filene beholder SQL-navnene fra Visma Business (Maal), så samme mapping brukes for VB og NXT.
    /// </summary>
    public class NxtTabell
    {
        public string Identifikator;
        public long TabellNr;
        /// <summary>SQL-navn (som i Visma Business, f.eks. CustNo) → identifier i NXT-modellen (f.eks. CustomerNo).</summary>
        public Dictionary<string, string> SqlTilIdentifikator = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        /// <summary>Feltene i &lt;Identifier&gt;_Input, etter navn. Null når introspeksjon ikke er tilgjengelig.</summary>
        public Dictionary<string, NxtInputFelt> Input;
        /// <summary>Primærnøkkelen i GraphQL-navn (f.eks. orderNo, lineNo), fra primaryKeys i useModel. Brukes til å huske og slette det importen laget (fra 1.65).</summary>
        public List<string> Primaer = new List<string>();

        /// <summary>Navnet på tabellen i GraphQL, f.eks. associate.</summary>
        public string Felt { get { return NxtImport.SmaaForbokstav(Identifikator); } }
        /// <summary>Input-typen fra introspeksjonen: &lt;Identifier&gt;_Insert_Input for tabeller med flere primærnøkler, ellers &lt;Identifier&gt;_Input.</summary>
        public string InputTypeNavn;
        public string InputType { get { return InputTypeNavn ?? Identifikator + "_Input"; } }

        /// <summary>Om kolonnen finnes i NXT-modellen, men ikke kan skrives (typisk en primærnøkkel som NXT tildeler selv, f.eks. orderNo).</summary>
        public bool TildelesAvNxt(string sqlNavn)
        {
            string id;
            return Input != null && SqlTilIdentifikator.TryGetValue(sqlNavn, out id) && !Input.ContainsKey(id);
        }

        /// <summary>Feltet en Visma Business-kolonne skrives til i NXT. Null med en grunn når kolonnen ikke finnes eller ikke kan skrives.</summary>
        public NxtInputFelt FeltFor(string sqlNavn, string overstyrt, out string grunn)
        {
            grunn = null;
            string id = overstyrt;
            if (string.IsNullOrEmpty(id) && !SqlTilIdentifikator.TryGetValue(sqlNavn, out id)) { grunn = Sprak.T("finnes ikke i {0} i Visma NXT", Identifikator); return null; }
            if (Input != null)
            {
                NxtInputFelt f;
                if (Input.TryGetValue(id, out f)) return f;
                grunn = Sprak.T("kan ikke skrives via API-et ({0} er ikke i {1})", NxtImport.SmaaForbokstav(id), InputType);
                return null;
            }
            return new NxtInputFelt { Navn = NxtImport.SmaaForbokstav(id), Type = null };
        }
    }

    /// <summary>
    /// Import til Visma Business NXT med GraphQL (fra 1.63). Leser kilden og transformerer som <see cref="Motor.KjorSteg"/>,
    /// men skriver med &lt;tabell&gt;_create i stedet for SqlBulkCopy. NXT har ingen transaksjoner: rader som er sendt, blir liggende.
    /// Prøvekjøring sender derfor ingenting – den kontrollerer bare radene mot skjemaet i NXT.
    /// Kilde: docs.vismasoftware.no/businessnxtapi (Inserts, Model information, Pagination, Errors).
    /// </summary>
    /// <summary>En nøkkelkolonne som Visma NXT tildeler selv (f.eks. ordrenummeret). Nummeret NXT gir, lagres i nummerkart_nxt_SERIE.csv
    /// mot M3-nøkkelen, så linjene (som bruker nummer:SERIE) kan kobles til riktig hode (fra 1.64).</summary>
    public class ReturNokkel
    {
        public KolonneDef Kolonne;
        public string Serie;
        /// <summary>Feltet i NXT som gir det tildelte nummeret, f.eks. orderNo.</summary>
        public string Felt;
        /// <summary>Transformasjonene før nummer:SERIE, som gir M3-nøkkelen (f.eks. trim).</summary>
        public string ForKjede;
    }

    public class NxtImport
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        /// <summary>Rader per mutasjon. NXT avbryter forespørsler som tar over 30 sekunder.</summary>
        public const int Batch = 100;
        /// <summary>Rader per side når eksisterende nøkler leses.</summary>
        public const int Side = 5000;

        private readonly Innstillinger inn;
        private readonly Transformasjoner tf;
        private readonly Motor motor;
        private readonly NxtKlient klient;
        private string token;
        private Dictionary<string, long> tabeller;
        private Dictionary<string, List<long>> tabellPk = new Dictionary<string, List<long>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, NxtTabell> skjemaer = new Dictionary<string, NxtTabell>(StringComparer.OrdinalIgnoreCase);
        private readonly List<StegDef> alleSteg;
        /// <summary>Feltene i steget som kjører (GraphQL-navn → felt), så typen kan rettes når NXT avviser en verdi (fra 1.66).</summary>
        private Dictionary<string, NxtInputFelt> planFelt;
        private readonly Dictionary<string, bool> tildelt = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        public NxtImport(Innstillinger inn, Transformasjoner tf) : this(inn, tf, null) { }

        /// <summary><paramref name="alleSteg"/>: alle stegene, så linjesteg finner hodesteget som eier en nummerserie (fra 1.64).</summary>
        public NxtImport(Innstillinger inn, Transformasjoner tf, List<StegDef> alleSteg)
        {
            this.alleSteg = alleSteg ?? new List<StegDef>();
            this.inn = inn;
            this.tf = tf;
            motor = new Motor(inn, tf);
            if (tf != null) tf.VbOppslag = null;   // vboppslag (1.90) leser Visma Business, som ikke finnes når Til system er NXT
            klient = new NxtKlient(inn);
        }

        public long FirmaId { get { return long.Parse(inn.NxtFirmaId.Trim(), CultureInfo.InvariantCulture); } }

        // ------------------------------------------------------------------ rene hjelpefunksjoner (testes uten nett)

        public static string SmaaForbokstav(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToLowerInvariant(s[0]) + s.Substring(1);
        }

        /// <summary>Om steget kan kjøres mot Visma NXT (har NxtTabell i mapping-filen).</summary>
        public static bool StoetterNxt(StegDef s) { return s != null && !string.IsNullOrWhiteSpace(s.NxtTabell); }

        /// <summary>Mutasjonen for én batch, med variablene $cid (firma) og $v (radene).</summary>
        public static string Mutasjon(NxtTabell t, string svarFelt)
        {
            return "mutation ($cid: Int!, $v: [" + t.InputType + "!]!) { useCompany(no: $cid) { " + t.Felt
                + "_create(values: $v, onError: FAIL_ROW) { affectedRows items { " + svarFelt + " } } } }";
        }

        /// <summary>Spørringen som leser eksisterende nøkler, én side om gangen.</summary>
        public static string NokkelSporring(NxtTabell t, IList<string> felt, long firma, string etter)
        {
            return "query { useCompany(no: " + firma.ToString(CultureInfo.InvariantCulture) + ") { " + t.Felt + "(first: " + Side
                + (string.IsNullOrEmpty(etter) ? "" : ", after: " + new JavaScriptSerializer().Serialize(etter))
                + ") { pageInfo { hasNextPage endCursor } items { " + string.Join(" ", felt) + " } } } }";
        }

        /// <summary>Gjør en verdi fra transformasjonene om til riktig JSON-type for feltet. Null = feltet sendes ikke.</summary>
        public static object TilNxt(object v, NxtInputFelt f)
        {
            if (v == null || v == DBNull.Value) return null;
            string type = f == null ? null : f.Type;
            if (type == null)
            {
                if (v is string) return v;
                if (v is DateTime) return Dato((DateTime)v);
                return v;
            }
            string tekst = v is string ? ((string)v).Trim() : null;
            if (ErHeltall(type))
            {
                if (tekst != null && tekst.Length == 0) return null;
                if (v is DateTime) return Dato((DateTime)v);
                decimal d;
                if (tekst != null)
                {
                    if (!decimal.TryParse(tekst.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                        throw new FormatException(T("«{0}» er ikke et tall ({1} er {2})", tekst, f.Navn, type));
                }
                else d = Convert.ToDecimal(v, CultureInfo.InvariantCulture);
                if (d != decimal.Truncate(d)) throw new FormatException(T("{0} må være et heltall, fikk {1}", f.Navn, d.ToString(CultureInfo.InvariantCulture)));
                return (long)d;
            }
            if (ErDesimal(type))
            {
                if (tekst != null && tekst.Length == 0) return null;
                decimal d;
                if (tekst != null)
                {
                    if (!decimal.TryParse(tekst.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                        throw new FormatException(T("«{0}» er ikke et tall ({1} er {2})", tekst, f.Navn, type));
                    return d;
                }
                return Convert.ToDecimal(v, CultureInfo.InvariantCulture);
            }
            if (type == "Boolean")
            {
                if (v is bool) return v;
                string b = (tekst ?? Transformasjoner.Tekst(v)).Trim().ToLowerInvariant();
                if (b.Length == 0) return null;
                return b == "1" || b == "true" || b == "ja" || b == "yes" || b == "j" || b == "y";
            }
            return v is DateTime ? ((DateTime)v).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : Transformasjoner.Tekst(v);
        }

        /// <summary>Leser felt og type fra NXTs melding om en variabel med feil type, f.eks.
        /// «Variable '$v[0].countryNo' is invalid. Unable to convert '578' to 'Int'» → countryNo, Int.</summary>
        public static bool LesTypeFeil(string melding, out string felt, out string type)
        {
            felt = type = null;
            if (melding == null) return false;
            var m = System.Text.RegularExpressions.Regex.Match(melding, @"\$v\[\d+\]\.(\w+)'?\s+is invalid.*?to '(\w+)'");
            if (!m.Success) return false;
            felt = m.Groups[1].Value; type = m.Groups[2].Value;
            return true;
        }

        private static long Dato(DateTime d) { return d.Year * 10000L + d.Month * 100 + d.Day; }
        private static bool ErHeltall(string type) { return type == "Int" || type == "Long" || type == "Short" || type == "Byte" || type.StartsWith("Int", StringComparison.Ordinal) || type.StartsWith("UInt", StringComparison.Ordinal); }
        private static bool ErDesimal(string type) { return type == "Decimal" || type == "Float" || type == "Double"; }

        /// <summary>Resultatet av én batch: hvilke rader (indeks i batchen) som feilet, og hvorfor.</summary>
        public class BatchSvar
        {
            public int Lagret;
            public Dictionary<int, string> Feil = new Dictionary<int, string>();
            /// <summary>items fra svaret (null for rader som feilet), til numrene NXT tildelte.</summary>
            public IList Items;
            public Dictionary<int, string> FeilFelt = new Dictionary<int, string>();
            /// <summary>Feil som ikke gjelder én rad (hele forespørselen feilet).</summary>
            public string Felles;
        }

        /// <summary>Tolker svaret på <see cref="Mutasjon"/> for en batch på <paramref name="antall"/> rader.</summary>
        public static BatchSvar TolkBatchSvar(string json, string tabellFelt, int antall)
        {
            var res = new BatchSvar();
            Dictionary<string, object> svar = null;
            try { svar = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(json); } catch (Exception) { }
            if (svar == null) { res.Felles = T("uventet svar fra Visma NXT: {0}", Kort(json)); return res; }

            var felles = new List<string>();
            object f;
            if (svar.TryGetValue("errors", out f) && f is IEnumerable)
                foreach (var e in (IEnumerable)f)
                {
                    var d = e as Dictionary<string, object>;
                    if (d == null) continue;
                    object m, sti;
                    string melding = d.TryGetValue("message", out m) && m != null ? m.ToString() : "?";
                    int indeks = -1; string felt = null;
                    if (d.TryGetValue("path", out sti) && sti is IEnumerable && !(sti is string))
                    {
                        var deler = ((IEnumerable)sti).Cast<object>().Select(x => x == null ? "" : x.ToString()).ToList();
                        for (int i = 0; i < deler.Count; i++)
                        {
                            if (deler[i].StartsWith("values/", StringComparison.Ordinal))
                            {
                                int n;
                                if (int.TryParse(deler[i].Substring(7), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) indeks = n;
                                if (i + 1 < deler.Count) felt = deler[i + 1];
                            }
                        }
                    }
                    if (indeks >= 0 && indeks < antall)
                    {
                        string fra;
                        res.Feil[indeks] = res.Feil.TryGetValue(indeks, out fra) ? fra + " | " + melding : melding;
                        if (felt != null && !res.FeilFelt.ContainsKey(indeks)) res.FeilFelt[indeks] = felt;
                    }
                    else felles.Add(melding);
                }

            object data, firma, opprett, rader, lagret;
            var dd = svar.TryGetValue("data", out data) ? data as Dictionary<string, object> : null;
            var fd = dd != null && dd.TryGetValue("useCompany", out firma) ? firma as Dictionary<string, object> : null;
            var od = fd != null && fd.TryGetValue(tabellFelt + "_create", out opprett) ? opprett as Dictionary<string, object> : null;
            if (od == null)
            {
                // Hele forespørselen feilet: ingen rader er lagret
                res.Felles = felles.Count > 0 ? string.Join(" | ", felles) : (res.Feil.Count > 0 ? null : T("Visma NXT lagret ingen rader og ga ingen feilmelding."));
                if (res.Felles == null) res.Felles = T("Visma NXT lagret ingen rader.");
                return res;
            }
            var liste = od.TryGetValue("items", out rader) ? rader as IList : null;
            res.Items = liste;
            for (int i = 0; i < antall; i++)
            {
                bool mangler = liste == null ? false : (i >= liste.Count || liste[i] == null);
                if (mangler && !res.Feil.ContainsKey(i)) res.Feil[i] = felles.Count > 0 ? string.Join(" | ", felles) : T("Raden ble ikke lagret i Visma NXT.");
            }
            res.Lagret = od.TryGetValue("affectedRows", out lagret) && lagret != null ? Convert.ToInt32(lagret, CultureInfo.InvariantCulture) : antall - res.Feil.Count;
            if (felles.Count > 0 && res.Feil.Count == 0) res.Felles = string.Join(" | ", felles);
            return res;
        }

        private static string Kort(string s)
        {
            if (s == null) return "";
            s = s.Replace("\r", " ").Replace("\n", " ").Trim();
            return s.Length > 300 ? s.Substring(0, 300) + " …" : s;
        }

        // ------------------------------------------------------------------ mot API-et

        private Dictionary<string, object> Kjor(string sporring, Dictionary<string, object> variabler)
        {
            if (token == null) token = klient.HentToken();
            string tekst;
            int status = klient.Post(sporring, variabler, token, out tekst);
            if (status == 401) { token = klient.HentToken(); status = klient.Post(sporring, variabler, token, out tekst); }
            if (status == 401 || status == 403)
                throw new InvalidOperationException(T("Visma NXT: API-et avviste tilgangen (HTTP {0}). Sjekk at tjenesteappen er godkjent for Business NXT GraphQL Service API.", status));
            if (status == 429) { Thread.Sleep(5000); status = klient.Post(sporring, variabler, token, out tekst); }
            Dictionary<string, object> svar = null;
            try { svar = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Deserialize<Dictionary<string, object>>(tekst); } catch (Exception) { }
            if (svar == null) throw new InvalidOperationException(T("Visma NXT: API-et svarte HTTP {0}: {1}", status, Kort(tekst)));
            svar["_tekst"] = tekst;
            return svar;
        }

        private static string Feilmeldinger(Dictionary<string, object> svar)
        {
            object f;
            if (!svar.TryGetValue("errors", out f) || !(f is IEnumerable)) return null;
            var l = new List<string>();
            foreach (var e in (IEnumerable)f)
            {
                var d = e as Dictionary<string, object>; object m;
                if (d != null && d.TryGetValue("message", out m) && m != null) l.Add(m.ToString());
            }
            return l.Count == 0 ? null : string.Join(" | ", l);
        }

        private static object Sti(Dictionary<string, object> d, params string[] sti)
        {
            object o = d;
            foreach (var s in sti)
            {
                var dd = o as Dictionary<string, object>;
                if (dd == null || !dd.TryGetValue(s, out o)) return null;
            }
            return o;
        }

        /// <summary>Leser skjemaet til tabellen fra NXT (useModel og introspeksjon). Huskes for resten av kjøringen.</summary>
        public NxtTabell Skjema(string identifikator)
        {
            NxtTabell t;
            if (skjemaer.TryGetValue(identifikator, out t)) return t;

            if (tabeller == null)
            {
                // primaryKeys gir kolonnenumrene i primærnøkkelen (fra 1.65). Avvises feltet, leses tabellene uten.
                var svar = Kjor("query { useModel { tables { tableNo identifier primaryKeys } } }", null);
                var liste = Sti(svar, "data", "useModel", "tables") as IList;
                if (liste == null)
                {
                    svar = Kjor("query { useModel { tables { tableNo identifier } } }", null);
                    liste = Sti(svar, "data", "useModel", "tables") as IList;
                }
                if (liste == null) throw new InvalidOperationException(T("Visma NXT: kunne ikke lese tabellene i datamodellen: {0}", Feilmeldinger(svar) ?? Kort((string)svar["_tekst"])));
                tabeller = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                foreach (var o in liste)
                {
                    var d = o as Dictionary<string, object>; object id, nr;
                    if (d != null && d.TryGetValue("identifier", out id) && id != null && d.TryGetValue("tableNo", out nr) && nr != null)
                    {
                        tabeller[id.ToString()] = Convert.ToInt64(nr, CultureInfo.InvariantCulture);
                        object pk;
                        if (d.TryGetValue("primaryKeys", out pk) && pk is IList)
                            tabellPk[id.ToString()] = ((IList)pk).Cast<object>().Where(x => x != null).Select(x => Convert.ToInt64(x, CultureInfo.InvariantCulture)).ToList();
                    }
                }
            }
            // NxtTabell kan ha alternativer skilt med |, f.eks. "StockBalance|WarehouseBalance": første som finnes, brukes (fra 1.64)
            long tabellNr = 0;
            string funnet = null;
            foreach (var alt in identifikator.Split('|').Select(x => x.Trim()).Where(x => x.Length > 0))
                if (tabeller.TryGetValue(alt, out tabellNr)) { funnet = tabeller.Keys.First(k => string.Equals(k, alt, StringComparison.OrdinalIgnoreCase)); break; }
            if (funnet == null)
            {
                var lik = Lignende(identifikator, tabeller.Keys);
                throw new InvalidOperationException(T("Tabellen {0} finnes ikke i datamodellen i Visma NXT. Sjekk NxtTabell i mapping-filen.", identifikator)
                    + (lik.Count > 0 ? " " + T("Lignende tabeller i NXT: {0}", string.Join(", ", lik)) : ""));
            }
            t = new NxtTabell { Identifikator = funnet, TabellNr = tabellNr };

            var kol = Kjor("query { useModel { columns(tableNo: " + tabellNr.ToString(CultureInfo.InvariantCulture) + ") { columnNo identifier sqlName } } }", null);
            var kl = Sti(kol, "data", "useModel", "columns") as IList;
            if (kl == null) throw new InvalidOperationException(T("Visma NXT: kunne ikke lese kolonnene i {0}: {1}", t.Identifikator, Feilmeldinger(kol) ?? Kort((string)kol["_tekst"])));
            var kolonneId = new Dictionary<long, string>();
            foreach (var o in kl)
            {
                var d = o as Dictionary<string, object>; object id, sql, nr;
                if (d != null && d.TryGetValue("identifier", out id) && id != null && d.TryGetValue("columnNo", out nr) && nr != null)
                    kolonneId[Convert.ToInt64(nr, CultureInfo.InvariantCulture)] = id.ToString();
                if (d != null && d.TryGetValue("identifier", out id) && id != null && d.TryGetValue("sqlName", out sql) && sql != null && !t.SqlTilIdentifikator.ContainsKey(sql.ToString()))
                    t.SqlTilIdentifikator[sql.ToString()] = id.ToString();
            }
            List<long> pkNr;
            if (tabellPk.TryGetValue(funnet, out pkNr))
                foreach (var n in pkNr) { string id; if (kolonneId.TryGetValue(n, out id)) t.Primaer.Add(SmaaForbokstav(id)); }

            // Introspeksjon av input-typen gir navn og type på feltene som kan skrives. Er den ikke tilgjengelig,
            // brukes identifier med liten forbokstav og typen fra verdien.
            try
            {
                IList felt = null;
                foreach (var navnType in new[] { t.Identifikator + "_Insert_Input", t.Identifikator + "_Input" })
                {
                    var it = Kjor("query { __type(name: \"" + navnType + "\") { inputFields { name type { name kind ofType { name kind ofType { name kind } } } } } }", null);
                    felt = Sti(it, "data", "__type", "inputFields") as IList;
                    if (felt != null) { t.InputTypeNavn = navnType; break; }
                }
                if (felt != null)
                {
                    t.Input = new Dictionary<string, NxtInputFelt>(StringComparer.OrdinalIgnoreCase);
                    foreach (var o in felt)
                    {
                        var d = o as Dictionary<string, object>; object navn;
                        if (d == null || !d.TryGetValue("name", out navn) || navn == null) continue;
                        t.Input[navn.ToString()] = new NxtInputFelt { Navn = navn.ToString(), Type = TypeNavn(d.ContainsKey("type") ? d["type"] as Dictionary<string, object> : null) };
                    }
                }
                else Logg.Advarsel("  " + T("Visma NXT ga ikke feltlisten for {0}. Feltnavnene utledes fra datamodellen.", t.InputType));
            }
            catch (Exception ex) { Logg.Advarsel("  " + T("Visma NXT ga ikke feltlisten for {0} ({1}). Feltnavnene utledes fra datamodellen.", t.InputType, ex.Message)); }

            skjemaer[identifikator] = t;
            return t;
        }

        /// <summary>Tabellene i NXT som har et av ordene i navnet (CamelCase-ordene i alternativene), til feilmeldingen når tabellen ikke finnes.</summary>
        public static List<string> Lignende(string identifikator, IEnumerable<string> tabeller)
        {
            var ord = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var alt in identifikator.Split('|'))
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(alt, "[A-Z][a-z]+|[A-Z]+(?![a-z])"))
                    if (m.Value.Length >= 4) ord.Add(m.Value);
            return tabeller.Where(n => ord.Any(o => n.IndexOf(o, StringComparison.OrdinalIgnoreCase) >= 0)).OrderBy(n => n).Take(20).ToList();
        }

        /// <summary>Delene av en transformasjonskjede, og nummerserien i den (nummer:SERIE), eller null.</summary>
        public static string Serie(string kjede)
        {
            if (string.IsNullOrEmpty(kjede)) return null;
            foreach (var d in kjede.Split('|'))
            {
                var x = d.Trim();
                if (x.StartsWith("nummer:", StringComparison.OrdinalIgnoreCase)) return x.Substring(7).Trim();
            }
            return null;
        }

        /// <summary>Kjeden med nummer:SERIE byttet med nxtnummer:SERIE (nummeret NXT tildelte), eller delen før nummer:SERIE.</summary>
        public static string ByttSerie(string kjede, string serie, bool forDelen)
        {
            var ut = new List<string>();
            foreach (var d in kjede.Split('|'))
            {
                var x = d.Trim();
                if (x.Equals("nummer:" + serie, StringComparison.OrdinalIgnoreCase))
                {
                    if (forDelen) break;
                    ut.Add("nxtnummer:" + serie);
                }
                else ut.Add(x);
            }
            return string.Join("|", ut);
        }

        /// <summary>Om nummerserien tildeles av NXT: hodesteget som har serien på nøkkelen, skriver til en tabell der nøkkelen ikke kan settes.</summary>
        private bool ErTildelt(string serie)
        {
            bool b;
            if (tildelt.TryGetValue(serie, out b)) return b;
            b = false;
            foreach (var eier in alleSteg.Where(StoetterNxt))
            {
                var k = eier.Kolonner.FirstOrDefault(x => eier.Nokkel.Contains(x.Maal, StringComparer.OrdinalIgnoreCase) && string.Equals(Serie(x.Transform), serie, StringComparison.OrdinalIgnoreCase));
                if (k == null) continue;
                try { b = Skjema(eier.NxtTabell).TildelesAvNxt(k.Maal); } catch (Exception) { b = false; }
                if (b) break;
            }
            tildelt[serie] = b;
            return b;
        }

        /// <summary>Transformasjonene som brukes mot NXT: nummer:SERIE blir nxtnummer:SERIE når NXT tildeler numrene i serien.</summary>
        public string Kjede(KolonneDef k, ReturNokkel retur)
        {
            string serie = Serie(k.Transform);
            if (serie == null || (retur != null && retur.Kolonne == k)) return k.Transform;
            return ErTildelt(serie) ? ByttSerie(k.Transform, serie, false) : k.Transform;
        }

        private static string TypeNavn(Dictionary<string, object> type)
        {
            while (type != null)
            {
                object navn, under;
                if (type.TryGetValue("name", out navn) && navn != null) return navn.ToString();
                type = type.TryGetValue("ofType", out under) ? under as Dictionary<string, object> : null;
            }
            return null;
        }

        /// <summary>Kolonnene i steget som sendes til NXT, i rekkefølge: nøklene først (NXT fyller standardverdier når f.eks. kundenummeret settes).</summary>
        public List<KeyValuePair<KolonneDef, NxtInputFelt>> Plan(StegDef s, NxtTabell t, List<string> hoppetOver)
        {
            ReturNokkel r;
            return Plan(s, t, hoppetOver, out r);
        }

        /// <summary>Som <see cref="Plan(StegDef, NxtTabell, List{string})"/>, og gir nøkkelen NXT tildeler selv (f.eks. ordrenummeret), eller null.</summary>
        public List<KeyValuePair<KolonneDef, NxtInputFelt>> Plan(StegDef s, NxtTabell t, List<string> hoppetOver, out ReturNokkel retur)
        {
            retur = null;
            var plan = new List<KeyValuePair<KolonneDef, NxtInputFelt>>();
            var ordnet = s.Kolonner.Where(k => s.Nokkel.Contains(k.Maal, StringComparer.OrdinalIgnoreCase))
                .Concat(s.Kolonner.Where(k => !s.Nokkel.Contains(k.Maal, StringComparer.OrdinalIgnoreCase))).ToList();
            foreach (var k in ordnet)
            {
                if (!string.IsNullOrEmpty(k.Sekvens)) { hoppetOver.Add(T("{0} (sekvens – NXT tildeler nummeret selv)", k.Maal)); continue; }
                string over = null, grunn;
                if (s.NxtFelter != null) s.NxtFelter.TryGetValue(k.Maal, out over);
                var f = t.FeltFor(k.Maal, over, out grunn);
                if (f == null && retur == null && s.Nokkel.Contains(k.Maal, StringComparer.OrdinalIgnoreCase) && Serie(k.Transform) != null && t.TildelesAvNxt(k.Maal))
                {
                    string id = t.SqlTilIdentifikator[k.Maal];
                    retur = new ReturNokkel { Kolonne = k, Serie = Serie(k.Transform), Felt = SmaaForbokstav(id), ForKjede = ByttSerie(k.Transform, Serie(k.Transform), true) };
                    hoppetOver.Add(T("{0} (tildeles av NXT – lagres i nummerkart_nxt_{1}.csv)", k.Maal, retur.Serie));
                    continue;
                }
                if (f == null) { hoppetOver.Add(k.Maal + " – " + grunn); continue; }
                if (plan.Any(p => p.Value.Navn == f.Navn)) { hoppetOver.Add(T("{0} (skrives allerede til {1})", k.Maal, f.Navn)); continue; }
                // Fra 1.95: flere kildefelt (A#B) bare til tekstfelt. Er typen ukjent (uten introspeksjon), sendes teksten, og NXT avviser den om feltet ikke er tekst.
                if (KolonneDef.Kilder(k).Count > 1 && !string.IsNullOrEmpty(f.Type) && f.Type != "String")
                    throw new InvalidOperationException(T("Flere felt med # kan bare mappes til tekstfelt i Visma Business: {0}", k.Kilde + " → " + k.Maal + " (" + f.Type + ")"));
                plan.Add(new KeyValuePair<KolonneDef, NxtInputFelt>(k, f));
            }
            return plan;
        }

        private HashSet<string> LesNokler(NxtTabell t, List<string> felt, CancellationToken ct)
        {
            var nokler = new HashSet<string>();
            string etter = null;
            while (true)
            {
                ct.ThrowIfCancellationRequested();
                var svar = Kjor(NokkelSporring(t, felt, FirmaId, etter), null);
                var side = Sti(svar, "data", "useCompany", t.Felt) as Dictionary<string, object>;
                if (side == null) throw new InvalidOperationException(T("Visma NXT: kunne ikke lese {0}: {1}", t.Felt, Feilmeldinger(svar) ?? Kort((string)svar["_tekst"])));
                var items = side.ContainsKey("items") ? side["items"] as IList : null;
                if (items != null)
                    foreach (var o in items)
                    {
                        var d = o as Dictionary<string, object>;
                        if (d == null) continue;
                        nokler.Add(string.Join("\u001f", felt.Select(f => { object v; return d.TryGetValue(f, out v) ? Normaliser(v) : ""; })));
                    }
                var info = side.ContainsKey("pageInfo") ? side["pageInfo"] as Dictionary<string, object> : null;
                object neste, slutt;
                if (info == null || !info.TryGetValue("hasNextPage", out neste) || !(neste is bool) || !(bool)neste) break;
                etter = info.TryGetValue("endCursor", out slutt) && slutt != null ? slutt.ToString() : null;
                if (etter == null) break;
            }
            return nokler;
        }

        /// <summary>Antall rader i tabellen (totalCount), til steg som bare kjøres mot en tom tabell.</summary>
        private long Antall(NxtTabell t)
        {
            var svar = Kjor("query { useCompany(no: " + FirmaId.ToString(CultureInfo.InvariantCulture) + ") { " + t.Felt + "(first: 1) { totalCount } } }", null);
            var n = Sti(svar, "data", "useCompany", t.Felt, "totalCount");
            if (n == null) throw new InvalidOperationException(T("Visma NXT: kunne ikke lese {0}: {1}", t.Felt, Feilmeldinger(svar) ?? Kort((string)svar["_tekst"])));
            return Convert.ToInt64(n, CultureInfo.InvariantCulture);
        }

        public static string Normaliser(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            if (v is decimal || v is double || v is float || v is long || v is int)
            {
                decimal d = Convert.ToDecimal(v, CultureInfo.InvariantCulture);
                if (d == decimal.Truncate(d)) return ((long)d).ToString(CultureInfo.InvariantCulture);
                return d.ToString(CultureInfo.InvariantCulture);
            }
            return Transformasjoner.Tekst(v).Trim().ToUpperInvariant();
        }

        // ------------------------------------------------------------------ kjøring

        private class Ventende
        {
            public int RadNr;
            public string Nokkel;
            public Dictionary<string, object> Verdier;
            public RadKopi Kilde;
            public string ReturKilde;
        }

        /// <summary>Kjører ett steg mot Visma NXT. Prøvekjøring sender ingenting, men kontrollerer alle radene.</summary>
        public StegResultat KjorSteg(StegDef s, bool provekjoring, CancellationToken ct, Action<int> fremdrift)
        {
            if (!StoetterNxt(s)) throw new InvalidOperationException(T("«{0}» har ingen NxtTabell i mapping\\{1} og kan ikke kjøres mot Visma NXT ennå.", s.KnappTekst, s.Fil));
            string mangler = NxtKlient.SjekkFelt(inn);
            if (mangler != null) throw new InvalidOperationException("Visma NXT: " + mangler);

            var res = new StegResultat { Provekjoring = provekjoring, Nxt = true };
            var klokke = Stopwatch.StartNew();
            Logg.Info(T("Starter «{0}» → Visma NXT {1}, firma-ID {2}", s.KnappTekst, s.NxtTabell, FirmaId) + (provekjoring ? " (" + T("prøvekjøring – ingenting sendes") + ")" : "")
                + (motor.FraFil(s) ? " " + T("fra fil {0}", inn.Kilde(s.Id).Fil) : ""));

            var t = Skjema(s.NxtTabell);
            var hoppet = new List<string>();
            ReturNokkel retur;
            var plan = Plan(s, t, hoppet, out retur);
            if (plan.Count == 0) throw new InvalidOperationException(T("Ingen av kolonnene i «{0}» kan skrives til {1} i Visma NXT.", s.KnappTekst, t.Identifikator));
            if (hoppet.Count > 0) Logg.Advarsel("  " + T("Sendes ikke til Visma NXT: {0}", string.Join("; ", hoppet)));
            var kjeder = plan.ToDictionary(p => p.Key, p => Kjede(p.Key, retur));
            planFelt = new Dictionary<string, NxtInputFelt>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in plan) planFelt[p.Value.Navn] = p.Value;
            Nummerkart returKart = retur == null ? null : tf.NxtKart(retur.Serie);
            if (s.KunHvisTom)
            {
                long antall = Antall(t);
                if (antall > 0)
                    throw new InvalidOperationException(T("{0} har allerede {1:N0} rader. Steget kjøres bare mot en tom tabell, for å hindre dobbel import.", t.Identifikator, antall));
            }

            // Nøkkelfeltene i NXT, til å hoppe over rader som finnes fra før
            var nokkelFelt = s.Nokkel.Select(n => plan.Where(p => string.Equals(p.Key.Maal, n, StringComparison.OrdinalIgnoreCase)).Select(p => p.Value.Navn).FirstOrDefault()).ToList();
            // «Erstatt hele tabellen» (1.89) gjelder bare Visma Business: i NXT slettes ingenting, og rader som finnes, hoppes over.
            if (s.Erstatt) Logg.Advarsel("  " + T("«Erstatt hele tabellen» gjelder bare Visma Business. I Visma NXT slettes ingenting, og rader som finnes fra før, hoppes over."));
            bool sjekkNokkel = nokkelFelt.Count > 0 && nokkelFelt.All(n => n != null) && (s.Erstatt || string.Equals(s.Modus, "hoppOverEksisterende", StringComparison.OrdinalIgnoreCase));
            var eksisterende = new HashSet<string>();
            if (sjekkNokkel)
            {
                eksisterende = LesNokler(t, nokkelFelt, ct);
                if (eksisterende.Count > 0) Logg.Info("  " + T("{0:N0} rader finnes fra før i {1}", eksisterende.Count, t.Identifikator));
            }
            else if (retur != null)
                Logg.Info("  " + T("{0} tildeles av Visma NXT. Rader som finnes i nummerkart_nxt_{1}.csv, er sendt før og hoppes over.", retur.Felt, retur.Serie));
            else if (s.Nokkel.Count > 0 && nokkelFelt.Any(n => n == null) && !s.KunHvisTom)
                Logg.Advarsel("  " + T("Nøkkelen {0} sendes ikke til Visma NXT, så rader som finnes fra før blir ikke hoppet over.", string.Join("+", s.Nokkel)));

            string svarFelt = retur != null ? retur.Felt : (nokkelFelt.FirstOrDefault(n => n != null) ?? plan[0].Value.Navn);
            // Svaret skal gi primærnøkkelen til hver rad som ble laget, så «Slett i NXT» kan slette nøyaktig den (fra 1.65)
            var husk = t.Primaer.Count > 0 ? t.Primaer.ToList() : new List<string> { svarFelt };
            string mutasjon = Mutasjon(t, string.Join(" ", new[] { svarFelt }.Concat(husk).Distinct()));
            var sist = new SisteImport { Steg = s.Id, Tabell = t.Identifikator, FirmaId = FirmaId, Tid = DateTime.Now, Felt = husk,
                Serie = retur != null ? retur.Serie : null, SerieFelt = retur != null ? retur.Felt : null };
            bool sendt = false, fullfort = false;

            using (var feilfil = new FeilFil(s.Id))
            {
                try
                {
                    using (var kilde = motor.ApneKilde(s, 0))
                    {
                        var rd = kilde.Leser;
                        if (kilde.FraFil) Logg.Info("  " + T("Leser fra filen {0} rad for rad", kilde.Navn));
                        var ordinal = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                        for (int i = 0; i < rd.FieldCount; i++) ordinal[rd.GetName(i)] = i;
                        var mangel = Motor.ManglendeKolonner(s, rd);
                        var hopp = Motor.HoppOver(s, kilde.FraFil, mangel);
                        Motor.MeldHoppOver(s, kilde.Navn, hopp);
                        if (mangel.Count > 0)
                            throw new InvalidOperationException(kilde.FraFil
                                ? T("Filen {0} mangler kolonnene {1}. Overskriftene i filen må hete som M3-kolonnene i mapping\\{2}.", kilde.Navn, string.Join(", ", mangel), s.Fil)
                                : T("Kildekolonnen {0} finnes ikke i M3-spørringen", string.Join(", ", mangel)));

                        var batch = new List<Ventende>();
                        Func<string, object> hent = n => rd.GetValue(ordinal[n]);
                        while (rd.Read())
                        {
                            ct.ThrowIfCancellationRequested();
                            res.Lest++;                            var verdier = new Dictionary<string, object>();
                            string nokkelTekst = "", feltTekst = "", returKilde = null;
                            try
                            {
                                if (retur != null)
                                {
                                    // M3-nøkkelen til raden (f.eks. ordrenummeret i M3). Finnes den i nummerkartet, er raden sendt før.
                                    var rk = retur.Kolonne;
                                    feltTekst = rk.Kilde + " → " + rk.Maal;
                                    returKilde = Transformasjoner.Tekst(tf.Bruk(rk.Konstant != null ? (object)rk.Konstant : KolonneDef.LesKilde(rk, hent), retur.ForKjede)).Trim();
                                    int fra;
                                    if (returKilde.Length > 0 && returKart.Finnes(returKilde, out fra)) { res.Hoppet++; continue; }
                                    nokkelTekst = returKilde;
                                }
                                foreach (var p in plan)
                                {
                                    var k = p.Key;
                                    if (Motor.Hoppes(k, hopp)) continue;
                                    feltTekst = (k.Konstant != null ? "=" + k.Konstant : k.Kilde) + " → " + k.Maal + " (" + p.Value.Navn + ")";
                                    // Fast verdi (Konstant) brukes som den er, uten transformasjon (fra 1.94)
                                    // Fra 1.95 kan kilden være flere felt (A#B), slått sammen med mellomrom
                                    object v = TilNxt(k.Konstant != null ? (object)k.Konstant : tf.Bruk(KolonneDef.LesKilde(k, hent), kjeder[k]), p.Value);
                                    if (v != null) verdier[p.Value.Navn] = v;
                                }
                                feltTekst = "";
                                if (nokkelFelt.Count > 0 && nokkelFelt.All(n => n != null))
                                {
                                    nokkelTekst = string.Join("\u001f", nokkelFelt.Select(n => verdier.ContainsKey(n) ? Normaliser(verdier[n]) : ""));
                                    if (sjekkNokkel && eksisterende.Contains(nokkelTekst)) { res.Hoppet++; continue; }
                                }
                            }
                            catch (Exception ex)
                            {
                                res.Feil++;
                                feilfil.Skriv(res.Lest, nokkelTekst.Length > 0 ? nokkelTekst.Replace("\u001f", "/") : Motor.KildeNokkel(s, rd, ordinal), ex.Message, feltTekst, rd);
                                if (s.StoppVedFeil) throw new InvalidOperationException(T("Stoppet ved første feil: {0}", ex.Message), ex);
                                continue;
                            }
                            if (nokkelTekst.Length > 0) eksisterende.Add(nokkelTekst);
                            batch.Add(new Ventende { RadNr = res.Lest, Nokkel = nokkelTekst.Replace("\u001f", "/"), Verdier = verdier, Kilde = new RadKopi(rd), ReturKilde = returKilde });
                            if (batch.Count >= Batch)
                            {
                                if (!provekjoring) sendt = true;
                                SendBatch(s, t, mutasjon, batch, provekjoring, res, feilfil, retur, returKart, sist);
                                batch.Clear();
                                if (fremdrift != null) fremdrift(res.Lest);
                            }
                        }
                        if (batch.Count > 0)
                        {
                            if (!provekjoring) sendt = true;
                            SendBatch(s, t, mutasjon, batch, provekjoring, res, feilfil, retur, returKart, sist);
                        }
                    }
                    fullfort = true;
                }
                finally
                {
                    // NXT har ingen tilbakerulling: er noe sendt, må nummerkartet lagres så det stemmer med det som ligger i NXT
                    if (sendt) tf.LagreNummerkart(); else tf.ForkastNummerkart();
                    // Det som ble laget i NXT, huskes til «Slett i NXT». En kjøring som ikke laget noe, beholder forrige import.
                    if (sendt && sist.Rader.Count > 0)
                    {
                        try { sist.Lagre(SisteImport.Fil(s.Id)); Logg.Info("  " + T("{0:N0} rader er husket til «Slett i NXT» ({1}).", sist.Rader.Count, Path.GetFileName(SisteImport.Fil(s.Id)))); }
                        catch (Exception ex) { Logg.Advarsel("  " + T("Kunne ikke lagre listen over importerte rader: {0}", ex.Message)); }
                    }
                    if (!fullfort && sendt && res.Skrevet > 0)
                        Logg.Advarsel("  " + T("{0:N0} rader er allerede lagret i Visma NXT. De kan slettes med «Slett i NXT».", res.Skrevet));
                }
                res.Tid = klokke.Elapsed;
                tf.MeldIngenTreff();
                if (feilfil.Antall > 0) { res.FeilFil = feilfil.Sti; Logg.Advarsel("  " + T("Rader med feil: {0}", feilfil.Sti)); }
            }
            if (fremdrift != null) fremdrift(res.Lest);
            (res.Feil > 0 ? (Action<string>)Logg.Advarsel : Logg.Ok)(string.Format("«{0}»: {1}", s.KnappTekst, res));
            return res;
        }

        private void SendBatch(StegDef s, NxtTabell t, string mutasjon, List<Ventende> batch, bool provekjoring, StegResultat res, FeilFil feilfil, ReturNokkel retur, Nummerkart returKart, SisteImport sist)
        {
            if (provekjoring) { res.Skrevet += batch.Count; return; }
            BatchSvar svar = null;
            // Avviser NXT en hel batch fordi et felt har feil type (f.eks. «Unable to convert '578' to 'Int'» når feltlisten ikke kom fra
            // introspeksjonen), lærer programmet typen av meldingen, gjør om verdiene og sender på nytt (fra 1.66).
            for (int forsok = 0; forsok < 20 && batch.Count > 0; forsok++)
            {
                var variabler = new Dictionary<string, object> { { "cid", FirmaId }, { "v", batch.Select(b => (object)b.Verdier).ToList() } };
                try
                {
                    var raa = Kjor(mutasjon, variabler);
                    svar = TolkBatchSvar((string)raa["_tekst"], t.Felt, batch.Count);
                }
                catch (WebException ex) { svar = new BatchSvar { Felles = T("får ikke kontakt med Visma NXT: {0}", ex.Message) }; }
                string felt, type;
                NxtInputFelt pf;
                if (svar.Felles == null || svar.Lagret > 0 || !LesTypeFeil(svar.Felles, out felt, out type)
                    || planFelt == null || !planFelt.TryGetValue(felt, out pf) || pf.Type == type) break;
                pf.Type = type;
                Logg.Info("  " + T("Visma NXT: {0} er {1}. Verdiene gjøres om, og radene sendes på nytt.", felt, type));
                foreach (var b in batch.ToList())
                {
                    object v;
                    if (!b.Verdier.TryGetValue(felt, out v)) continue;
                    try
                    {
                        var ny = TilNxt(v, pf);
                        if (ny == null) b.Verdier.Remove(felt); else b.Verdier[felt] = ny;
                    }
                    catch (Exception ex)
                    {
                        res.Feil++;
                        feilfil.Skriv(b.RadNr, b.Nokkel, ex.Message, felt, b.Kilde);
                        batch.Remove(b);
                    }
                }
            }
            if (batch.Count == 0 || svar == null) return;
            if (svar.Felles != null && svar.Feil.Count == 0 && svar.Lagret == 0)
            {
                for (int i = 0; i < batch.Count; i++) svar.Feil[i] = svar.Felles;
                Logg.Feil("  " + T("Visma NXT avviste rad {0}–{1}: {2}", batch[0].RadNr, batch[batch.Count - 1].RadNr, svar.Felles));
            }
            foreach (var kv in svar.Feil.OrderBy(x => x.Key))
            {
                var b = batch[kv.Key];
                res.Feil++;
                string felt;
                svar.FeilFelt.TryGetValue(kv.Key, out felt);
                feilfil.Skriv(b.RadNr, b.Nokkel, kv.Value, felt ?? "", b.Kilde);
            }
            res.Skrevet += batch.Count - svar.Feil.Count;
            // Primærnøkkelen til radene som ble laget, til «Slett i NXT»
            if (svar.Items != null)
                for (int i = 0; i < batch.Count && i < svar.Items.Count; i++)
                {
                    if (svar.Feil.ContainsKey(i)) continue;
                    var d = svar.Items[i] as Dictionary<string, object>;
                    if (d == null) continue;
                    var rad = new List<object>();
                    foreach (var f in sist.Felt) { object v; rad.Add(d.TryGetValue(f, out v) ? v : null); }
                    if (rad.All(v => v != null)) sist.Rader.Add(rad);
                }
            // Numrene NXT tildelte (f.eks. ordrenummer) lagres mot M3-nøkkelen, så linjene kan kobles til hodet
            if (retur != null && svar.Items != null)
                for (int i = 0; i < batch.Count && i < svar.Items.Count; i++)
                {
                    if (svar.Feil.ContainsKey(i) || string.IsNullOrEmpty(batch[i].ReturKilde)) continue;
                    var d = svar.Items[i] as Dictionary<string, object>;
                    object nr;
                    if (d != null && d.TryGetValue(retur.Felt, out nr) && nr != null)
                        returKart.Sett(batch[i].ReturKilde, Convert.ToInt32(nr, CultureInfo.InvariantCulture));
                }
            if (s.StoppVedFeil && svar.Feil.Count > 0)
                throw new InvalidOperationException(T("Stoppet ved første feil: {0}", svar.Feil.OrderBy(x => x.Key).First().Value));
        }

        // ------------------------------------------------------------------ slett siste import (fra 1.65)

        /// <summary>Sletter i NXT radene som siste skarpe kjøring av steget laget (logg\nxt_siste_&lt;steg&gt;.json).
        /// Prøvekjøring teller bare. Rader som ikke lot seg slette, blir stående i filen, så knappen kan prøves igjen.</summary>
        public StegResultat SlettSiste(StegDef s, bool provekjoring, CancellationToken ct)
        {
            string mangler = NxtKlient.SjekkFelt(inn);
            if (mangler != null) throw new InvalidOperationException("Visma NXT: " + mangler);
            string fil = SisteImport.Fil(s.Id);
            var sist = SisteImport.Les(fil);
            if (sist == null || sist.Rader.Count == 0) throw new InvalidOperationException(T("«{0}» har ingen import til Visma NXT å slette.", s.KnappTekst));
            if (sist.FirmaId != FirmaId)
                throw new InvalidOperationException(T("Siste import av «{0}» gikk til firma-ID {1}, men Til system er firma-ID {2}. Ingenting er slettet.", s.KnappTekst, sist.FirmaId, FirmaId));

            var res = new StegResultat { Provekjoring = provekjoring, Nxt = true, Lest = sist.Rader.Count };
            var klokke = Stopwatch.StartNew();
            Logg.Info(T("Sletter siste import av «{0}» i Visma NXT {1}, firma-ID {2}: {3:N0} rader fra {4:g}", s.KnappTekst, sist.Tabell, FirmaId, sist.Rader.Count, sist.Tid)
                + (provekjoring ? " (" + T("prøvekjøring – ingenting slettes") + ")" : ""));
            if (provekjoring) { res.Skrevet = sist.Rader.Count; res.Tid = klokke.Elapsed; Logg.Ok(T("«{0}»: {1:N0} rader ville blitt slettet i Visma NXT.", s.KnappTekst, sist.Rader.Count)); return res; }

            var t = Skjema(sist.Tabell);
            string mutasjon = "mutation ($cid: Int!, $f: FilterExpression_" + t.Identifikator + ") { useCompany(no: $cid) { " + t.Felt + "_delete(filter: $f) { affectedRows } } }";
            var igjen = new List<List<object>>();
            string feil = null;
            for (int i = 0; i < sist.Rader.Count; i += Batch)
            {
                var del = sist.Rader.Skip(i).Take(Batch).ToList();
                if (feil != null || ct.IsCancellationRequested) { igjen.AddRange(del); continue; }
                var svar = Kjor(mutasjon, new Dictionary<string, object> { { "cid", FirmaId }, { "f", SisteImport.Filter(sist.Felt, del) } });
                var n = Sti(svar, "data", "useCompany", t.Felt + "_delete", "affectedRows");
                string m = Feilmeldinger(svar);
                if (n == null) { feil = m ?? Kort((string)svar["_tekst"]); igjen.AddRange(del); continue; }
                int slettet = Convert.ToInt32(n, CultureInfo.InvariantCulture);
                res.Skrevet += slettet;
                if (slettet < del.Count)
                {
                    // Noen rader ble ikke slettet (finnes ikke lenger, eller NXT nektet): de som fortsatt finnes, blir stående i listen
                    igjen.AddRange(Finnes(t, sist.Felt, del));
                    if (m != null) feil = m;
                }
            }
            res.Feil = igjen.Count;
            // Numrene NXT tildelte (ordrenummer) for slettede rader fjernes fra nummerkart_nxt_SERIE.csv, så de kan importeres på nytt
            if (!string.IsNullOrEmpty(sist.Serie) && sist.Felt.Contains(sist.SerieFelt))
            {
                int ix = sist.Felt.IndexOf(sist.SerieFelt);
                var beholdt = new HashSet<string>(igjen.Select(r => Convert.ToString(r[ix], CultureInfo.InvariantCulture)));
                var kart = tf.NxtKart(sist.Serie);
                foreach (var r in sist.Rader)
                {
                    string nr = Convert.ToString(r[ix], CultureInfo.InvariantCulture);
                    if (!beholdt.Contains(nr)) kart.FjernNummer(Convert.ToInt32(r[ix], CultureInfo.InvariantCulture));
                }
                tf.LagreNummerkart();
            }
            if (igjen.Count == 0) File.Delete(fil);
            else { sist.Rader = igjen; sist.Lagre(fil); }
            res.Tid = klokke.Elapsed;
            if (feil != null) Logg.Feil("  " + T("Visma NXT: {0}", feil));
            (igjen.Count > 0 ? (Action<string>)Logg.Advarsel : Logg.Ok)(T("«{0}»: {1:N0} rader slettet i Visma NXT, {2:N0} står igjen.", s.KnappTekst, res.Skrevet, igjen.Count));
            return res;
        }

        /// <summary>Radene (primærnøkler) som fortsatt finnes i NXT.</summary>
        private List<List<object>> Finnes(NxtTabell t, List<string> felt, List<List<object>> rader)
        {
            var svar = Kjor("query ($cid: Int!, $f: FilterExpression_" + t.Identifikator + ") { useCompany(no: $cid) { " + t.Felt + "(filter: $f, first: " + Side + ") { items { " + string.Join(" ", felt) + " } } } }",
                new Dictionary<string, object> { { "cid", FirmaId }, { "f", SisteImport.Filter(felt, rader) } });
            var items = Sti(svar, "data", "useCompany", t.Felt, "items") as IList;
            if (items == null) return rader;
            var finnes = new HashSet<string>();
            foreach (var o in items)
            {
                var d = o as Dictionary<string, object>;
                if (d != null) finnes.Add(string.Join("\u001f", felt.Select(f => { object v; return d.TryGetValue(f, out v) ? Normaliser(v) : ""; })));
            }
            return rader.Where(r => finnes.Contains(string.Join("\u001f", r.Select(Normaliser)))).ToList();
        }

        // ------------------------------------------------------------------ forhåndsvisning og validering

        /// <summary>De første radene slik de sendes til NXT, med feltnavnene i NXT. Leser skjemaet fra NXT, men skriver ingenting.</summary>
        public DataTable Forhandsvis(StegDef s, int antall)
        {
            var t = Skjema(s.NxtTabell);
            var hoppet = new List<string>();
            ReturNokkel retur;
            var plan = Plan(s, t, hoppet, out retur);
            var kjeder = plan.ToDictionary(p => p.Key, p => Kjede(p.Key, retur));
            var dt = new DataTable();
            foreach (var p in plan) dt.Columns.Add(p.Value.Navn, typeof(string)).Caption = p.Value.Navn + " (" + p.Key.Maal + ")";
            dt.Columns.Add("_Feil", typeof(string)).Caption = T("_Feil");
            dt.Columns["_Feil"].ExtendedProperties["Status"] = true;
            dt.Columns.Add("_Kilde", typeof(string)).Caption = T("_Kilde");
            if (hoppet.Count > 0) Logg.Advarsel("  " + T("Sendes ikke til Visma NXT: {0}", string.Join("; ", hoppet)));
            using (var kilde = motor.ApneKilde(s, antall))
            {
                var rd = kilde.Leser;
                var hopp = Motor.HoppOver(s, kilde.FraFil, Motor.ManglendeKolonner(s, rd));
                Motor.MeldHoppOver(s, kilde.Navn, hopp);
                while (rd.Read())
                {
                    var r = dt.NewRow();
                    var feil = new List<string>();
                    foreach (var p in plan)
                    {
                        if (Motor.Hoppes(p.Key, hopp)) continue;
                        try
                        {
                            object v = TilNxt(p.Key.Konstant != null ? (object)p.Key.Konstant : tf.Bruk(KolonneDef.LesKilde(p.Key, n => rd[n]), kjeder[p.Key]), p.Value);
                            r[p.Value.Navn] = v == null ? "" : (v is decimal ? ((decimal)v).ToString(CultureInfo.InvariantCulture) : Transformasjoner.Tekst(v));
                        }
                        catch (Exception ex) { feil.Add(p.Key.Maal + ": " + ex.Message); }
                    }
                    r["_Feil"] = string.Join("; ", feil);
                    var sb = new System.Text.StringBuilder();
                    for (int i = 0; i < rd.FieldCount; i++) { if (i > 0) sb.Append(" | "); sb.Append(rd.GetName(i)).Append('=').Append(Transformasjoner.Tekst(rd.GetValue(i)).Trim()); }
                    r["_Kilde"] = sb.ToString();
                    dt.Rows.Add(r);
                }
            }
            tf.ForkastNummerkart();
            tf.MeldIngenTreff();
            return dt;
        }

        /// <summary>Sjekker stegene som kan kjøres mot NXT: tabellen finnes, kolonnene kan skrives, og kildekolonnene finnes. Gir antall feil.</summary>
        public int Valider(List<StegDef> steg)
        {
            string mangler = NxtKlient.SjekkFelt(inn);
            if (mangler != null) { Logg.Feil("Visma NXT: " + mangler); return 1; }
            int feil = 0;
            foreach (var s in steg.Where(StoetterNxt))
            {
                try
                {
                    var t = Skjema(s.NxtTabell);
                    var hoppet = new List<string>();
                    ReturNokkel retur;
                    var plan = Plan(s, t, hoppet, out retur);
                    Logg.Info(T("{0} → {1}: {2} felt sendes ({3})", s.KnappTekst, t.Identifikator, plan.Count, string.Join(", ", plan.Select(p => p.Key.Maal + "→" + p.Value.Navn
                        + (Kjede(p.Key, retur) != p.Key.Transform ? " (" + T("nummer fra NXT") + ")" : "")))));
                    if (hoppet.Count > 0) Logg.Advarsel("  " + T("Sendes ikke til Visma NXT: {0}", string.Join("; ", hoppet)));
                    using (var kilde = motor.ApneKilde(s, -1))
                    {
                        var m = Motor.ManglendeKolonner(s, kilde.Leser);
                        Motor.MeldHoppOver(s, kilde.Navn, Motor.HoppOver(s, kilde.FraFil, m));
                        if (m.Count > 0) { feil++; Logg.Feil("  " + T("Kildekolonnen {0} finnes ikke i M3-spørringen", string.Join(", ", m))); }
                    }
                }
                catch (Exception ex) { feil++; Logg.Feil(string.Format("{0}: {1}", s.KnappTekst, ex.Message)); }
            }
            return feil;
        }
    }

    /// <summary>Radene siste skarpe kjøring av et steg laget i Visma NXT (primærnøkkelen per rad), til knappen «Slett i NXT» (fra 1.65).
    /// Lagres i logg\nxt_siste_&lt;steg&gt;.json, som overskrives hver gang steget lager rader i NXT.</summary>
    public class SisteImport
    {
        public string Steg { get; set; }
        public string Tabell { get; set; }
        public long FirmaId { get; set; }
        public DateTime Tid { get; set; }
        public List<string> Felt { get; set; }
        public List<List<object>> Rader { get; set; }
        /// <summary>Nummerserien NXT tildelte (f.eks. kundeordre), og feltet nummeret står i, så nummerkart_nxt_SERIE.csv ryddes ved sletting.</summary>
        public string Serie { get; set; }
        public string SerieFelt { get; set; }

        public SisteImport() { Felt = new List<string>(); Rader = new List<List<object>>(); }

        public static string Fil(string stegId) { return Path.Combine(Logg.Mappe ?? ".", "nxt_siste_" + stegId + ".json"); }

        public void Lagre(string fil) { File.WriteAllText(fil, Json.Pen(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(this)), new System.Text.UTF8Encoding(false)); }

        public static SisteImport Les(string fil)
        {
            if (!File.Exists(fil)) return null;
            var js = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            var d = js.Deserialize<Dictionary<string, object>>(File.ReadAllText(fil));
            if (d == null) return null;
            var s = new SisteImport();
            object o;
            if (d.TryGetValue("Steg", out o) && o != null) s.Steg = o.ToString();
            if (d.TryGetValue("Tabell", out o) && o != null) s.Tabell = o.ToString();
            if (d.TryGetValue("FirmaId", out o) && o != null) s.FirmaId = Convert.ToInt64(o, CultureInfo.InvariantCulture);
            if (d.TryGetValue("Tid", out o) && o is DateTime) s.Tid = ((DateTime)o).ToLocalTime();
            if (d.TryGetValue("Serie", out o) && o != null) s.Serie = o.ToString();
            if (d.TryGetValue("SerieFelt", out o) && o != null) s.SerieFelt = o.ToString();
            if (d.TryGetValue("Felt", out o) && o is IList) s.Felt = ((IList)o).Cast<object>().Select(x => x.ToString()).ToList();
            if (d.TryGetValue("Rader", out o) && o is IList)
                foreach (var r in (IList)o) if (r is IList) s.Rader.Add(((IList)r).Cast<object>().ToList());
            return s;
        }

        /// <summary>Filteret som velger radene: én nøkkel gir felt: { _in: [...] }, flere gir _or av _and med _eq per felt.</summary>
        public static Dictionary<string, object> Filter(IList<string> felt, IEnumerable<List<object>> rader)
        {
            if (felt.Count == 1)
                return new Dictionary<string, object> { { felt[0], new Dictionary<string, object> { { "_in", rader.Select(r => r[0]).ToList() } } } };
            var eller = new List<object>();
            foreach (var r in rader)
            {
                var og = new List<object>();
                for (int i = 0; i < felt.Count; i++) og.Add(new Dictionary<string, object> { { felt[i], new Dictionary<string, object> { { "_eq", r[i] } } } });
                eller.Add(new Dictionary<string, object> { { "_and", og } });
            }
            return new Dictionary<string, object> { { "_or", eller } };
        }
    }

    /// <summary>En kopi av en kilderad, så raden kan skrives til feilfilen etter at batchen er sendt (leseren har da gått videre).</summary>
    public class RadKopi : IDataRecord
    {
        private readonly string[] navn;
        private readonly object[] verdier;

        public RadKopi(IDataRecord rd)
        {
            navn = new string[rd.FieldCount];
            verdier = new object[rd.FieldCount];
            for (int i = 0; i < rd.FieldCount; i++) { navn[i] = rd.GetName(i); verdier[i] = rd.GetValue(i); }
        }

        public int FieldCount { get { return navn.Length; } }
        public string GetName(int i) { return navn[i]; }
        public object GetValue(int i) { return verdier[i]; }
        public int GetOrdinal(string name) { return Array.FindIndex(navn, n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase)); }
        public object this[int i] { get { return verdier[i]; } }
        public object this[string name] { get { return verdier[GetOrdinal(name)]; } }
        public bool IsDBNull(int i) { return verdier[i] == null || verdier[i] == DBNull.Value; }
        public string GetString(int i) { return Transformasjoner.Tekst(verdier[i]); }
        public int GetValues(object[] values) { int n = Math.Min(values.Length, verdier.Length); Array.Copy(verdier, values, n); return n; }
        public string GetDataTypeName(int i) { return GetFieldType(i).Name; }
        public Type GetFieldType(int i) { return verdier[i] == null ? typeof(object) : verdier[i].GetType(); }
        public bool GetBoolean(int i) { return Convert.ToBoolean(verdier[i]); }
        public byte GetByte(int i) { return Convert.ToByte(verdier[i]); }
        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public char GetChar(int i) { return Convert.ToChar(verdier[i]); }
        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length) { throw new NotSupportedException(); }
        public Guid GetGuid(int i) { return (Guid)verdier[i]; }
        public short GetInt16(int i) { return Convert.ToInt16(verdier[i]); }
        public int GetInt32(int i) { return Convert.ToInt32(verdier[i]); }
        public long GetInt64(int i) { return Convert.ToInt64(verdier[i]); }
        public float GetFloat(int i) { return Convert.ToSingle(verdier[i]); }
        public double GetDouble(int i) { return Convert.ToDouble(verdier[i]); }
        public decimal GetDecimal(int i) { return Convert.ToDecimal(verdier[i]); }
        public DateTime GetDateTime(int i) { return Convert.ToDateTime(verdier[i]); }
        public IDataReader GetData(int i) { throw new NotSupportedException(); }
    }
}
