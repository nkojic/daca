using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    /// <summary>
    /// Definicija jedne tabele šifarnika - koristi je stranica za uređivanje i Import podataka
    /// </summary>
    public class SifarnikTabela
    {
        public string Naslov;
        public string Tabela;
        public string Select;
        public string[] Kolone;
        public string Pk;
        public string Aktivna;
        public Dictionary<string, (string sql, string valueMember, string displayMember)> Lookups;
        public ExcelPodesavanja Excel;
        public Action<DataTable, SqliteConnection, SqliteTransaction> CustomSave;

        public UcCrudEditor NapraviEditor()
        {
            return new UcCrudEditor(Naslov, Tabela, Select, Kolone, Pk, Aktivna, CustomSave, Lookups, Excel);
        }

        /// <summary>
        /// Excel uvoz/izvoz sa zadatim povezanim tabelama (lookups); tipovi kolona se čitaju iz baze
        /// </summary>
        public ExcelUvozIzvoz NapraviExcel(Dictionary<string, FilterLookup> lookups)
        {
            DataTable tipovi = DatabaseHelper.ReaderTabela(Window2.konekcija, Select + " LIMIT 0");
            return new ExcelUvozIzvoz(Window2.konekcija, Naslov, Tabela, Select, Kolone, Pk, Aktivna,
                tipovi, lookups, Excel);
        }
    }

    public static class SifarnikTabele
    {
        public static readonly SifarnikTabela Kategorije = new SifarnikTabela
        {
            Naslov = "Kategorije",
            Tabela = "Kategorija",
            Select = "SELECT IdKat, Kategorija, aktivna FROM Kategorija",
            Kolone = new[] { "IdKat", "Kategorija", "aktivna" },
            Pk = "IdKat",
            Aktivna = "aktivna",
            Excel = new ExcelPodesavanja
            {
                KljucNaziva = "Kategorija",
                Primer = new Dictionary<string, object> { { "Kategorija", "Piće" }, { "aktivna", 1 } }
            }
        };

        public static readonly SifarnikTabela Podkategorije = new SifarnikTabela
        {
            Naslov = "Podkategorije",
            Tabela = "Kategorija1",
            Select = "SELECT IdKat1, IdKat, PodKat, aktivna FROM Kategorija1",
            Kolone = new[] { "IdKat1", "IdKat", "PodKat", "aktivna" },
            Pk = "IdKat1",
            Aktivna = "aktivna",
            Lookups = new Dictionary<string, (string, string, string)>
            {
                { "IdKat", ("SELECT IdKat, Kategorija FROM Kategorija ORDER BY Kategorija", "IdKat", "Kategorija") }
            },
            Excel = new ExcelPodesavanja
            {
                KljucNaziva = "PodKat",
                Primer = new Dictionary<string, object> { { "PodKat", "Sokovi" }, { "aktivna", 1 } }
            }
        };

        public static readonly SifarnikTabela Artikli = new SifarnikTabela
        {
            Naslov = "Artikli",
            Tabela = "Artikli",
            Select = "SELECT IdArtikal, IdKat1, broj, Naziv, NazivKasa, Tip, ProdajnaJedMere, Price, Cost, aktivan, daliProdaja FROM Artikli",
            Kolone = new[] { "IdArtikal", "IdKat1", "broj", "Naziv", "NazivKasa", "Tip", "ProdajnaJedMere", "Price", "Cost", "aktivan", "daliProdaja" },
            Pk = "IdArtikal",
            Aktivna = "aktivan",
            Lookups = new Dictionary<string, (string, string, string)>
            {
                { "IdKat1", ("SELECT IdKat1, PodKat FROM Kategorija1 ORDER BY PodKat", "IdKat1", "PodKat") }
            },
            Excel = new ExcelPodesavanja
            {
                KljucNaziva = "Naziv",
                DaNeKolone = new List<string> { "daliProdaja" },
                // Pri inicijalnom uvozu samo ujednačene vrednosti
                DozvoljeneVrednosti = new Dictionary<string, string[]>
                {
                    { "Tip", new[] { "Šank", "Kuhinja", "Inventar", "Rezervni", "Trošak" } },
                    { "ProdajnaJedMere", new[] { "kom.", "g", "kg", "l" } }
                },
                Primer = new Dictionary<string, object>
                {
                    { "broj", null }, { "Naziv", "Coca-Cola 0,33" }, { "NazivKasa", "Coca-Cola" },
                    { "Tip", "Šank" }, { "ProdajnaJedMere", "kom." }, { "Price", 250 }, { "Cost", 120 },
                    { "aktivan", 1 }, { "daliProdaja", 1 }
                }
            }
        };

        public static readonly SifarnikTabela Konobari = new SifarnikTabela
        {
            Naslov = "Konobari",
            Tabela = "Konobari",
            Select = "SELECT IdKonobar, Ime, Kod, aktivan FROM Konobari",
            Kolone = new[] { "IdKonobar", "Ime", "Kod", "aktivan" },
            Pk = "IdKonobar",
            Aktivna = "aktivan",
            CustomSave = (dataTable, con, txn) =>
            {
                // Sinhronizuj KonobariKodoviKartica sa Kod kolonom
                foreach (DataRow row in dataTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    int id = Convert.ToInt32(row["IdKonobar"]);
                    string kod = row["Kod"].ToString();

                    // Ažuriraj BrojKartice u Konobari da pokazuje na IdKonobar
                    using (var cmd = new SqliteCommand(
                        "UPDATE Konobari SET BrojKartice = @id WHERE IdKonobar = @id", con, txn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    // Upsert u KonobariKodoviKartica
                    using (var cmd = new SqliteCommand(
                        "INSERT OR REPLACE INTO KonobariKodoviKartica (IdKod, Kod) VALUES (@id, @kod)", con, txn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@kod", kod);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        };
    }
}
