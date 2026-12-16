using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    /// <summary>
    /// Import podataka: zamena kompletnih Kategorija, Podkategorija i Artikala iz tri Excel fajla.
    /// Fajlovi se proveravaju međusobno (podkategorije prema fajlu kategorija, artikli prema fajlu podkategorija).
    /// Ništa se ne menja ako postoji i jedna greška; zamena ide u jednoj transakciji, uz rezervnu kopiju baze.
    /// Šifre posle zamene kreću od 1.
    /// </summary>
    public class ZamenaSifarnika
    {
        public class Rezultat
        {
            public List<string> Greske = new List<string>();
            public List<Dictionary<string, object>> Kategorije, Podkategorije, Artikli;
        }

        // Tabele sa istorijom koje sprečavaju zamenu (računi, otvoreni stolovi, kuhinja)
        private static readonly (string tabela, string opis)[] Blokade =
        {
            ("NarucenoZaglavlje", "izdatih računa"),
            ("NarucenoStavke", "stavki izdatih računa"),
            ("KonobStoloviStavke", "stavki na otvorenim stolovima"),
            ("KuhinjaStavke", "porudžbina za kuhinju"),
            ("NarucenoZaposleni", "porudžbina zaposlenih"),
            ("Nabavka", "unetih nabavki")
        };

        // Tabele vezane za artikle koje se prazne pri zameni (bez starih artikala nemaju smisla)
        private static readonly string[] PraznjenjeUz = { "ArtikliZaZaposlene", "ArtikliPrilog", "ArtikliKojiImajuPrilog", "ArtikliStanje" };

        private readonly string konekcija = Window2.konekcija;

        /// <summary>
        /// Vraća objašnjenje zašto zamena nije dozvoljena, ili null ako jeste
        /// </summary>
        public string RazlogBlokade()
        {
            var nadjeno = new List<string>();
            using (var con = new SqliteConnection(konekcija))
            {
                con.Open();
                foreach (var b in Blokade)
                {
                    try
                    {
                        using (var cmd = new SqliteCommand("SELECT COUNT(*) FROM " + b.tabela, con))
                        {
                            long n = Convert.ToInt64(cmd.ExecuteScalar());
                            if (n > 0) nadjeno.Add(n + " " + b.opis);
                        }
                    }
                    catch (SqliteException) { /* tabela ne postoji - nema podataka */ }
                }
            }
            if (nadjeno.Count == 0) return null;

            return "Import podataka nije moguć jer baza već sadrži: " + string.Join(", ", nadjeno) + ".\n\n" +
                   "Zašto: zamena briše sve artikle i dodeljuje im nove šifre, pa bi postojeći računi i otvoreni stolovi " +
                   "pokazivali na pogrešne ili nepostojeće artikle.\n\n" +
                   "Šta uraditi: Import podataka je namenjen samo početnom podešavanju restorana, pre prvog rada kase. " +
                   "Postojeće artikle, kategorije i podkategorije menjajte na njihovim stranicama u Šifarniku.";
        }

        /// <summary>
        /// Čita i proverava sva tri fajla. Ne menja bazu.
        /// </summary>
        public Rezultat Proveri(string fajlKategorije, string fajlPodkategorije, string fajlArtikli)
        {
            var rez = new Rezultat();

            // 1) Kategorije - šifre 1..n po redosledu u fajlu
            var exKat = SifarnikTabele.Kategorije.NapraviExcel(null);
            var rKat = exKat.Proveri(fajlKategorije, proveriBazu: false);
            DodajGreske(rez, "Kategorije", rKat.Greske);
            rez.Kategorije = DodeliSifre(rKat.Redovi, "IdKat");
            DataTable katNazivi = Nazivi(rez.Kategorije, "IdKat", "Kategorija");

            // 2) Podkategorije - kategorija se traži u fajlu kategorija
            var exPod = SifarnikTabele.Podkategorije.NapraviExcel(new Dictionary<string, FilterLookup>
            {
                { "IdKat", new FilterLookup { Tabela = katNazivi, ValueMember = "IdKat", DisplayMember = "Kategorija" } }
            });
            exPod.IzvorPovezanih = "u fajlu Kategorije (kolona Kategorija)";
            var rPod = exPod.Proveri(fajlPodkategorije, proveriBazu: false);
            DodajGreske(rez, "Podkategorije", rPod.Greske);
            rez.Podkategorije = DodeliSifre(rPod.Redovi, "IdKat1");
            DataTable podNazivi = Nazivi(rez.Podkategorije, "IdKat1", "PodKat");

            // 3) Artikli - podkategorija se traži u fajlu podkategorija
            var exArt = SifarnikTabele.Artikli.NapraviExcel(new Dictionary<string, FilterLookup>
            {
                { "IdKat1", new FilterLookup { Tabela = podNazivi, ValueMember = "IdKat1", DisplayMember = "PodKat" } }
            });
            exArt.IzvorPovezanih = "u fajlu Podkategorije (kolona PodKat)";
            var rArt = exArt.Proveri(fajlArtikli, proveriBazu: false);
            DodajGreske(rez, "Artikli", rArt.Greske);
            rez.Artikli = DodeliSifre(rArt.Redovi, "IdArtikal");

            return rez;
        }

        /// <summary>
        /// Pravi rezervnu kopiju baze, pa u jednoj transakciji briše i upisuje podatke.
        /// Vraća putanju rezervne kopije.
        /// </summary>
        public string Zameni(Rezultat rez)
        {
            string razlog = RazlogBlokade();
            if (razlog != null) throw new InvalidOperationException(razlog);

            string backup = NapraviRezervnuKopiju();

            using (var con = new SqliteConnection(konekcija))
            {
                con.Open();
                using (var txn = con.BeginTransaction())
                {
                    foreach (string t in PraznjenjeUz) Izvrsi(con, txn, "DELETE FROM " + t, true);
                    Izvrsi(con, txn, "DELETE FROM Artikli");
                    Izvrsi(con, txn, "DELETE FROM Kategorija1");
                    Izvrsi(con, txn, "DELETE FROM Kategorija");
                    Izvrsi(con, txn, "DELETE FROM sqlite_sequence WHERE name IN ('Kategorija', 'Kategorija1', 'Artikli')", true);

                    SifarnikTabele.Kategorije.NapraviExcel(null).Upisi(rez.Kategorije, con, txn);
                    SifarnikTabele.Podkategorije.NapraviExcel(null).Upisi(rez.Podkategorije, con, txn);
                    SifarnikTabele.Artikli.NapraviExcel(null).Upisi(rez.Artikli, con, txn);

                    // Novi artikli dobijaju početno stanje kao i pri prvom pravljenju tabele ArtikliStanje
                    Izvrsi(con, txn, "INSERT INTO ArtikliStanje (IdArtikal, Stanje, Datum) SELECT IdArtikal, " +
                        StanjeArtikala.PocetnoStanje.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                        ", '" + StanjeArtikala.PocetniDatum + "' FROM Artikli", true);

                    txn.Commit();
                }
            }
            return backup;
        }

        private string NapraviRezervnuKopiju()
        {
            string baza = new SqliteConnectionStringBuilder(konekcija).DataSource;
            string folder = Path.GetDirectoryName(Path.GetFullPath(baza));
            string putanja = Path.Combine(folder,
                Path.GetFileNameWithoutExtension(baza) + "_pre_importa_" + DateTime.Now.ToString("yyyy-MM-dd_HHmmss") + ".db");

            // VACUUM INTO pravi doslednu kopiju i dok je baza otvorena
            using (var con = new SqliteConnection(konekcija))
            {
                con.Open();
                using (var cmd = new SqliteCommand("VACUUM INTO @p", con))
                {
                    cmd.Parameters.AddWithValue("@p", putanja);
                    cmd.ExecuteNonQuery();
                }
            }
            return putanja;
        }

        private static void Izvrsi(SqliteConnection con, SqliteTransaction txn, string sql, bool tabelaMozdaNePostoji = false)
        {
            try
            {
                using (var cmd = new SqliteCommand(sql, con, txn)) cmd.ExecuteNonQuery();
            }
            catch (SqliteException) when (tabelaMozdaNePostoji) { }
        }

        private static void DodajGreske(Rezultat rez, string fajl, List<string> greske)
        {
            foreach (string g in greske) rez.Greske.Add("Fajl " + fajl + " - " + g);
        }

        private static List<Dictionary<string, object>> DodeliSifre(List<Dictionary<string, object>> redovi, string pk)
        {
            long id = 1;
            foreach (var r in redovi) r[pk] = id++;
            return redovi;
        }

        private static DataTable Nazivi(List<Dictionary<string, object>> redovi, string pk, string naziv)
        {
            var dt = new DataTable();
            dt.Columns.Add(pk, typeof(long));
            dt.Columns.Add(naziv, typeof(string));
            foreach (var r in redovi)
                if (r.TryGetValue(naziv, out object n)) dt.Rows.Add(r[pk], n);
            return dt;
        }
    }
}
