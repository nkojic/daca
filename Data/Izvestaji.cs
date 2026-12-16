using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    /// <summary>
    /// Definicija jednog izveštaja u prozoru Transakcije.
    /// Naziv - tekst stavke u levom meniju
    /// Naslov - naslov iznad tabele
    /// Ucitaj - vraća podatke izveštaja (null = izveštaj još nije implementiran)
    /// Detalji - podaci donje tabele za izabrani red gornje (null = izveštaj nema detalje)
    /// NaslovDetalja - naslov iznad donje tabele za izabrani red
    /// OpisReda - kratak opis izabranog reda (podnaslov i ime fajla PDF izveštaja)
    /// UcitajZaDan - umesto Ucitaj: izveštaj za dan izabran na stranici (prikazuje se izbor datuma)
    /// UcitajZaPeriod - umesto Ucitaj: izveštaj za period od-do izabran na stranici (oba dana uključena)
    /// IzmenljiveKolone - kolone donje tabele koje se mogu menjati (null = donja tabela samo za čitanje)
    /// ZabranaIzmene - razlog zašto detalji izabranog reda ne smeju da se menjaju (null = smeju)
    /// SnimiDetalje - upisuje izmenjene redove donje tabele u bazu
    /// Strana - umesto izveštaja prikazuje sopstvenu stranu (npr. unos nabavke)
    /// </summary>
    public class IzvestajDefinicija
    {
        public string Naziv { get; set; }
        public string Naslov { get; set; }
        public Func<DataTable> Ucitaj { get; set; }
        public Func<DataRowView, DataTable> Detalji { get; set; }
        public Func<DataRowView, string> NaslovDetalja { get; set; }
        public Func<DataRowView, string> OpisReda { get; set; }
        public Func<DateTime, DataTable> UcitajZaDan { get; set; }
        public Func<DateTime, DateTime, DataTable> UcitajZaPeriod { get; set; }
        public string[] IzmenljiveKolone { get; set; }
        public Func<DataRowView, string> ZabranaIzmene { get; set; }
        public Action<DataRowView, DataTable> SnimiDetalje { get; set; }
        public Func<System.Windows.Controls.UserControl> Strana { get; set; }

        public bool Implementiran => Ucitaj != null || UcitajZaDan != null || UcitajZaPeriod != null || Strana != null;
    }

    /// <summary>
    /// Registar izveštaja. Novi izveštaj se dodaje kao nova stavka u listi Svi -
    /// redosled u listi je redosled u levom meniju.
    /// </summary>
    public static class Izvestaji
    {
        public static List<IzvestajDefinicija> Svi = new List<IzvestajDefinicija>
        {
            new IzvestajDefinicija
            {
                Naziv = "Promet po danima",
                Naslov = "Promet po danima",
                Ucitaj = PrometPoDanima,
                Detalji = red => ProdajaZaDan((DateTime)red["Datum"]),
                NaslovDetalja = red => "Prodaja po artiklima za " + OpisDana(red),
                OpisReda = OpisDana
            },
            new IzvestajDefinicija
            {
                Naziv = "Promet",
                Naslov = "Promet",
                UcitajZaDan = RacuniZaDan,
                Detalji = red => StavkeRacuna(Convert.ToInt64(red["Br. računa"])),
                NaslovDetalja = red => "Stavke računa br. " + red["Br. računa"],
                OpisReda = red => "Račun br. " + red["Br. računa"] + ", " +
                    danRacuna.ToString("dd.MM.yyyy.") + " " + red["Vreme"],
                IzmenljiveKolone = new[] { "Komentar" },
                ZabranaIzmene = red => Convert.ToString(red["Fiskalni broj"]) != ""
                    ? "Fiskalizovan račun – stavke se ne mogu menjati (ispravka ide refundacijom)."
                    : null,
                SnimiDetalje = (red, dt) => SnimiKomentareStavki(Convert.ToInt64(red["Br. računa"]), dt)
            },
            new IzvestajDefinicija
            {
                Naziv = "Promet po konobarima",
                Naslov = "Promet po konobarima",
                UcitajZaPeriod = PrometPoKonobarima,
                Detalji = red => RacuniKonobara(Convert.ToString(red["Konobar"])),
                NaslovDetalja = red => "Računi – " + red["Konobar"] + ", " + OpisPerioda(),
                OpisReda = red => red["Konobar"] + ", " + OpisPerioda()
            },
            new IzvestajDefinicija
            {
                Naziv = "Stanje artikala",
                Naslov = "Stanje artikala",
                Ucitaj = StanjeSvihArtikala
            },
            new IzvestajDefinicija
            {
                Naziv = "Nabavka",
                Naslov = "Nabavka",
                Strana = () => new UcNabavka()
            },
            new IzvestajDefinicija
            {
                Naziv = "Popis",
                Naslov = "Popis",
                Strana = () => new UcPopis()
            },
        };

        /// <summary>
        /// Učitava podatke izveštaja. Kad upit ne vrati nijedan red, SQLite ne zna tipove
        /// izračunatih kolona i vraća ih kao byte[] - takve kolone se pretvaraju u tekst
        /// da bi prazna tabela normalno prikazala zaglavlja i filtere.
        /// </summary>
        private static DataTable Citaj(string sql)
        {
            DataTable dt = DatabaseHelper.ReaderTabela(Window2.konekcija, sql);
            if (dt.Rows.Count == 0)
                foreach (DataColumn c in dt.Columns)
                    if (c.DataType == typeof(byte[])) c.DataType = typeof(string);
            return dt;
        }

        private static string OpisDana(DataRowView red)
        {
            return ((DateTime)red["Datum"]).ToString("dd.MM.yyyy.") + " (" + red["Dan u nedelji"] + ")";
        }

        private static readonly string[] NaziviDana =
            { "Nedelja", "Ponedeljak", "Utorak", "Sreda", "Četvrtak", "Petak", "Subota" };

        /// <summary>
        /// Promet po danima iz NarucenoZaglavlje, NarucenoStavke i NarucenoZNacin.
        /// Promet = zbir stavki (cena x komada), Popust = promet x procenat popusta sa računa,
        /// Naplaćeno i podela po načinu plaćanja iz NarucenoZNacin.
        /// Refundirani računi su uključeni u promet i posebno prikazani u koloni Refundirano.
        /// </summary>
        private static DataTable PrometPoDanima()
        {
            // Zbirovi po računu se računaju podupitima da spajanje sa stavkama i
            // načinima plaćanja ne bi umnožilo redove zaglavlja
            string sql =
                "WITH r AS (" +
                "  SELECT date(z.vremePlacanja) AS Dan, IFNULL(z.Popust, 0.0) AS Popust, IFNULL(z.IsRefunded, 0) AS Refundiran," +
                "    IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS Promet," +
                "    IFNULL((SELECT SUM(s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS Komada," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), 0.0) AS Naplaceno," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Pazar'), 0.0) AS Pazar," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Kartica'), 0.0) AS Kartica," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Račun'), 0.0) AS Racun" +
                "  FROM NarucenoZaglavlje z WHERE date(z.vremePlacanja) IS NOT NULL" +
                ") " +
                "SELECT Dan, COUNT(*) AS \"Br. računa\", CAST(SUM(Komada) AS REAL) AS \"Komada\", " +
                "CAST(SUM(Promet) AS REAL) AS \"Promet\", CAST(SUM(Promet * Popust / 100.0) AS REAL) AS \"Popust\", " +
                "CAST(SUM(Naplaceno) AS REAL) AS \"Naplaćeno\", CAST(SUM(Pazar) AS REAL) AS \"Pazar\", " +
                "CAST(SUM(Kartica) AS REAL) AS \"Kartica\", CAST(SUM(Racun) AS REAL) AS \"Račun\", " +
                "CAST(SUM(CASE WHEN Refundiran = 1 THEN Naplaceno ELSE 0.0 END) AS REAL) AS \"Refundirano\" " +
                "FROM r GROUP BY Dan ORDER BY Dan DESC";

            DataTable dt = Citaj(sql);

            // Datum kao DateTime (ispravno sortiranje klikom na zaglavlje) i naziv dana u nedelji
            DataColumn datum = new DataColumn("Datum", typeof(DateTime));
            DataColumn danUNedelji = new DataColumn("Dan u nedelji", typeof(string));
            dt.Columns.Add(datum);
            dt.Columns.Add(danUNedelji);
            datum.SetOrdinal(0);
            danUNedelji.SetOrdinal(1);
            foreach (DataRow red in dt.Rows)
            {
                DateTime d = DateTime.ParseExact(Convert.ToString(red["Dan"]), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                red[datum] = d;
                red[danUNedelji] = NaziviDana[(int)d.DayOfWeek];
            }
            if (dt.Columns.Contains("Dan")) dt.Columns.Remove("Dan");
            dt.AcceptChanges();
            return dt;
        }

        /// <summary>
        /// Prodaja po artiklima za jedan dan (detalji izveštaja Promet po danima).
        /// Artikal prodat po različitim cenama prikazuje se u posebnim redovima.
        /// Popust = iznos x procenat popusta sa računa, Neto = Iznos - Popust.
        /// </summary>
        private static DataTable ProdajaZaDan(DateTime dan)
        {
            string sql =
                "SELECT s.IdArtikal AS \"Šifra\", IFNULL(a.Naziv, '') AS \"Naziv artikla\", " +
                "IFNULL(a.ProdajnaJedMere, '') AS \"JM\", CAST(s.Cena AS REAL) AS \"Cena\", " +
                "CAST(SUM(s.Komada) AS REAL) AS \"Komada\", " +
                "CAST(SUM(s.Cena * s.Komada) AS REAL) AS \"Iznos\", " +
                "CAST(SUM(s.Cena * s.Komada * IFNULL(z.Popust, 0.0) / 100.0) AS REAL) AS \"Popust\", " +
                "CAST(SUM(s.Cena * s.Komada * (1 - IFNULL(z.Popust, 0.0) / 100.0)) AS REAL) AS \"Neto\" " +
                "FROM NarucenoStavke s " +
                "JOIN NarucenoZaglavlje z ON z.IdZaglavlje = s.IdZaglavlje " +
                "LEFT JOIN Artikli a ON a.IdArtikal = s.IdArtikal " +
                "WHERE date(z.vremePlacanja) = '" + dan.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "' " +
                "GROUP BY s.IdArtikal, s.Cena ORDER BY \"Iznos\" DESC, \"Naziv artikla\"";

            return Citaj(sql);
        }

        /// <summary>
        /// Trenutno stanje aktivnih artikala bez normativa (obračun u StanjeArtikala): poslednji popis,
        /// nabavljeno, prodato i poručeno na otvorenim stolovima i trenutno stanje u prodajnoj jedinici mere.
        /// </summary>
        private static DataTable StanjeSvihArtikala()
        {
            // Samo artikli bez normativa (artikli sa normativom nemaju stanje - troše sastojke)
            DataTable dt = StanjeArtikala.Citaj(
                "SELECT a.IdArtikal AS \"Šifra\", a.Naziv AS \"Naziv artikla\", IFNULL(a.ProdajnaJedMere, '') AS \"JM\", " +
                "IFNULL(s.Od, '') AS Dan, s.Pocetno AS \"Popis\", s.Nabavljeno AS \"Nabavljeno\", " +
                "s.Prodato AS \"Prodato\", s.NaStolovima AS \"Na stolovima\", s.Stanje AS \"Stanje\" " +
                "FROM Artikli a JOIN s ON s.IdArtikal = a.IdArtikal WHERE a.aktivan = 1 ORDER BY a.Naziv",
                DateTime.Today, true);

            // Datum popisa kao DateTime posle JM (artikal bez popisa nema datum)
            DataColumn datum = new DataColumn("Datum popisa", typeof(DateTime));
            dt.Columns.Add(datum);
            datum.SetOrdinal(3);
            foreach (DataRow red in dt.Rows)
                if (DateTime.TryParseExact(Convert.ToString(red["Dan"]), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime d))
                    red[datum] = d;
            if (dt.Columns.Contains("Dan")) dt.Columns.Remove("Dan");
            dt.AcceptChanges();
            return dt;
        }

        // Period poslednjeg učitanog izveštaja po konobarima (za detalje i opis u PDF izveštaju)
        private static DateTime periodOd, periodDo;

        // Konobar koji nije upisan na računu prikazuje se pod ovim nazivom
        private const string BezKonobara = "(bez konobara)";
        private const string KonobarIzraz = "IFNULL(NULLIF(TRIM(z.Konobar), ''), '" + BezKonobara + "')";

        private static string OpisPerioda()
        {
            return periodOd == periodDo
                ? periodOd.ToString("dd.MM.yyyy.")
                : periodOd.ToString("dd.MM.yyyy.") + " – " + periodDo.ToString("dd.MM.yyyy.");
        }

        private static string UslovPerioda()
        {
            return "date(z.vremePlacanja) BETWEEN '" + periodOd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) +
                "' AND '" + periodDo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "'";
        }

        /// <summary>
        /// Promet po konobarima za period (oba dana uključena). Isti obračun kao Promet po danima:
        /// Promet = zbir stavki, Popust = promet x procenat popusta, Naplaćeno i podela iz NarucenoZNacin.
        /// </summary>
        private static DataTable PrometPoKonobarima(DateTime od, DateTime @do)
        {
            periodOd = od.Date;
            periodDo = @do.Date;
            string sql =
                "WITH r AS (" +
                "  SELECT " + KonobarIzraz + " AS Konobar, IFNULL(z.Popust, 0.0) AS Popust, IFNULL(z.IsRefunded, 0) AS Refundiran," +
                "    IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS Promet," +
                "    IFNULL((SELECT SUM(s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS Komada," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), 0.0) AS Naplaceno," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Pazar'), 0.0) AS Pazar," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Kartica'), 0.0) AS Kartica," +
                "    IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje AND n.NacinPlacanja = 'Račun'), 0.0) AS Racun" +
                "  FROM NarucenoZaglavlje z WHERE " + UslovPerioda() +
                ") " +
                "SELECT Konobar AS \"Konobar\", COUNT(*) AS \"Br. računa\", CAST(SUM(Komada) AS REAL) AS \"Komada\", " +
                "CAST(SUM(Promet) AS REAL) AS \"Promet\", CAST(SUM(Promet * Popust / 100.0) AS REAL) AS \"Popust\", " +
                "CAST(SUM(Naplaceno) AS REAL) AS \"Naplaćeno\", CAST(SUM(Naplaceno) / COUNT(*) AS REAL) AS \"Prosečan račun\", " +
                "CAST(SUM(Pazar) AS REAL) AS \"Pazar\", CAST(SUM(Kartica) AS REAL) AS \"Kartica\", " +
                "CAST(SUM(Racun) AS REAL) AS \"Račun\", " +
                "CAST(SUM(CASE WHEN Refundiran = 1 THEN Naplaceno ELSE 0.0 END) AS REAL) AS \"Refundirano\" " +
                "FROM r GROUP BY Konobar ORDER BY \"Naplaćeno\" DESC, Konobar";

            return Citaj(sql);
        }

        /// <summary>
        /// Računi jednog konobara u periodu poslednjeg učitanog izveštaja po konobarima
        /// </summary>
        private static DataTable RacuniKonobara(string konobar)
        {
            string sql =
                "SELECT date(z.vremePlacanja) AS Dan, IFNULL(strftime('%H:%M:%S', z.vremePlacanja), '') AS \"Vreme\", " +
                "z.IdZaglavlje AS \"Br. računa\", IFNULL(z.Sto, '') AS \"Sto\", " +
                "CAST(IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS REAL) AS \"Iznos\", " +
                "CAST(IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) " +
                "  * IFNULL(z.Popust, 0.0) / 100.0 AS REAL) AS \"Popust\", " +
                "CAST(IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), 0.0) AS REAL) AS \"Naplaćeno\", " +
                "IFNULL((SELECT group_concat(n.NacinPlacanja, ', ') FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), '') AS \"Način plaćanja\", " +
                "IFNULL(z.invoiceNumber, '') AS \"Fiskalni broj\", " +
                "CASE WHEN z.IsRefunded = 1 THEN 'Da' ELSE '' END AS \"Refundiran\" " +
                "FROM NarucenoZaglavlje z " +
                "WHERE " + UslovPerioda() + " AND " + KonobarIzraz + " = '" + konobar.Replace("'", "''") + "' " +
                "ORDER BY z.vremePlacanja, z.IdZaglavlje";

            DataTable dt = Citaj(sql);

            // Datum kao DateTime (ispravno sortiranje i prikaz dd.MM.yyyy.) na prvom mestu
            DataColumn datum = new DataColumn("Datum", typeof(DateTime));
            dt.Columns.Add(datum);
            datum.SetOrdinal(0);
            foreach (DataRow red in dt.Rows)
                if (DateTime.TryParseExact(Convert.ToString(red["Dan"]), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out DateTime d))
                    red[datum] = d;
            if (dt.Columns.Contains("Dan")) dt.Columns.Remove("Dan");
            dt.AcceptChanges();
            return dt;
        }

        // Dan poslednje učitane liste računa (za opis računa u PDF izveštaju)
        private static DateTime danRacuna;

        /// <summary>
        /// Spisak računa za jedan dan (izveštaj Promet).
        /// Iznos = zbir stavki, Popust = iznos x procenat popusta, Naplaćeno i način plaćanja iz NarucenoZNacin.
        /// </summary>
        private static DataTable RacuniZaDan(DateTime dan)
        {
            danRacuna = dan.Date;
            string sql =
                "SELECT z.IdZaglavlje AS \"Br. računa\", IFNULL(strftime('%H:%M:%S', z.vremePlacanja), '') AS \"Vreme\", " +
                "IFNULL(z.Sto, '') AS \"Sto\", IFNULL(z.Konobar, '') AS \"Konobar\", " +
                "CAST(IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) AS REAL) AS \"Iznos\", " +
                "CAST(IFNULL((SELECT SUM(s.Cena * s.Komada) FROM NarucenoStavke s WHERE s.IdZaglavlje = z.IdZaglavlje), 0.0) " +
                "  * IFNULL(z.Popust, 0.0) / 100.0 AS REAL) AS \"Popust\", " +
                "CAST(IFNULL((SELECT SUM(n.Iznos) FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), 0.0) AS REAL) AS \"Naplaćeno\", " +
                "IFNULL((SELECT group_concat(n.NacinPlacanja, ', ') FROM NarucenoZNacin n WHERE n.IDZaglavlje = z.IdZaglavlje), '') AS \"Način plaćanja\", " +
                "IFNULL(z.invoiceNumber, '') AS \"Fiskalni broj\", " +
                "CASE WHEN z.IsRefunded = 1 THEN 'Da' ELSE '' END AS \"Refundiran\" " +
                "FROM NarucenoZaglavlje z " +
                "WHERE date(z.vremePlacanja) = '" + dan.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "' " +
                "ORDER BY z.vremePlacanja, z.IdZaglavlje";

            return Citaj(sql);
        }

        /// <summary>
        /// Stavke jednog računa (detalji izveštaja Promet). Rb. je Id stavke u računu.
        /// </summary>
        private static DataTable StavkeRacuna(long idZaglavlje)
        {
            string sql =
                "SELECT s.Id AS \"Rb.\", s.IdArtikal AS \"Šifra\", IFNULL(a.Naziv, '') AS \"Naziv artikla\", " +
                "IFNULL(a.ProdajnaJedMere, '') AS \"JM\", CAST(s.Cena AS REAL) AS \"Cena\", " +
                "CAST(s.Komada AS REAL) AS \"Komada\", CAST(s.Cena * s.Komada AS REAL) AS \"Iznos\", " +
                "IFNULL(s.Komentar, '') AS \"Komentar\" " +
                "FROM NarucenoStavke s LEFT JOIN Artikli a ON a.IdArtikal = s.IdArtikal " +
                "WHERE s.IdZaglavlje = " + idZaglavlje + " ORDER BY s.Id";

            return Citaj(sql);
        }

        /// <summary>
        /// Upisuje izmenjene komentare stavki računa. Pre upisa se u bazi ponovo proverava
        /// da račun nije fiskalizovan; ako jeste, ništa se ne upisuje.
        /// </summary>
        private static void SnimiKomentareStavki(long idZaglavlje, DataTable dt)
        {
            using (SqliteConnection con = new SqliteConnection(Window2.konekcija))
            {
                con.Open();
                using (SqliteTransaction txn = con.BeginTransaction())
                {
                    using (SqliteCommand provera = new SqliteCommand(
                        "SELECT IFNULL(invoiceNumber, '') FROM NarucenoZaglavlje WHERE IdZaglavlje = @z", con, txn))
                    {
                        provera.Parameters.AddWithValue("@z", idZaglavlje);
                        if (Convert.ToString(provera.ExecuteScalar()) != "")
                            throw new InvalidOperationException("Račun br. " + idZaglavlje +
                                " je fiskalizovan i njegove stavke se ne mogu menjati.");
                    }

                    using (SqliteCommand cmd = new SqliteCommand(
                        "UPDATE NarucenoStavke SET Komentar = @k WHERE IdZaglavlje = @z AND Id = @id", con, txn))
                    {
                        cmd.Parameters.AddWithValue("@k", "");
                        cmd.Parameters.AddWithValue("@z", idZaglavlje);
                        cmd.Parameters.AddWithValue("@id", 0L);
                        foreach (DataRow r in dt.Rows)
                        {
                            if (r.RowState != DataRowState.Modified) continue;
                            cmd.Parameters["@k"].Value = Convert.ToString(r["Komentar"]).Trim();
                            cmd.Parameters["@id"].Value = Convert.ToInt64(r["Rb."]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    txn.Commit();
                }
            }
        }
    }
}
