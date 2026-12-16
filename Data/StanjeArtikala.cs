using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    /// <summary>
    /// Stanje artikala (u prodajnoj jedinici mere).
    ///
    /// Stanje se vodi samo za artikle bez normativa (Artikli.normativ = 0). Artikal sa normativom
    /// se ne popisuje i nema stanje - njegova prodaja troši sastojke iz tabele Normativi
    /// (IdArt = artikal koji se prodaje, Id = sastojak, kol = količina sastojka po porciji).
    /// Sastojak koji i sam ima normativ razvija se do krajnjih sastojaka.
    ///
    /// ArtikliStanje - stanje artikla na početku dana Datum (popis). Povremeno se unosi novo stanje
    ///   sa novim datumom i stanje se dalje računa od tog datuma.
    /// Nabavka - nabavke; Kolicina je u jedinici kupovine, u stanje ulazi Kolicina x OdnosKupProd.
    ///
    /// Stanje = poslednji popis (Datum &lt;= dan)
    ///        + nabavke od datuma popisa (uključujući taj dan)
    ///        - prodato od datuma popisa (NarucenoStavke: Komada x DeoPorcije, preko normativa)
    ///        - poručeno na otvorenim stolovima (KonobStoloviStavke, pre naplate).
    /// Tabele Kuhinja* ne utiču na stanje. Artikal bez popisa počinje od 0.
    /// </summary>
    public static class StanjeArtikala
    {
        public const string PocetniDatum = "2026-01-01";
        public const double PocetnoStanje = 10;

        /// <summary>
        /// Pravi tabele ArtikliStanje i Nabavka ako ne postoje. Kad se ArtikliStanje pravi prvi put,
        /// upisuje se početno stanje 10 na dan 1.1.2026. za sve artikle.
        /// </summary>
        public static void ObezbediTabele(SqliteConnection con)
        {
            bool novaTabela;
            using (var cmd = new SqliteCommand(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'ArtikliStanje'", con))
                novaTabela = Convert.ToInt64(cmd.ExecuteScalar()) == 0;

            using (SqliteTransaction txn = con.BeginTransaction())
            {
                string[] sema =
                {
                    "CREATE TABLE IF NOT EXISTS ArtikliStanje (" +
                    "IdArtikal INTEGER NOT NULL, Stanje FLOAT NOT NULL DEFAULT 0, Datum DATE NOT NULL, " +
                    "PRIMARY KEY (IdArtikal, Datum))",
                    "CREATE TABLE IF NOT EXISTS Nabavka (" +
                    "IdNabavka INTEGER PRIMARY KEY AUTOINCREMENT, Datum DATE NOT NULL, IdArtikal INTEGER NOT NULL, " +
                    "Kolicina FLOAT NOT NULL DEFAULT 0, OdnosKupProd FLOAT NOT NULL DEFAULT 1, " +
                    "NabavnaCena FLOAT NOT NULL DEFAULT 0, Dobavljac TEXT NOT NULL DEFAULT '', " +
                    "Napomena TEXT NOT NULL DEFAULT '', VremeUnosa TEXT NOT NULL DEFAULT '')",
                    "CREATE INDEX IF NOT EXISTS IX_Nabavka_Artikal ON Nabavka (IdArtikal, Datum)",
                    "CREATE INDEX IF NOT EXISTS IX_NarucenoStavke_Artikal ON NarucenoStavke (IdArtikal)"
                };
                foreach (string sql in sema)
                    using (var cmd = new SqliteCommand(sql, con, txn))
                        cmd.ExecuteNonQuery();

                if (novaTabela)
                    using (var cmd = new SqliteCommand(
                        "INSERT INTO ArtikliStanje (IdArtikal, Stanje, Datum) " +
                        "SELECT IdArtikal, @stanje, @datum FROM Artikli", con, txn))
                    {
                        cmd.Parameters.AddWithValue("@stanje", PocetnoStanje);
                        cmd.Parameters.AddWithValue("@datum", PocetniDatum);
                        cmd.ExecuteNonQuery();
                    }

                txn.Commit();
            }
        }

        public static string DanIso(DateTime dan)
        {
            return dan.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        #region Normativi

        private class PodaciArtikla
        {
            public bool Normativ;
            public string JmProdaja, JmKupovina;
            public double Odnos;
        }

        /// <summary>
        /// Za svaki artikal koji se prodaje: koji artikli sa stanjem se troše i koliko po jednoj porciji.
        /// Artikal bez normativa troši sam sebe (faktor 1); normativ bez sastojaka ne troši ništa.
        /// </summary>
        private class Mapa
        {
            public readonly Dictionary<long, PodaciArtikla> Artikli = new Dictionary<long, PodaciArtikla>();
            public readonly Dictionary<long, Dictionary<long, double>> Potrosnja = new Dictionary<long, Dictionary<long, double>>();
        }

        private static string Jm(object v)
        {
            return (Convert.ToString(v) ?? "").Trim().ToLowerInvariant().TrimEnd('.', ',');
        }

        private static Mapa UcitajMapu(SqliteConnection con)
        {
            var mapa = new Mapa();
            using (var cmd = new SqliteCommand(
                "SELECT IdArtikal, IFNULL(normativ, 0), ProdajnaJedMere, meraKupovina, IFNULL(OdnosKupProd, 1) FROM Artikli", con))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    mapa.Artikli[r.GetInt64(0)] = new PodaciArtikla
                    {
                        Normativ = r.GetInt64(1) == 1,
                        JmProdaja = Jm(r.GetValue(2)),
                        JmKupovina = Jm(r.GetValue(3)),
                        Odnos = r.IsDBNull(4) ? 1 : r.GetDouble(4)
                    };

            var sastojci = new Dictionary<long, List<(long id, double kol, string jm)>>();
            using (var cmd = new SqliteCommand("SELECT IdArt, Id, IFNULL(kol, 0), jm FROM Normativi", con))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                {
                    long idArt = r.GetInt64(0);
                    if (!sastojci.TryGetValue(idArt, out var lista)) sastojci[idArt] = lista = new List<(long, double, string)>();
                    lista.Add((r.GetInt64(1), r.GetDouble(2), Jm(r.GetValue(3))));
                }

            foreach (long id in mapa.Artikli.Keys)
                mapa.Potrosnja[id] = Razvij(mapa, sastojci, id, new HashSet<long>());
            return mapa;
        }

        private static Dictionary<long, double> Razvij(Mapa mapa, Dictionary<long, List<(long id, double kol, string jm)>> sastojci,
                                                       long id, HashSet<long> putanja)
        {
            var rezultat = new Dictionary<long, double>();
            // Nepoznat artikal (sastojak obrisan iz šifarnika) se ne prati
            if (!mapa.Artikli.TryGetValue(id, out PodaciArtikla art)) return rezultat;
            if (!art.Normativ)
            {
                rezultat[id] = 1;
                return rezultat;
            }
            // Zaštita od kružnog normativa (A sadrži B, B sadrži A)
            if (!putanja.Add(id) || !sastojci.TryGetValue(id, out var lista)) return rezultat;

            foreach (var s in lista)
            {
                double kol = s.kol;
                // Količina u jedinici kupovine sastojka (npr. l za sok koji se prodaje na komad) preračunava se u prodajnu
                if (mapa.Artikli.TryGetValue(s.id, out PodaciArtikla sast) && !sast.Normativ &&
                    s.jm != "" && s.jm == sast.JmKupovina && s.jm != sast.JmProdaja && sast.Odnos > 0)
                    kol *= sast.Odnos;

                foreach (var kv in Razvij(mapa, sastojci, s.id, putanja))
                    rezultat[kv.Key] = (rezultat.TryGetValue(kv.Key, out double f) ? f : 0) + kv.Value * kol;
            }
            putanja.Remove(id);
            return rezultat;
        }

        /// <summary>
        /// Puni privremenu tabelu temp.Mapa (IdProdaje, IdStanja, Faktor) na datoj konekciji
        /// </summary>
        private static Mapa NapuniMapu(SqliteConnection con)
        {
            Mapa mapa = UcitajMapu(con);
            using (var txn = con.BeginTransaction())
            {
                using (var cmd = new SqliteCommand(
                    "CREATE TEMP TABLE IF NOT EXISTS Mapa (IdProdaje INTEGER NOT NULL, IdStanja INTEGER NOT NULL, Faktor REAL NOT NULL)", con, txn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SqliteCommand("DELETE FROM temp.Mapa", con, txn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SqliteCommand("INSERT INTO temp.Mapa VALUES (@p, @s, @f)", con, txn))
                {
                    var p = cmd.Parameters.Add("@p", SqliteType.Integer);
                    var s = cmd.Parameters.Add("@s", SqliteType.Integer);
                    var f = cmd.Parameters.Add("@f", SqliteType.Real);
                    foreach (var art in mapa.Potrosnja)
                        foreach (var kv in art.Value)
                        {
                            p.Value = art.Key; s.Value = kv.Key; f.Value = kv.Value;
                            cmd.ExecuteNonQuery();
                        }
                }
                using (var cmd = new SqliteCommand("CREATE INDEX IF NOT EXISTS temp.IX_Mapa ON Mapa (IdProdaje)", con, txn))
                    cmd.ExecuteNonQuery();
                txn.Commit();
            }
            return mapa;
        }

        #endregion

        /// <summary>
        /// SQL obračuna za artikle sa stanjem (svi ili samo filterArtikala, npr. "IN (1,2,3)").
        /// Kolone: IdArtikal, Od (datum poslednjeg popisa), Pocetno, Nabavljeno, Prodato, NaStolovima, Stanje.
        /// Parametri: @dan (yyyy-MM-dd), @stolovi (1 = oduzima i otvorene stolove). Traži temp.Mapa.
        /// </summary>
        private static string SqlStanja(string filterArtikala)
        {
            string uslov = filterArtikala == null ? "" : " AND a.IdArtikal " + filterArtikala;
            return
                "WITH b AS (" +
                "  SELECT a.IdArtikal, " +
                "    (SELECT MAX(st.Datum) FROM ArtikliStanje st WHERE st.IdArtikal = a.IdArtikal AND st.Datum <= @dan) AS Od " +
                "  FROM Artikli a WHERE IFNULL(a.normativ, 0) <> 1" + uslov +
                "), n AS (" +
                "  SELECT n.IdArtikal, SUM(n.Kolicina * n.OdnosKupProd) AS Kol FROM Nabavka n " +
                "  JOIN b ON b.IdArtikal = n.IdArtikal " +
                "  WHERE n.Datum >= IFNULL(b.Od, '') AND n.Datum <= @dan GROUP BY n.IdArtikal" +
                "), p AS (" +
                "  SELECT m.IdStanja AS IdArtikal, SUM(s.Komada * IFNULL(s.DeoPorcije, 1) * m.Faktor) AS Kol " +
                "  FROM NarucenoStavke s JOIN temp.Mapa m ON m.IdProdaje = s.IdArtikal " +
                "  JOIN b ON b.IdArtikal = m.IdStanja " +
                "  JOIN NarucenoZaglavlje z ON z.IdZaglavlje = s.IdZaglavlje " +
                "  WHERE date(z.vremePlacanja) >= IFNULL(b.Od, '') AND date(z.vremePlacanja) <= @dan GROUP BY m.IdStanja" +
                "), o AS (" +
                "  SELECT m.IdStanja AS IdArtikal, SUM(k.Komada * IFNULL(k.DeoPorcije, 1) * m.Faktor) AS Kol " +
                "  FROM KonobStoloviStavke k JOIN temp.Mapa m ON m.IdProdaje = k.IdArtikal " +
                "  JOIN b ON b.IdArtikal = m.IdStanja WHERE @stolovi = 1 GROUP BY m.IdStanja" +
                "), x AS (" +
                "  SELECT b.IdArtikal, b.Od, " +
                "    CAST(IFNULL((SELECT st.Stanje FROM ArtikliStanje st WHERE st.IdArtikal = b.IdArtikal AND st.Datum = b.Od), 0) AS REAL) AS Pocetno, " +
                "    CAST(IFNULL(n.Kol, 0) AS REAL) AS Nabavljeno, CAST(IFNULL(p.Kol, 0) AS REAL) AS Prodato, " +
                "    CAST(IFNULL(o.Kol, 0) AS REAL) AS NaStolovima " +
                "  FROM b LEFT JOIN n ON n.IdArtikal = b.IdArtikal LEFT JOIN p ON p.IdArtikal = b.IdArtikal " +
                "  LEFT JOIN o ON o.IdArtikal = b.IdArtikal" +
                ") " +
                "SELECT x.*, CAST(Pocetno + Nabavljeno - Prodato - NaStolovima AS REAL) AS Stanje FROM x";
        }

        /// <summary>
        /// Izvršava upit nad obračunom stanja (CTE "s" sa kolonama iz SqlStanja) za dan.
        /// saStolovima = oduzima i ono što je poručeno na otvorenim stolovima.
        /// </summary>
        public static DataTable Citaj(string upitNadS, DateTime dan, bool saStolovima, IEnumerable<long> artikli = null)
        {
            string filter = artikli == null ? null : "IN (" + string.Join(",", artikli.Distinct().DefaultIfEmpty(-1)) + ")";
            DataTable dt = new DataTable();
            using (var con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                NapuniMapu(con);
                using (var cmd = new SqliteCommand("WITH s AS (" + SqlStanja(filter) + ") " + upitNadS, con))
                {
                    cmd.Parameters.AddWithValue("@dan", DanIso(dan));
                    cmd.Parameters.AddWithValue("@stolovi", saStolovima ? 1 : 0);
                    using (SqliteDataReader rdr = cmd.ExecuteReader())
                        dt.Load(rdr);
                }
            }
            // Prazan rezultat: SQLite ne zna tipove izračunatih kolona (byte[]) - prikazuju se kao tekst
            if (dt.Rows.Count == 0)
                foreach (DataColumn c in dt.Columns)
                    if (c.DataType == typeof(byte[])) c.DataType = typeof(string);
            return dt;
        }

        /// <summary>
        /// Trenutno stanje (danas, sa otvorenim stolovima) za artikle sa stanjem
        /// </summary>
        public static Dictionary<long, double> Trenutno(IEnumerable<long> artikli)
        {
            var rezultat = new Dictionary<long, double>();
            foreach (DataRow r in Citaj("SELECT IdArtikal, Stanje FROM s", DateTime.Today, true, artikli).Rows)
                rezultat[Convert.ToInt64(r[0])] = Convert.ToDouble(r[1]);
            return rezultat;
        }

        public static double Trenutno(long idArtikal)
        {
            return Trenutno(new[] { idArtikal }).TryGetValue(idArtikal, out double s) ? s : 0;
        }

        /// <summary>
        /// Koliko porcija svakog artikla koji se prodaje može da se poruči: za artikal sa stanjem to je stanje,
        /// za normativ najmanji odnos (stanje sastojka / potrošnja po porciji) preko svih sastojaka.
        /// Normativ bez sastojaka nije ograničen (double.PositiveInfinity).
        /// naCekanju - porcije koje su upravo unete, a još nisu upisane u bazu (IdArtikal -> Komada x DeoPorcije).
        /// </summary>
        public static Dictionary<long, double> Dostupno(IEnumerable<long> prodajni, IDictionary<long, double> naCekanju = null)
        {
            return Dostupno(prodajni, naCekanju, out _);
        }

        /// <summary>
        /// Artikli (od zadatih) koji mogu da se ponude za unos po stolovima - vidi MozeDaSePonudi
        /// </summary>
        public static HashSet<long> ZaPonudu(IEnumerable<long> prodajni, IDictionary<long, double> naCekanju = null)
        {
            Dictionary<long, double> dostupno = Dostupno(prodajni, naCekanju, out Mapa mapa);
            return new HashSet<long>(dostupno.Where(kv =>
                MozeDaSePonudi(mapa.Artikli.TryGetValue(kv.Key, out PodaciArtikla a) && a.Normativ, kv.Value))
                .Select(kv => kv.Key));
        }

        private static Dictionary<long, double> Dostupno(IEnumerable<long> prodajni, IDictionary<long, double> naCekanju, out Mapa mapa)
        {
            List<long> ids = prodajni.Distinct().ToList();
            var rezultat = new Dictionary<long, double>();
            mapa = null;
            if (ids.Count == 0) return rezultat;

            using (var con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                mapa = UcitajMapu(con);
            }

            // Sastojci (artikli sa stanjem) koje troše traženi artikli
            var potrebni = new HashSet<long>();
            foreach (long id in ids)
                if (mapa.Potrosnja.TryGetValue(id, out var p)) potrebni.UnionWith(p.Keys);
            Dictionary<long, double> stanje = Trenutno(potrebni);

            // Ono što je uneto, a nije još upisano, troši sastojke kao i prodaja
            if (naCekanju != null)
                foreach (var kv in naCekanju)
                    if (mapa.Potrosnja.TryGetValue(kv.Key, out var p))
                        foreach (var s in p)
                            if (stanje.ContainsKey(s.Key)) stanje[s.Key] -= kv.Value * s.Value;

            foreach (long id in ids)
            {
                double dostupno = double.PositiveInfinity;
                if (mapa.Potrosnja.TryGetValue(id, out var p))
                    foreach (var s in p)
                        if (s.Value > 0)
                            dostupno = Math.Min(dostupno, (stanje.TryGetValue(s.Key, out double st) ? st : 0) / s.Value);
                rezultat[id] = dostupno;
            }
            return rezultat;
        }

        /// <summary>
        /// Da li artikal može da se ponudi za unos: artikal sa stanjem ako ga ima (stanje > 0),
        /// normativ ako svih sastojaka ima bar za jednu porciju.
        /// </summary>
        public static bool MozeDaSePonudi(bool normativ, double dostupno)
        {
            return normativ ? dostupno >= 1 - 1e-9 : dostupno > 1e-9;
        }

        /// <summary>
        /// Upisuje jednu nabavku. Odnos kupovne i prodajne jedinice se pamti uz nabavku,
        /// da kasnija izmena odnosa u šifarniku ne promeni stara stanja.
        /// </summary>
        public static void DodajNabavku(DateTime datum, long idArtikal, double kolicina, double odnosKupProd,
                                        double nabavnaCena, string dobavljac, string napomena)
        {
            using (var con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                using (var cmd = new SqliteCommand(
                    "INSERT INTO Nabavka (Datum, IdArtikal, Kolicina, OdnosKupProd, NabavnaCena, Dobavljac, Napomena, VremeUnosa) " +
                    "VALUES (@datum, @art, @kol, @odnos, @cena, @dob, @nap, @vreme)", con))
                {
                    cmd.Parameters.AddWithValue("@datum", DanIso(datum));
                    cmd.Parameters.AddWithValue("@art", idArtikal);
                    cmd.Parameters.AddWithValue("@kol", kolicina);
                    cmd.Parameters.AddWithValue("@odnos", odnosKupProd);
                    cmd.Parameters.AddWithValue("@cena", nabavnaCena);
                    cmd.Parameters.AddWithValue("@dob", dobavljac ?? "");
                    cmd.Parameters.AddWithValue("@nap", napomena ?? "");
                    cmd.Parameters.AddWithValue("@vreme", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void ObrisiNabavku(long idNabavka)
        {
            using (var con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                using (var cmd = new SqliteCommand("DELETE FROM Nabavka WHERE IdNabavka = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", idNabavka);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Upisuje popis na dan: vrednost upisuje (ili menja) stanje artikla na taj dan,
        /// null briše ranije uneto stanje za taj dan. Sve u jednoj transakciji.
        /// </summary>
        public static void SnimiPopis(DateTime datum, IEnumerable<KeyValuePair<long, double?>> stavke)
        {
            using (var con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                using (var txn = con.BeginTransaction())
                using (var upis = new SqliteCommand(
                    "INSERT OR REPLACE INTO ArtikliStanje (IdArtikal, Stanje, Datum) VALUES (@id, @stanje, @datum)", con, txn))
                using (var brisanje = new SqliteCommand(
                    "DELETE FROM ArtikliStanje WHERE IdArtikal = @id AND Datum = @datum", con, txn))
                {
                    string dan = DanIso(datum);
                    foreach (var s in stavke)
                    {
                        SqliteCommand cmd = s.Value.HasValue ? upis : brisanje;
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@id", s.Key);
                        cmd.Parameters.AddWithValue("@datum", dan);
                        if (s.Value.HasValue) cmd.Parameters.AddWithValue("@stanje", s.Value.Value);
                        cmd.ExecuteNonQuery();
                    }
                    txn.Commit();
                }
            }
        }
    }
}
