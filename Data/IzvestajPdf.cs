using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

namespace WpfAmsterdam
{
    /// <summary>
    /// PDF izveštaj za izabrani red gornje tabele: zbirni podaci tog reda i donja tabela (detalji).
    /// PDF se snima u privremeni folder i otvara u podrazumevanom PDF pregledaču,
    /// odakle se po potrebi štampa.
    /// </summary>
    public static class IzvestajPdf
    {
        private static readonly CultureInfo Kultura = CultureInfo.GetCultureInfo("sr-Latn-RS");
        private static readonly Color Tamna = Color.FromRgb(0x2C, 0x2B, 0x4A);
        private static readonly Color Siva = Color.FromRgb(0x63, 0x6E, 0x72);
        private static readonly Color Okvir = Color.FromRgb(0xD5, 0xDA, 0xE1);
        private static readonly Color Zaglavlje = Color.FromRgb(0xF0, 0xF2, 0xF5);
        private static readonly Color Naizmenicno = Color.FromRgb(0xFA, 0xFB, 0xFC);

        /// <summary>
        /// Pravi PDF i otvara ga. Vraća putanju snimljenog fajla.
        /// </summary>
        public static string NapraviIPrikazi(string naslov, string podnaslov, DataRowView zbir,
                                             string naslovDetalja, DataTable detalji, string imeFajla)
        {
            Document dok = Napravi(naslov, podnaslov, zbir, naslovDetalja, detalji);

            PdfDocumentRenderer renderer = new PdfDocumentRenderer { Document = dok };
            renderer.RenderDocument();

            string folder = Path.Combine(Path.GetTempPath(), "WpfAmsterdam", "Izvestaji");
            Directory.CreateDirectory(folder);
            string putanja = Path.Combine(folder, imeFajla + "_" + DateTime.Now.ToString("HHmmss") + ".pdf");
            renderer.PdfDocument.Save(putanja);

            Process.Start(new ProcessStartInfo(putanja) { UseShellExecute = true });
            return putanja;
        }

        private static Document Napravi(string naslov, string podnaslov, DataRowView zbir,
                                        string naslovDetalja, DataTable detalji)
        {
            Document dok = new Document();
            dok.Info.Title = naslov + " - " + podnaslov;

            Style normal = dok.Styles[StyleNames.Normal];
            normal.Font.Name = "Arial";
            normal.Font.Size = 9;

            Section sekcija = dok.AddSection();
            sekcija.PageSetup = dok.DefaultPageSetup.Clone();
            sekcija.PageSetup.PageFormat = PageFormat.A4;
            sekcija.PageSetup.PageWidth = Unit.FromCentimeter(21);
            sekcija.PageSetup.PageHeight = Unit.FromCentimeter(29.7);
            sekcija.PageSetup.TopMargin = Unit.FromCentimeter(1.8);
            sekcija.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);
            sekcija.PageSetup.LeftMargin = Unit.FromCentimeter(1.6);
            sekcija.PageSetup.RightMargin = Unit.FromCentimeter(1.6);

            // Podnožje: datum izrade levo, broj strane desno
            Paragraph podnozje = sekcija.Footers.Primary.AddParagraph();
            podnozje.Format.Font.Size = 8;
            podnozje.Format.Font.Color = Siva;
            podnozje.Format.AddTabStop(Sirina(sekcija), TabAlignment.Right);
            podnozje.AddText("Datum izrade: " + DateTime.Now.ToString("dd.MM.yyyy. HH:mm"));
            podnozje.AddTab();
            podnozje.AddText("Strana ");
            podnozje.AddPageField();
            podnozje.AddText(" od ");
            podnozje.AddNumPagesField();

            Paragraph p = sekcija.AddParagraph(naslov);
            p.Format.Font.Size = 18;
            p.Format.Font.Bold = true;
            p.Format.Font.Color = Tamna;

            p = sekcija.AddParagraph(podnaslov);
            p.Format.Font.Size = 12;
            p.Format.Font.Color = Siva;
            p.Format.SpaceAfter = Unit.FromPoint(14);

