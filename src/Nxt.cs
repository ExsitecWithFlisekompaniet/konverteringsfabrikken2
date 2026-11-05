using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace Konverteringsfabrikken
{
    /// <summary>
    /// Tilkobling til Visma Business NXT (fra 1.57). NXT har ingen SQL-tilgang; alt går gjennom GraphQL-API-et.
    /// Fabrikken logger på som tjenesteapp (client credentials) i Visma Connect med klient-ID og klienthemmelighet
    /// fra Visma Developer Portal, og firmaet velges med useCompany(no: firma-ID).
    /// Kilde: docs.vismasoftware.no/businessnxtapi (Authentication → Services, Query Type).
    /// </summary>
    public class NxtKlient
    {
        private static string T(string tekst, params object[] a) { return Sprak.T(tekst, a); }

        public const string TokenAdresse = "https://connect.visma.com/connect/token";
        public const string GraphQlAdresse = "https://business.visma.net/api/graphql-service";
        public const string Scope = "business-graphql-service-api:access-group-based";

        private readonly Innstillinger inn;
        public int TidsavbruddMs = 60000;

        public NxtKlient(Innstillinger inn) { this.inn = inn; }

        /// <summary>Sjekker at feltene for NXT er fylt inn. Gir feilteksten, eller null når alt er i orden.</summary>
        public static string SjekkFelt(Innstillinger inn)
        {
            if (string.IsNullOrWhiteSpace(inn.NxtFirmaId)) return T("Firma-ID for Visma NXT er ikke fylt inn.");
            long n;
            if (!long.TryParse(inn.NxtFirmaId.Trim(), out n) || n <= 0) return T("Firma-ID for Visma NXT skal være et tall, f.eks. 9112233. Den står i Visma.net Admin eller i Business NXT.");
            if (string.IsNullOrWhiteSpace(inn.NxtKlientId)) return T("ISV-bruker for Visma NXT er ikke fylt inn.");
            if (string.IsNullOrEmpty(inn.NxtKlientHemmelighet)) return T("Klienthemmelighet for Visma NXT er ikke fylt inn.");
            return null;
        }

        /// <summary>Skjemaet som sendes til Visma Connect for å få token. Klient-ID og hemmelighet går i Basic-headeren, ikke her.</summary>
        public static string TokenSkjema()
        {
            return "grant_type=client_credentials&scope=" + Uri.EscapeDataString(Scope);
        }

        /// <summary>Basic-headeren med klient-ID og hemmelighet (RFC 6749 2.3.1: URL-kodet før base64).</summary>
        public static string BasicHeader(string klientId, string hemmelighet)
        {
            string par = Uri.EscapeDataString(klientId.Trim()) + ":" + Uri.EscapeDataString(hemmelighet ?? "");
            return "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(par));
        }

        /// <summary>En liten spørring som bare lykkes når tjenesteappen har tilgang til firmaet: første konto i kontoplanen.</summary>
        public static string TestSporring(string firmaId)
        {
            return "query { useCompany(no: " + long.Parse(firmaId.Trim()) + ") { generalLedgerAccount(first: 1) { totalCount items { accountNo name } } } }";
        }

        /// <summary>Tolker svaret på <see cref="TestSporring"/>. Ok med antall kontoer, eller feilmeldingene fra NXT.</summary>
        public static Tilkoblingstest TolkTestSvar(string json, string firmaId)
        {
            var js = new JavaScriptSerializer();
            Dictionary<string, object> svar;
            try { svar = js.Deserialize<Dictionary<string, object>>(json); }
            catch (Exception) { return new Tilkoblingstest { Tekst = T("Visma NXT: uventet svar fra API-et: {0}", Kort(json)) }; }
            if (svar == null) return new Tilkoblingstest { Tekst = T("Visma NXT: tomt svar fra API-et.") };

            var feil = new List<string>();
            object f;
            if (svar.TryGetValue("errors", out f) && f is IEnumerable)
                foreach (var e in (IEnumerable)f)
                {
                    var d = e as Dictionary<string, object>;
                    object m;
                    if (d != null && d.TryGetValue("message", out m) && m != null) feil.Add(m.ToString());
                }

            object data, firma, konto, antall;
            var dd = svar.TryGetValue("data", out data) ? data as Dictionary<string, object> : null;
            var fd = dd != null && dd.TryGetValue("useCompany", out firma) ? firma as Dictionary<string, object> : null;
            var kd = fd != null && fd.TryGetValue("generalLedgerAccount", out konto) ? konto as Dictionary<string, object> : null;
            if (kd != null && feil.Count == 0)
            {
                long n = kd.TryGetValue("totalCount", out antall) && antall != null ? Convert.ToInt64(antall) : 0;
                return new Tilkoblingstest { Ok = true, Tekst = T("Visma NXT: firma-ID {0}, {1:N0} kontoer i kontoplanen", firmaId.Trim(), n) };
            }
            if (feil.Count == 0) feil.Add(T("Fikk ikke tilgang til firmaet. Sjekk at tjenesteappen er lagt inn i Connect Application Access for firmaet."));
            return new Tilkoblingstest { Tekst = T("Visma NXT: firma-ID {0}: {1}", firmaId.Trim(), string.Join(" | ", feil)) };
        }

        /// <summary>Henter token fra Visma Connect. Kaster med en forståelig melding ved feil.</summary>
        public string HentToken()
        {
            string tekst;
            int status = Post(TokenAdresse, "application/x-www-form-urlencoded", TokenSkjema(),
                BasicHeader(inn.NxtKlientId, inn.NxtKlientHemmelighet), out tekst);
            Dictionary<string, object> svar = null;
            try { svar = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(tekst); } catch (Exception) { }
            object tok;
            if (status == 200 && svar != null && svar.TryGetValue("access_token", out tok) && tok != null) return tok.ToString();
            object feil, beskrivelse;
            string grunn = svar != null && svar.TryGetValue("error", out feil) && feil != null ? feil.ToString() : Kort(tekst);
            if (svar != null && svar.TryGetValue("error_description", out beskrivelse) && beskrivelse != null) grunn += " – " + beskrivelse;
            if (grunn == "invalid_client") grunn += " – " + T("sjekk ISV-bruker og klienthemmelighet");
            throw new InvalidOperationException(T("Visma NXT: fikk ikke token fra Visma Connect (HTTP {0}): {1}", status, grunn));
        }

        /// <summary>Kjører en GraphQL-spørring og gir svaret som tekst (JSON).</summary>
        public string Sporring(string token, string sporring)
        {
            string kropp = new JavaScriptSerializer().Serialize(new Dictionary<string, object> { { "query", sporring } });
            string tekst;
            int status = Post(GraphQlAdresse, "application/json", kropp, "Bearer " + token, out tekst);
            if (status == 401 || status == 403)
                throw new InvalidOperationException(T("Visma NXT: API-et avviste tilgangen (HTTP {0}). Sjekk at tjenesteappen er godkjent for Business NXT GraphQL Service API.", status));
            if (status != 200 && string.IsNullOrWhiteSpace(tekst))
                throw new InvalidOperationException(T("Visma NXT: API-et svarte HTTP {0}.", status));
            return tekst;
        }

        /// <summary>Test tilkoblinger: token, og så en liten spørring mot firmaet.</summary>
        public Tilkoblingstest Test()
        {
            string mangler = SjekkFelt(inn);
            if (mangler != null) return new Tilkoblingstest { Tekst = "Visma NXT: " + mangler };
            try
            {
                string token = HentToken();
                return TolkTestSvar(Sporring(token, TestSporring(inn.NxtFirmaId)), inn.NxtFirmaId);
            }
            catch (WebException ex) { return new Tilkoblingstest { Tekst = T("Visma NXT: får ikke kontakt med {0}: {1}", ex.Response == null ? "Visma" : ex.Response.ResponseUri.Host, ex.Message) }; }
            catch (Exception ex) { return new Tilkoblingstest { Tekst = ex.Message.StartsWith("Visma NXT") ? ex.Message : "Visma NXT: " + ex.Message }; }
        }

        /// <summary>Sender en GraphQL-forespørsel med variabler (fra 1.63, til importen). Gir HTTP-status og svaret som tekst.</summary>
        public int Post(string sporring, Dictionary<string, object> variabler, string token, out string svar)
        {
            var d = new Dictionary<string, object> { { "query", sporring } };
            if (variabler != null) d["variables"] = variabler;
            return Post(GraphQlAdresse, "application/json", new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(d), "Bearer " + token, out svar);
        }

        private int Post(string adresse, string type, string kropp, string autorisasjon, out string svar)
        {
            // .NET 4.8 bruker operativsystemets standard, men eldre Windows Server kan mangle TLS 1.2 som standard
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var req = (HttpWebRequest)WebRequest.Create(adresse);
            req.Method = "POST";
            req.ContentType = type;
            req.Accept = "application/json";
            req.UserAgent = "Konverteringsfabrikken/" + Versjon.Nummer;
            req.Timeout = TidsavbruddMs;
            req.Headers[HttpRequestHeader.Authorization] = autorisasjon;
            byte[] data = Encoding.UTF8.GetBytes(kropp);
            req.ContentLength = data.Length;
            using (var s = req.GetRequestStream()) s.Write(data, 0, data.Length);
            HttpWebResponse resp;
            try { resp = (HttpWebResponse)req.GetResponse(); }
            catch (WebException ex)
            {
                resp = ex.Response as HttpWebResponse;
                if (resp == null) throw;
            }
            using (resp)
            using (var r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            {
                svar = r.ReadToEnd();
                return (int)resp.StatusCode;
            }
        }

        private static string Kort(string s)
        {
            if (s == null) return "";
            s = s.Replace("\r", " ").Replace("\n", " ").Trim();
            return s.Length > 300 ? s.Substring(0, 300) + " …" : s;
        }
    }
}
