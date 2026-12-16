using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ClosedXML.Excel;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    /// <summary>
    /// Podešavanja Excel uvoza/izvoza za jednu stranicu šifarnika
    /// </summary>
    public class ExcelPodesavanja
    {
        /// <summary>Kolona po kojoj se proverava da li zapis već postoji (npr. naziv)</summary>
        public string KljucNaziva { get; set; }

        /// <summary>Vrednosti za ogledni red kad je tabela prazna (kolona -> vrednost)</summary>
        public Dictionary<string, object> Primer { get; set; } = new Dictionary<string, object>();

        /// <summary>Kolone koje primaju samo 1 (da) ili 0 (ne); kolona aktivnosti se podrazumeva</summary>
        public List<string> DaNeKolone { get; set; } = new List<string>();

        /// <summary>
        /// Tekstualne kolone koje pri uvozu primaju samo vrednosti sa spiska
        /// (bez razlike velika/mala slova; upisuje se oblik sa spiska)
        /// </summary>
        public Dictionary<string, string[]> DozvoljeneVrednosti { get; set; } = new Dictionary<string, string[]>();
    }

    /// <summary>
    /// Excel izvoz i uvoz za tabelu šifarnika.
    /// Šifra (PK) se ne izvozi i ne uvozi. Povezane kolone (FK) se u Excelu vode po nazivu.
    /// Uvoz: prvo se proverava ceo fajl; ako postoji i jedna greška ništa se ne upisuje.
    /// </summary>
    public class ExcelUvozIzvoz
    {
        private const int RedOpis = 5;
        private const int RedPrimer = 6;
        private const int RedZaglavlje = 7;

        private static readonly XLColor BojaZaglavlje = XLColor.FromHtml("#DFE6E9");
        private static readonly XLColor BojaObavezno = XLColor.FromHtml("#FDCB6E");
        private static readonly XLColor BojaSiva = XLColor.FromHtml("#8C979D");

        private readonly string konekcija;
        private readonly string naslov;
        private readonly string tableName;
        private readonly string selectQuery;
        private readonly string activeColumn;
        private readonly ExcelPodesavanja podesavanja;
        private readonly Dictionary<string, FilterLookup> lookups;
        private readonly List<Kolona> kolone = new List<Kolona>();

        private class Kolona
        {
            public string Ime;
            public string Zaglavlje;
            public Type Tip;
            public bool Obavezna;
            public string Podrazumevano;
            public FilterLookup Lookup;
        }

        public ExcelUvozIzvoz(string konekcija, string naslov, string tableName, string selectQuery,
            string[] columns, string pkColumn, string activeColumn, DataTable tipovi,
            Dictionary<string, FilterLookup> lookups, ExcelPodesavanja podesavanja)
        {
            this.konekcija = konekcija;
            this.naslov = naslov;
            this.tableName = tableName;
            this.selectQuery = selectQuery;
            this.activeColumn = activeColumn;
            this.lookups = lookups ?? new Dictionary<string, FilterLookup>();
            this.podesavanja = podesavanja;

            // Obavezne kolone: NOT NULL bez podrazumevane vrednosti
            var obavezne = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var podrazumevano = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // PRAGMA se čita direktno - DataTable.Load pogrešno tipizira kolonu dflt_value
            using (var con = new SqliteConnection(konekcija))
            {
                con.Open();
                using (var cmd = new SqliteCommand("PRAGMA table_info(" + tableName + ")", con))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string ime = rdr.GetString(rdr.GetOrdinal("name"));
                        bool notNull = rdr.GetInt64(rdr.GetOrdinal("notnull")) == 1;
                        int iDef = rdr.GetOrdinal("dflt_value");
                        bool imaDefault = !rdr.IsDBNull(iDef);
                        if (notNull && !imaDefault) obavezne.Add(ime);
                        if (imaDefault) podrazumevano[ime] = Convert.ToString(rdr.GetValue(iDef)).Trim('\'');
                    }
                }
            }

            foreach (string col in columns)
            {
                if (col == pkColumn) continue;
                this.lookups.TryGetValue(col, out FilterLookup lk);
                kolone.Add(new Kolona
                {
                    Ime = col,
                    Zaglavlje = lk != null ? lk.DisplayMember : col,
                    Tip = lk != null ? typeof(string) : (tipovi.Columns.Contains(col) ? tipovi.Columns[col].DataType : typeof(string)),
                    Obavezna = obavezne.Contains(col),
                    Podrazumevano = podrazumevano.TryGetValue(col, out string d) ? d : null,
                    Lookup = lk
                });
            }
        }

        // ---------------------------------------------------------------- IZVOZ

        /// <summary>
        /// Izvozi sve zapise iz baze. Ako je tabela prazna, pravi šablon sa oglednim redom.
        /// </summary>
        public int Izvezi(string putanja)
        {
            DataTable podaci = DatabaseHelper.ReaderTabela(konekcija, selectQuery);
            bool sablon = podaci.Rows.Count == 0;

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(SkratiIme(naslov));
                int n = kolone.Count;
                int sirinaNapomene = Math.Max(n, 6);

                ws.Cell(1, 1).Value = naslov;
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 16;

                ws.Cell(2, 1).Value = (sablon ? "Šablon za uvoz" : "Izvoz podataka") +
                                      " — " + DateTime.Now.ToString("dd.MM.yyyy. HH:mm");
                ws.Cell(2, 1).Style.Font.FontColor = BojaSiva;

                string napomena =
                    "Napomena: kolone označene zvezdicom (*) su obavezne, ostale mogu ostati prazne. " +
                    "Šifre se ne unose — dodeljuje ih sistem. Tekst unositi kao tekst, brojeve kao brojeve. " +
                    "Za povezane podatke upisati tačan naziv kako postoji u aplikaciji. " +
                    "Uvoz dodaje samo nove zapise — naziv koji već postoji u bazi je greška. " +
                    "Podatke unositi od prvog reda ispod naslova kolona; redovi iznad naslova se ne uvoze.";
                if (sablon)
                    napomena += " Sivi red iznad naslova kolona je samo primer popunjavanja.";
                var rngNap = ws.Range(3, 1, 3, sirinaNapomene);
                rngNap.Merge();
                ws.Cell(3, 1).Value = napomena;
                rngNap.Style.Alignment.WrapText = true;
                rngNap.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
                rngNap.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF8E1");
                ws.Row(3).Height = 64;

                for (int c = 0; c < n; c++)
                {
                    Kolona k = kolone[c];
                    int kol = c + 1;

                    // Opis kolone
                    var opis = ws.Cell(RedOpis, kol);
                    opis.Value = OpisKolone(k);
                    opis.Style.Font.Italic = true;
                    opis.Style.Font.FontColor = BojaSiva;
                    opis.Style.Alignment.WrapText = true;
                    opis.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;

                    // Ogledni red (samo kod šablona)
                    if (sablon)
                    {
                        var pr = ws.Cell(RedPrimer, kol);
                        UpisiVrednost(pr, k, PrimerVrednost(k));
                        pr.Style.Font.Italic = true;
                        pr.Style.Font.FontColor = BojaSiva;
                    }

                    // Zaglavlje
                    var zag = ws.Cell(RedZaglavlje, kol);
                    zag.Value = k.Zaglavlje + (k.Obavezna ? " *" : "");
                    zag.Style.Font.Bold = true;
                    zag.Style.Fill.BackgroundColor = k.Obavezna ? BojaObavezno : BojaZaglavlje;
                    zag.Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    // Format kolone za unos
                    var opseg = ws.Range(RedZaglavlje + 1, kol, RedZaglavlje + 1 + Math.Max(podaci.Rows.Count, 500), kol);
                    if (k.Tip == typeof(string)) opseg.Style.NumberFormat.Format = "@";
                    else if (JeDecimalni(k.Tip)) opseg.Style.NumberFormat.Format = "0.00";
                    else opseg.Style.NumberFormat.Format = "0";

                    // Padajući izbor za kolone sa spiskom dozvoljenih vrednosti
                    string[] dozvoljene = Dozvoljene(k);
                    if (dozvoljene != null)
                    {
                        var dv = opseg.CreateDataValidation();
                        dv.List("\"" + string.Join(",", dozvoljene) + "\"", true);
                        dv.IgnoreBlanks = true;
                        dv.ErrorStyle = XLErrorStyle.Stop;
                        dv.ErrorTitle = k.Zaglavlje;
                        dv.ErrorMessage = "Dozvoljene vrednosti: " + string.Join(", ", dozvoljene);
                    }
                }
                ws.Row(RedOpis).Height = 30;

                // Podaci
                int red = RedZaglavlje + 1;
                foreach (DataRow r in podaci.Rows)
                {
                    for (int c = 0; c < n; c++)
                    {
                        Kolona k = kolone[c];
                        object v = r.Table.Columns.Contains(k.Ime) ? r[k.Ime] : DBNull.Value;
                        if (k.Lookup != null) v = NazivIzLookup(k.Lookup, v);
                        UpisiVrednost(ws.Cell(red, c + 1), k, v);
                    }
                    red++;
                }

                for (int c = 1; c <= n; c++)
                {
                    ws.Column(c).AdjustToContents(RedZaglavlje, Math.Max(red - 1, RedZaglavlje));
                    if (ws.Column(c).Width < 18) ws.Column(c).Width = 18;
                    if (ws.Column(c).Width > 60) ws.Column(c).Width = 60;
                }
                ws.SheetView.FreezeRows(RedZaglavlje);

                wb.SaveAs(putanja);
            }
            return podaci.Rows.Count;
        }

        private string OpisKolone(Kolona k)
        {
            string tip;
            if (k.Lookup != null) tip = "Tekst — tačan naziv iz: " + k.Lookup.DisplayMember;
            else if (k.Ime == activeColumn) tip = "Ceo broj: 1 = aktivno, 0 = neaktivno";
            else if (JeDaNe(k)) tip = "Ceo broj: 1 = da, 0 = ne";
            else if (Dozvoljene(k) != null) tip = "Jedna od: " + string.Join(", ", Dozvoljene(k));
            else if (k.Tip == typeof(string)) tip = "Tekst";
            else if (JeDecimalni(k.Tip)) tip = "Decimalni broj";
            else tip = "Ceo broj";

            if (k.Obavezna) return tip + "; obavezno";
            return tip + "; nije obavezno" + (k.Podrazumevano != null && k.Podrazumevano != ""
                ? " (prazno = " + k.Podrazumevano + ")" : "");
        }

        private object PrimerVrednost(Kolona k)
        {
            if (podesavanja?.Primer != null && podesavanja.Primer.TryGetValue(k.Ime, out object v)) return v;
            if (k.Lookup != null)
                return k.Lookup.Tabela.Rows.Count > 0
                    ? Convert.ToString(k.Lookup.Tabela.Rows[0][k.Lookup.DisplayMember]).Trim() : "Naziv";
            if (k.Ime == activeColumn) return 1;
            if (k.Tip == typeof(string)) return "Tekst";
            return 0;
        }

        private static void UpisiVrednost(IXLCell cell, Kolona k, object v)
        {
            if (v == null || v == DBNull.Value) return;
            if (k.Tip == typeof(string) || k.Lookup != null)
                cell.Value = Convert.ToString(v, CultureInfo.CurrentCulture);
            else
                cell.Value = Convert.ToDouble(v, CultureInfo.InvariantCulture);
        }

        private static string NazivIzLookup(FilterLookup lk, object id)
        {
            if (id == null || id == DBNull.Value) return null;
            string kljuc = Convert.ToString(id, CultureInfo.InvariantCulture);
            foreach (DataRow r in lk.Tabela.Rows)
                if (Convert.ToString(r[lk.ValueMember], CultureInfo.InvariantCulture) == kljuc)
                    return Convert.ToString(r[lk.DisplayMember]);
            return null;
        }

        private static string SkratiIme(string s)
        {
            // Excel: ime lista najviše 31 znak, bez : \ / ? * [ ]
            foreach (char c in new[] { ':', '\\', '/', '?', '*', '[', ']' }) s = s.Replace(c, ' ');
            return s.Length > 31 ? s.Substring(0, 31) : s;
        }

        // ---------------------------------------------------------------- UVOZ

        public class RezultatProvere
        {
            public List<string> Greske = new List<string>();
            public List<Dictionary<string, object>> Redovi = new List<Dictionary<string, object>>();
        }

        /// <summary>
        /// Čita i proverava ceo fajl. Ne upisuje ništa u bazu.
        /// </summary>
        public RezultatProvere Proveri(string putanja, bool proveriBazu = true)
        {
            var rez = new RezultatProvere();

            using (var wb = new XLWorkbook(putanja))
            {
                var ws = wb.Worksheet(1);
                int poslednjiRed = ws.LastRowUsed()?.RowNumber() ?? 0;
                int poslednjaKol = ws.LastColumnUsed()?.ColumnNumber() ?? 0;

                // Pronađi red sa naslovima kolona
                int redZag = 0;
                Dictionary<string, int> pozicije = null;
                for (int r = 1; r <= Math.Min(poslednjiRed, 30) && redZag == 0; r++)
                {
                    var naslovi = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int c = 1; c <= poslednjaKol; c++)
                    {
                        string t = OcistiZaglavlje(ws.Cell(r, c).GetString());
                        if (t.Length > 0 && !naslovi.ContainsKey(t)) naslovi[t] = c;
                    }
                    if (kolone.Any(k => naslovi.ContainsKey(k.Zaglavlje)) &&
                        naslovi.ContainsKey(kolone[0].Zaglavlje))
                    {
                        redZag = r;
                        pozicije = naslovi;
                    }
                }

                const string SavetSablon = " Koristite fajl dobijen tasterom \"Export to Excel\" na ovoj stranici i ne menjajte naslove kolona.";
                if (redZag == 0)
                {
                    rez.Greske.Add("Nije pronađen red sa naslovima kolona. Očekuju se kolone: " +
                                   string.Join(", ", kolone.Select(k => k.Zaglavlje)) + ". " +
                                   "Moguće je da je izabran pogrešan fajl ili da su naslovi izmenjeni." + SavetSablon);
                    return rez;
                }

                foreach (Kolona k in kolone)
                    if (!pozicije.ContainsKey(k.Zaglavlje))
                        rez.Greske.Add("Red " + redZag + ": nedostaje kolona \"" + k.Zaglavlje + "\"." + SavetSablon);
                foreach (var kv in pozicije)
                    if (!kolone.Any(k => string.Equals(k.Zaglavlje, kv.Key, StringComparison.OrdinalIgnoreCase)))
                        rez.Greske.Add("Red " + redZag + ": nepoznata kolona \"" + kv.Key + "\" - sistem ne zna gde da je upiše. " +
                                       "Obrišite tu kolonu ili ispravite njen naslov." + SavetSablon);
                if (rez.Greske.Count > 0) return rez;

                // Postojeći nazivi u bazi (uključujući neaktivne) - ne proverava se kod zamene celog šifarnika
                var postojeci = new HashSet<string>();
                string kljuc = podesavanja?.KljucNaziva;
                if (kljuc != null && proveriBazu)
                {
                    DataTable dt = DatabaseHelper.ReaderTabela(konekcija, "SELECT " + kljuc + " FROM " + tableName);
                    foreach (DataRow r in dt.Rows) postojeci.Add(KljucPoredjenja(r[0]));
                }
                var uFajlu = new Dictionary<string, int>();

                for (int r = redZag + 1; r <= poslednjiRed; r++)
                {
                    if (kolone.All(k => ws.Cell(r, pozicije[k.Zaglavlje]).IsEmpty())) continue;

                    var vrednosti = new Dictionary<string, object>();
                    foreach (Kolona k in kolone)
                    {
                        var cell = ws.Cell(r, pozicije[k.Zaglavlje]);
                        string mesto = "Red " + r + ", kolona \"" + k.Zaglavlje + "\": ";
                        object v = ProcitajVrednost(cell, k, out string greska);

                        if (greska != null) { rez.Greske.Add(mesto + greska); continue; }
                        if (v == null)
                        {
                            if (k.Obavezna) rez.Greske.Add(mesto + "obavezno polje je prazno. " +
                                "Upišite vrednost ili obrišite ceo red ako ne treba da se uveze.");
                            continue;
                        }
                        vrednosti[k.Ime] = v;
                    }

                    if (kljuc != null && vrednosti.TryGetValue(kljuc, out object naziv))
                    {
                        string kp = KljucPoredjenja(naziv);
                        string zag = kolone.First(k => k.Ime == kljuc).Zaglavlje;
                        if (postojeci.Contains(kp))
                            rez.Greske.Add("Red " + r + ", kolona \"" + zag + "\": \"" + naziv + "\" već postoji u bazi. " +
                                           "Uvoz dodaje samo nove zapise - obrišite taj red ili promenite naziv.");
                        else if (uFajlu.TryGetValue(kp, out int prvi))
                            rez.Greske.Add("Red " + r + ", kolona \"" + zag + "\": \"" + naziv +
                                           "\" se ponavlja (već naveden u redu " + prvi + "). " +
                                           "Svaki naziv sme da se pojavi samo jednom - obrišite ili preimenujte jedan od ta dva reda.");
                        else
                            uFajlu[kp] = r;
                    }

                    rez.Redovi.Add(vrednosti);
                }

                if (rez.Redovi.Count == 0 && rez.Greske.Count == 0)
                    rez.Greske.Add("Fajl ne sadrži nijedan red sa podacima ispod naslova kolona (red " + redZag + "). " +
                                   "Upišite podatke počevši od prvog reda ispod naslova; sivi ogledni red iznad naslova se ne uvozi.");
            }
            return rez;
        }

        /// <summary>
        /// Vraća null za praznu ćeliju; greska != null ako vrednost nije ispravnog tipa
        /// </summary>
        private object ProcitajVrednost(IXLCell cell, Kolona k, out string greska)
        {
            greska = null;
            if (cell.IsEmpty()) return null;
            XLCellValue val = cell.Value;
            string tekst = val.IsNumber
                ? val.GetNumber().ToString(CultureInfo.InvariantCulture)
                : cell.GetString().Trim();
            if (tekst.Length == 0) return null;

            if (k.Lookup != null)
            {
                string trazeno = KljucPoredjenja(tekst);
                foreach (DataRow r in k.Lookup.Tabela.Rows)
                    if (KljucPoredjenja(r[k.Lookup.DisplayMember]) == trazeno)
                        return Convert.ToInt64(r[k.Lookup.ValueMember]);
                string izvor = IzvorPovezanih ?? "među postojećim nazivima (" + k.Lookup.DisplayMember + ")";
                greska = "\"" + tekst + "\" ne postoji " + izvor + ". " +
                         "Proverite da li je naziv napisan potpuno isto (slova, razmaci, tačke) ili ga prvo dodajte " +
                         (IzvorPovezanih != null ? "u taj fajl." : "u aplikaciji.");
                return null;
            }

            string[] dozvoljene = Dozvoljene(k);
            if (dozvoljene != null)
            {
                string pogodak = dozvoljene.FirstOrDefault(d => KljucPoredjenja(d) == KljucPoredjenja(tekst));
                if (pogodak == null)
                    greska = "\"" + tekst + "\" nije dozvoljena vrednost. Izaberite jednu iz padajućeg spiska u ćeliji: " +
                             string.Join(", ", dozvoljene) + ".";
                return pogodak;
            }

            if (k.Tip == typeof(string)) return tekst;

            double broj;
            if (val.IsNumber) broj = val.GetNumber();
            else if (!double.TryParse(tekst.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out broj))
            {
                greska = "\"" + tekst + "\" nije broj, a kolona očekuje " +
                         (JeDecimalni(k.Tip) ? "broj (npr. 250 ili 199,50)." : "ceo broj (npr. 12).") +
                         " Upišite samo cifre, bez slova i oznaka valute.";
                return null;
            }

            if (JeDecimalni(k.Tip)) return broj;

            if (broj != Math.Floor(broj))
            {
                greska = "\"" + tekst + "\" nije ceo broj. Upišite broj bez decimala.";
                return null;
            }
            long ceo = (long)broj;
            if (k.Ime == activeColumn && ceo != 0 && ceo != 1)
            {
                greska = "upisano je " + ceo + ", a dozvoljeno je samo 1 (aktivno) ili 0 (neaktivno). " +
                         "Upišite 1 ili 0, ili ostavite prazno (tada se upisuje 1).";
                return null;
            }
            if (JeDaNe(k) && ceo != 0 && ceo != 1)
            {
                greska = "upisano je " + ceo + ", a dozvoljeno je samo 1 (da) ili 0 (ne). Upišite 1 ili 0.";
                return null;
            }
            return ceo;
        }

        /// <summary>
        /// Opis izvora povezanih naziva u porukama o grešci (npr. "u fajlu Kategorije");
        /// null = povezani nazivi dolaze iz baze
        /// </summary>
        public string IzvorPovezanih { get; set; }

        /// <summary>
        /// Upisuje proverene redove u jednoj transakciji (svi ili nijedan)
        /// </summary>
        public int Upisi(List<Dictionary<string, object>> redovi)
        {
            using (var con = new SqliteConnection(konekcija))
            {
                con.Open();
                using (var txn = con.BeginTransaction())
                {
                    Upisi(redovi, con, txn);
                    txn.Commit();
                }
            }
            return redovi.Count;
        }

        /// <summary>
        /// Upisuje redove u okviru postojeće transakcije
        /// </summary>
        public void Upisi(List<Dictionary<string, object>> redovi, SqliteConnection con, SqliteTransaction txn)
        {
            foreach (var red in redovi)
            {
                // Prazne neobavezne kolone se izostavljaju - baza upisuje podrazumevanu vrednost
                var cols = red.Keys.ToList();
                string sql = "INSERT INTO " + tableName + " (" + string.Join(", ", cols) + ") VALUES (" +
                             string.Join(", ", cols.Select((c, i) => "@p" + i)) + ")";
                using (var cmd = new SqliteCommand(sql, con, txn))
                {
                    for (int i = 0; i < cols.Count; i++)
                        cmd.Parameters.AddWithValue("@p" + i, red[cols[i]]);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private string[] Dozvoljene(Kolona k)
        {
            if (podesavanja?.DozvoljeneVrednosti == null) return null;
            return podesavanja.DozvoljeneVrednosti.TryGetValue(k.Ime, out string[] d) ? d : null;
        }

        private bool JeDaNe(Kolona k)
        {
            return podesavanja?.DaNeKolone != null && podesavanja.DaNeKolone.Contains(k.Ime);
        }

        private static string OcistiZaglavlje(string s)
        {
            return (s ?? "").Trim().TrimEnd('*').Trim();
        }

        private static string KljucPoredjenja(object v)
        {
            return Convert.ToString(v, CultureInfo.InvariantCulture).Trim().ToLowerInvariant();
        }

        private static bool JeDecimalni(Type t)
        {
            return t == typeof(double) || t == typeof(decimal) || t == typeof(float);
        }
    }
}