            DodajZbir(sekcija, zbir);

            p = sekcija.AddParagraph(naslovDetalja);
            p.Format.Font.Size = 12;
            p.Format.Font.Bold = true;
            p.Format.Font.Color = Tamna;
            p.Format.SpaceBefore = Unit.FromPoint(18);
            p.Format.SpaceAfter = Unit.FromPoint(6);

            DodajDetalje(sekcija, detalji);
            return dok;
        }

        /// <summary>
        /// Zbirni podaci izabranog reda kao tabela naziv/vrednost u dve kolone parova
        /// </summary>
        private static void DodajZbir(Section sekcija, DataRowView zbir)
        {
            List<DataColumn> kolone = Kolone(zbir.Row.Table);
            double sirina = Sirina(sekcija).Point;

            Table t = sekcija.AddTable();
            t.Borders.Color = Okvir;
            t.Borders.Width = 0.5;
            t.LeftPadding = Unit.FromPoint(6);
            t.RightPadding = Unit.FromPoint(6);
            t.TopPadding = Unit.FromPoint(3);
            t.BottomPadding = Unit.FromPoint(3);
            foreach (double udeo in new[] { 0.25, 0.25, 0.25, 0.25 })
                t.AddColumn(Unit.FromPoint(sirina * udeo));

            int polovina = (kolone.Count + 1) / 2;
            for (int i = 0; i < polovina; i++)
            {
                Row red = t.AddRow();
                PopuniPar(red, 0, zbir, i < kolone.Count ? kolone[i] : null);
                PopuniPar(red, 2, zbir, i + polovina < kolone.Count ? kolone[i + polovina] : null);
            }
        }

        private static void PopuniPar(Row red, int pocetak, DataRowView zbir, DataColumn kolona)
        {
            red.Cells[pocetak].Shading.Color = Zaglavlje;
            if (kolona == null) return;

            Paragraph naziv = red.Cells[pocetak].AddParagraph(kolona.ColumnName);
            naziv.Format.Font.Bold = true;

            Paragraph vrednost = red.Cells[pocetak + 1].AddParagraph(Tekst(zbir[kolona.ColumnName], kolona.DataType));
            vrednost.Format.Alignment = JeBroj(kolona.DataType) ? ParagraphAlignment.Right : ParagraphAlignment.Left;
        }

