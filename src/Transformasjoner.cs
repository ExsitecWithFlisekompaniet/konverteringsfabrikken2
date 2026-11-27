using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Transformasjoner som brukes i mapping-filene, skilt med |.
    /// Eksempel: "trim|lookup:betalingsbetingelser|int"
    /// </summary>
    public class Transformasjoner
    {
        private readonly string kodeMappe;
        private readonly Innstillinger inn;
        private readonly Dictionary<string, Dictionary<string, string>> oppslag =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Nummerkart> nummerkart =
            new Dictionary<string, Nummerkart>(StringComparer.OrdinalIgnoreCase);

        public static readonly string[] Kjente = {
            "trim", "upper", "lower", "int", "long", "decimal", "negate", "abs", "date", "year", "month",
            "left:N", "right:N", "default:X", "nullhvistom", "siffer", "lookup:NAVN", "lookupellersamme:NAVN", "nummer:SERIE", "bool01", "positiv",
            "vboppslag:TABELL.KOLONNE.VERDI"
        };

        /// <summary>Fra 1.90: leser en tabell i Visma Business til oppslag (tabell, kolonnen det slås opp på, kolonnen som gis tilbake).
        /// Settes av Motor; null når det ikke finnes noen VB-tilkobling (f.eks. Visma NXT).</summary>
        public Func<string, string, string, Dictionary<string, object>> VbOppslag { get; set; }
        private readonly Dictionary<string, Dictionary<string, object>> vbTabeller =
            new Dictionary<string, Dictionary<string, object>>(StringComparer.OrdinalIgnoreCase);

        public Transformasjoner(string kodeMappe, Innstillinger inn)
        {
            this.kodeMappe = kodeMappe;
            this.inn = inn;
        }

        public object Bruk(object verdi, string kjede)
        {
            if (verdi == DBNull.Value) verdi = null;
            if (string.IsNullOrWhiteSpace(kjede))
                return verdi is string ? ((string)verdi).TrimEnd() : verdi;

            foreach (var raa in kjede.Split('|'))
            {
                string steg = raa.Trim();
                if (steg.Length == 0) continue;
                string navn = steg, arg = null;
                int kolon = steg.IndexOf(':');
                if (kolon > 0) { navn = steg.Substring(0, kolon); arg = steg.Substring(kolon + 1); }
                verdi = BrukEn(verdi, navn.ToLowerInvariant(), arg);
            }
            return verdi;
        }

        private object BrukEn(object v, string navn, string arg)
        {
            switch (navn)
            {
                case "trim": return v == null ? null : Tekst(v).Trim();
                case "upper": return v == null ? null : Tekst(v).ToUpperInvariant();
                case "lower": return v == null ? null : Tekst(v).ToLowerInvariant();
                case "int": return v == null || Tekst(v).Trim() == "" ? (object)0 : (object)Convert.ToInt32(Desimal(v));
                case "long": return v == null || Tekst(v).Trim() == "" ? (object)0L : (object)Convert.ToInt64(Desimal(v));
                case "decimal": return v == null || Tekst(v).Trim() == "" ? 0m : Desimal(v);
                case "negate": return -Desimal(v);
                case "abs": return Math.Abs(Desimal(v));
                case "positiv": { decimal d = Desimal(v); return d > 0 ? d : 0m; }   // negative tall blir 0 (debet)
                case "date": return Dato(v);
                case "year": return Dato(v) / 10000;
                case "month": return (Dato(v) / 100) % 100;
                case "left":
                    {
                        string s = Tekst(v); int n = int.Parse(arg);
                        return s.Length <= n ? s : s.Substring(0, n);
                    }
                case "right":
                    {
                        string s = Tekst(v); int n = int.Parse(arg);
                        return s.Length <= n ? s : s.Substring(s.Length - n);
                    }
                case "default": return (v == null || Tekst(v).Trim() == "") ? (object)arg : v;
                case "siffer": return v == null ? null : new string(Tekst(v).Where(char.IsDigit).ToArray());
                case "nullhvistom": return (v == null || Tekst(v).Trim() == "") ? null : v;
                case "bool01":
                    {
                        string s = Tekst(v).Trim().ToUpperInvariant();
                        // «X» (avkrysset i Excel) gir 1 fra 1.90; blank gir 0
                        return (s == "1" || s == "J" || s == "Y" || s == "TRUE" || s == "X") ? 1 : 0;
                    }
                case "lookup": return Slaa(arg, v, false);
                case "lookupellersamme": return Slaa(arg, v, true);
                case "vboppslag": return VbSlaa(arg, v);
                case "nummer": return Kart(arg).Nummer(Tekst(v).Trim());
                case "nxtnummer":
                    {
                        // Fra 1.63: nummer som Visma NXT tildelte (f.eks. ordrenummer), lagret i nummerkart_nxt_SERIE.csv da hodet ble importert
                        string m3 = Tekst(v).Trim();
                        if (m3 == "") return 0;
                        int n;
                        if (NxtKart(arg).Finnes(m3, out n)) return n;
                        throw new ArgumentException(Sprak.T("«{0}» finnes ikke i Visma NXT ennå (nummerkart_nxt_{1}.csv). Kjør steget som lager dem, først.", m3, arg));
                    }
                default:
                    throw new ArgumentException(Sprak.T("Ukjent transformasjon: {0}", navn));
            }
        }

        /// <summary>M3 lagrer datoer som tall yyyymmdd. Visma Business lagrer også datoer som tall yyyymmdd.</summary>
        public static int Dato(object v)
        {
            if (v == null) return 0;
            if (v is DateTime) { var d = (DateTime)v; return d.Year * 10000 + d.Month * 100 + d.Day; }
            string s = Tekst(v).Trim();
            if (s == "" || s == "0") return 0;
            long n;
            if (!long.TryParse(s.Split(new[] { '.', ',' })[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out n))
                throw new FormatException(Sprak.T("Ugyldig dato: {0}", s));
            if (n < 19000101 || n > 29991231) throw new FormatException(Sprak.T("Ugyldig dato: {0}", s));
            int mnd = (int)(n / 100 % 100), dag = (int)(n % 100);
            if (mnd < 1 || mnd > 12 || dag < 1 || dag > 31) throw new FormatException(Sprak.T("Ugyldig dato: {0}", s));
            return (int)n;
        }

        public static string Tekst(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            if (v is IFormattable) return ((IFormattable)v).ToString(null, CultureInfo.InvariantCulture);
            return v.ToString();
        }

        public static decimal Desimal(object v)
        {
            if (v == null || v == DBNull.Value) return 0m;
            if (v is decimal) return (decimal)v;
            if (v is double || v is float || v is int || v is long || v is short || v is byte)
                return Convert.ToDecimal(v, CultureInfo.InvariantCulture);
            string s = Tekst(v).Trim().Replace(" ", "");
            if (s == "") return 0m;
            if (s.Contains(",") && !s.Contains(".")) s = s.Replace(',', '.');
            return decimal.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
        }

        /// <summary>Deler «Cur.ISO.CurNo» i tabell, oppslagskolonne og verdikolonne. Bare bokstaver, tall og _ er lov (navnene settes inn i SQL).</summary>
        public static string[] VbOppslagDeler(string arg)
        {
            var d = (arg ?? "").Split('.').Select(x => x.Trim()).ToArray();
            if (d.Length != 3 || d.Any(x => x.Length == 0 || !x.All(c => char.IsLetterOrDigit(c) || c == '_')))
                throw new ArgumentException(Sprak.T("vboppslag må skrives som vboppslag:TABELL.KOLONNE.VERDI, f.eks. vboppslag:Cur.ISO.CurNo"));
            return d;
        }

        /// <summary>Fra 1.90: slår opp verdien i en tabell i Visma Business (f.eks. ISO-kode → CurNo i Cur). Tom verdi gir null
        /// (0 eller tom i måltabellen). Tabellen leses én gang per kjøring.</summary>
        private object VbSlaa(string arg, object v)
        {
            var d = VbOppslagDeler(arg);
            string s = Tekst(v).Trim();
            if (s == "") return null;
            Dictionary<string, object> tabell;
            if (!vbTabeller.TryGetValue(arg, out tabell))
            {
                if (VbOppslag == null) throw new InvalidOperationException(Sprak.T("vboppslag krever tilkobling til Visma Business-databasen"));
                tabell = VbOppslag(d[0], d[1], d[2]);
                vbTabeller[arg] = tabell;
            }
            object r;
            if (tabell.TryGetValue(s, out r)) return r;
            throw new ArgumentException(Sprak.T("Verdien '{0}' finnes ikke i {1}.{2} i Visma Business", s, d[0], d[1]));
        }

        private object Slaa(string navn, object v, bool sammeHvisMangler)
        {
            if (string.IsNullOrEmpty(navn)) throw new ArgumentException(Sprak.T("lookup mangler navn"));
            Dictionary<string, string> tabell;
            if (!oppslag.TryGetValue(navn, out tabell))
            {
                tabell = LesKodefil(Path.Combine(kodeMappe, navn + ".csv"));
                oppslag[navn] = tabell;
            }
            string nokkel = Tekst(v).Trim();
            string ut;
            if (tabell.TryGetValue(nokkel, out ut)) return ut;
            if (sammeHvisMangler) return nokkel;
            if (tabell.TryGetValue("*", out ut)) return ut;
            // Fra 1.97 (Tom): ingen treff og ingen *-linje i filen gir 999 i stedet for radfeil. Verdiene meldes i aktivitetsvinduet.
            Dictionary<string, int> mangler;
            if (!ingenTreff.TryGetValue(navn, out mangler))
            {
                mangler = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                ingenTreff[navn] = mangler;
            }
            int n;
            mangler.TryGetValue(nokkel, out n);
            mangler[nokkel] = n + 1;
            return IngenTreffVerdi;
        }

        /// <summary>Fra 1.97: verdien lookup gir når koden ikke finnes i kodemapping-filen og filen ikke har en *-linje.</summary>
        public const string IngenTreffVerdi = "999";

        /// <summary>Fra 1.97: lookup uten treff per kodemapping-fil: verdi → antall rader. Tømmes av <see cref="MeldIngenTreff"/>.</summary>
        private readonly Dictionary<string, Dictionary<string, int>> ingenTreff =
            new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Fra 1.97: tekstene om lookup uten treff siden forrige gang (én per kodemapping-fil), og tømmer listen.</summary>
        public List<string> IngenTreff()
        {
            var ut = new List<string>();
            foreach (var p in ingenTreff.OrderBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
            {
                var verdier = p.Value.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                    .Select(x => (x.Key == "" ? Sprak.T("(tom verdi)") : x.Key) + " (" + x.Value.ToString("N0", Sprak.Kultur) + ")").ToList();
                ut.Add(Sprak.T("{0:N0} rader har verdier som ikke finnes i kodemapping {1}.csv, og fikk {2}: {3}",
                    p.Value.Values.Sum(), p.Key, IngenTreffVerdi, Motor.Kort(verdier)));
            }
            ingenTreff.Clear();
            return ut;
        }

        /// <summary>Fra 1.97: skriver lookup uten treff som advarsler i aktivitetsvinduet.</summary>
        public void MeldIngenTreff()
        {
            foreach (var t in IngenTreff()) Logg.Advarsel("  " + t);
        }

        /// <summary>CSV med semikolon: M3;VB. Første linje er overskrift. Linjer som starter med # ignoreres.</summary>
        public static Dictionary<string, string> LesKodefil(string fil)
        {
            var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(fil)) throw new FileNotFoundException(Sprak.T("Finner ikke kodemapping {0}", fil));
            bool forste = true;
            foreach (var linje in File.ReadAllLines(fil, Encoding.UTF8))
            {
                if (forste) { forste = false; continue; }
                if (linje.Trim() == "" || linje.TrimStart().StartsWith("#")) continue;
                var deler = linje.Split(';');
                if (deler.Length < 2) continue;
                d[deler[0].Trim()] = deler[1].Trim();
            }
            return d;
        }

        public Nummerkart Kart(string serie)
        {
            Nummerkart k;
            if (!nummerkart.TryGetValue(serie, out k))
            {
                var def = inn.Serie(serie);
                bool beholdAlle = def.BeholdAlleTall ?? string.Equals(serie, "kunde", StringComparison.OrdinalIgnoreCase);
                k = new Nummerkart(Path.Combine(kodeMappe, "nummerkart_" + serie + ".csv"), def.Start, def.BeholdTall != false, beholdAlle);
                if (beholdAlle && k.Omnummerert > 0)
                    Logg.Advarsel("  " + Sprak.T("nummerkart_{0}.csv gir {1:N0} M3-numre et annet nummer fra en tidligere kjøring. Skal M3-numrene beholdes, må filen slettes (og databasen gjenopprettes fra backup) før ny kjøring.", serie, k.Omnummerert));
                nummerkart[serie] = k;
            }
            return k;
        }

        /// <summary>Nummerkartet for numre som Visma NXT tildeler selv (fra 1.63): M3-nøkkel → nummeret NXT ga. Lagres i nummerkart_nxt_SERIE.csv.</summary>
        public Nummerkart NxtKart(string serie)
        {
            Nummerkart k;
            string navn = "nxt_" + serie;
            if (!nummerkart.TryGetValue(navn, out k))
            {
                k = new Nummerkart(Path.Combine(kodeMappe, "nummerkart_" + navn + ".csv"), 1, false);
                nummerkart[navn] = k;
            }
            return k;
        }

        public void LagreNummerkart() { foreach (var k in nummerkart.Values) k.Lagre(); }
        public void ForkastNummerkart() { nummerkart.Clear(); }
    }

    /// <summary>
    /// Oversetter M3-nøkler (f.eks. kundenummer som kan inneholde bokstaver) til heltall i Visma Business.
    /// Rene tall beholdes. Andre får nytt nummer fra seriens startverdi. Kartet lagres i kodemapping\nummerkart_SERIE.csv
    /// slik at ordre og reskontro får samme nummer som kunden fikk.
    /// </summary>
    public class Nummerkart
    {
        private readonly string fil;
        private readonly Dictionary<string, int> kart = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<int> brukt = new HashSet<int>();
        private int neste;
        private bool endret;
        private readonly bool beholdTall, beholdAlle;
        /// <summary>Antall M3-nøkler som er rene tall, men har fått et annet nummer i kartet (fra en kjøring før BeholdAlleTall).</summary>
        public int Omnummerert { get; private set; }

        public Nummerkart(string fil, int start, bool beholdTall) : this(fil, start, beholdTall, false) { }

        public Nummerkart(string fil, int start, bool beholdTall, bool beholdAlle)
        {
            this.fil = fil;
            this.beholdTall = beholdTall || beholdAlle;
            this.beholdAlle = beholdAlle;
            neste = start;
            if (File.Exists(fil))
            {
                foreach (var linje in File.ReadAllLines(fil, Encoding.UTF8).Skip(1))
                {
                    var d = linje.Split(';');
                    int n;
                    if (d.Length >= 2 && int.TryParse(d[1], out n))
                    {
                        kart[d[0]] = n; brukt.Add(n);
                        int m3;
                        if (int.TryParse(d[0], NumberStyles.None, CultureInfo.InvariantCulture, out m3) && m3 > 0 && m3 != n) Omnummerert++;
                    }
                }
            }
        }

        public int Nummer(string m3)
        {
            if (m3 == "") return 0;
            int n;
            if (kart.TryGetValue(m3, out n)) return n;
            if (beholdTall && int.TryParse(m3, NumberStyles.None, CultureInfo.InvariantCulture, out n) && n > 0 && (beholdAlle || n < neste))
            {
                // Rent tall: beholdes (under serien, eller alle med BeholdAlleTall). Er nummeret alt gitt til en annen nøkkel, får raden nytt nummer.
                if (!brukt.Contains(n))
                {
                    kart[m3] = n; brukt.Add(n);
                    if (beholdAlle) endret = true;   // lagres, så serien aldri gir det samme nummeret til en annen nøkkel
                    return n;
                }
            }
            while (brukt.Contains(neste)) neste++;
            n = neste++;
            kart[m3] = n; brukt.Add(n); endret = true;
            return n;
        }

        /// <summary>Om M3-nøkkelen allerede har et nummer i kartet.</summary>
        public bool Finnes(string m3, out int n) { return kart.TryGetValue(m3, out n); }

        /// <summary>Fjerner M3-nøklene som har fått dette nummeret (når raden er slettet i Visma NXT, fra 1.65).</summary>
        public void FjernNummer(int n)
        {
            foreach (var k in kart.Where(x => x.Value == n).Select(x => x.Key).ToList()) { kart.Remove(k); endret = true; }
            brukt.Remove(n);
        }

        /// <summary>Setter nummeret for en M3-nøkkel (brukes for numre som Visma NXT tildeler).</summary>
        public void Sett(string m3, int n)
        {
            int gml;
            if (kart.TryGetValue(m3, out gml) && gml == n) return;
            kart[m3] = n; brukt.Add(n); endret = true;
        }

        public void Lagre()
        {
            if (!endret) return;
            var sb = new StringBuilder("M3;VB\r\n");
            foreach (var kv in kart.Where(k => !beholdTall || beholdAlle || k.Key != k.Value.ToString(CultureInfo.InvariantCulture)).OrderBy(k => k.Value))
                sb.AppendFormat("{0};{1}\r\n", kv.Key, kv.Value);
            File.WriteAllText(fil, sb.ToString(), Encoding.UTF8);
            endret = false;
        }
    }
}