        /// <summary>
        /// Donja tabela sa zaglavljem koje se ponavlja na svakoj strani i redom Ukupno
        /// za decimalne kolone
        /// </summary>
        private static void DodajDetalje(Section sekcija, DataTable detalji)
        {
            List<DataColumn> kolone = Kolone(detalji);
            if (kolone.Count == 0 || detalji.Rows.Count == 0)
            {
                sekcija.AddParagraph("Nema podataka.");
                return;
            }

            // Brojčane kolone uske, prva tekstualna dobija ostatak širine
            double sirina = Sirina(sekcija).Point;
            double[] sirine = new double[kolone.Count];
            int tekstualna = -1;
            double zauzeto = 0;
            for (int i = 0; i < kolone.Count; i++)
            {
                Type tip = kolone[i].DataType;
                if (!JeBroj(tip) && tip != typeof(DateTime) && tekstualna < 0) { tekstualna = i; continue; }
                if (JeBroj(tip)) sirine[i] = JeCeoBroj(tip) ? 40 : 58;
                else if (tip == typeof(DateTime)) sirine[i] = 58;
                else
                {
                    // Ostale tekstualne kolone (JM, komentar...) prema najdužem sadržaju
                    int duzina = kolone[i].ColumnName.Length;
                    foreach (DataRow r in detalji.Rows)
                        duzina = Math.Max(duzina, Convert.ToString(r[kolone[i]]).Length);
                    sirine[i] = Math.Min(140, Math.Max(34, duzina * 5.2 + 10));
                }
                zauzeto += sirine[i];
            }
            if (tekstualna >= 0) sirine[tekstualna] = Math.Max(110, sirina - zauzeto);

            // Ako kolone ne staju u širinu strane, sve se srazmerno smanjuju
            double zbirSirina = 0;
            foreach (double s in sirine) zbirSirina += s;
            if (Math.Abs(zbirSirina - sirina) > 0.5)
                for (int i = 0; i < sirine.Length; i++) sirine[i] *= sirina / zbirSirina;

            Table t = sekcija.AddTable();
            t.Borders.Color = Okvir;
            t.Borders.Width = 0.5;
            t.LeftPadding = Unit.FromPoint(4);
            t.RightPadding = Unit.FromPoint(4);
            t.TopPadding = Unit.FromPoint(2.5);
            t.BottomPadding = Unit.FromPoint(2.5);
            for (int i = 0; i < kolone.Count; i++)
                t.AddColumn(Unit.FromPoint(sirine[i]));

            Row zag = t.AddRow();
            zag.HeadingFormat = true;
            zag.Shading.Color = Zaglavlje;
            zag.Format.Font.Bold = true;
            for (int i = 0; i < kolone.Count; i++)
            {
                Paragraph p = zag.Cells[i].AddParagraph(kolone[i].ColumnName);
                p.Format.Alignment = Poravnanje(kolone[i].DataType);
            }

            int broj = 0;
            foreach (DataRow r in detalji.Rows)
            {
                Row red = t.AddRow();
                if (broj++ % 2 == 1) red.Shading.Color = Naizmenicno;
                for (int i = 0; i < kolone.Count; i++)
                {
                    Paragraph p = red.Cells[i].AddParagraph(Tekst(r[kolone[i]], kolone[i].DataType));
                    p.Format.Alignment = Poravnanje(kolone[i].DataType);
                }
            }

            // Ukupno se sabira samo za decimalne kolone (iznosi, komadi); cena se ne sabira
            Row ukupno = t.AddRow();
            ukupno.Shading.Color = Zaglavlje;
            ukupno.Format.Font.Bold = true;
            ukupno.Cells[0].AddParagraph("Ukupno");
            for (int i = 0; i < kolone.Count; i++)
            {
                DataColumn k = kolone[i];
                if (!JeDecimalni(k.DataType) || k.ColumnName == "Cena") continue;
                double suma = 0;
                foreach (DataRow r in detalji.Rows)
                    if (r[k] != DBNull.Value) suma += Convert.ToDouble(r[k]);
                Paragraph p = ukupno.Cells[i].AddParagraph(suma.ToString("N2", Kultura));
                p.Format.Alignment = ParagraphAlignment.Right;
            }
        }

        private static List<DataColumn> Kolone(DataTable dt)
        {
            // Pomoćne kolone filtera (__f_) ne idu u izveštaj
            List<DataColumn> kolone = new List<DataColumn>();
            foreach (DataColumn c in dt.Columns)
                if (!c.ColumnName.StartsWith("__f_")) kolone.Add(c);
            return kolone;
        }

        private static string Tekst(object v, Type tip)
        {
            if (v == null || v == DBNull.Value) return "";
            if (v is DateTime d) return d.ToString("dd.MM.yyyy.");
            if (JeDecimalni(tip)) return Convert.ToDouble(v).ToString("N2", Kultura);
            return Convert.ToString(v, Kultura);
        }

        private static Unit Sirina(Section s)
        {
            return Unit.FromPoint(s.PageSetup.PageWidth.Point - s.PageSetup.LeftMargin.Point - s.PageSetup.RightMargin.Point);
        }

        private static ParagraphAlignment Poravnanje(Type tip)
        {
            return JeBroj(tip) ? ParagraphAlignment.Right : ParagraphAlignment.Left;
        }

        private static bool JeBroj(Type t) => JeCeoBroj(t) || JeDecimalni(t);
        private static bool JeCeoBroj(Type t) => t == typeof(long) || t == typeof(int) || t == typeof(short);
        private static bool JeDecimalni(Type t) => t == typeof(double) || t == typeof(decimal) || t == typeof(float);
    }
}
