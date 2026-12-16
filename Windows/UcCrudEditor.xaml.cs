using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;

namespace WpfAmsterdam
{
    public partial class UcCrudEditor : UserControl
    {
        private string konekcija = Window2.konekcija;
        private string tableName;
        private string selectQuery;
        private string[] columns;
        private string pkColumn;
        private string activeColumn;
        private DataTable dataTable;
        private Action<DataTable, SqliteConnection, SqliteTransaction> customSave;
        private Dictionary<string, (string sql, string valueMember, string displayMember)> lookups;
        private Dictionary<string, DataTable> lookupTables = new Dictionary<string, DataTable>();
        private DataGridFilter filter;
        private string title;
        private ExcelPodesavanja excel;

        public UcCrudEditor(string title, string tableName, string selectQuery,
            string[] columns, string pkColumn, string activeColumn,
            Action<DataTable, SqliteConnection, SqliteTransaction> customSave = null,
            Dictionary<string, (string sql, string valueMember, string displayMember)> lookups = null,
            ExcelPodesavanja excel = null)
        {
            InitializeComponent();
            this.title = title;
            this.excel = excel;
            // Export samo na stranicama koje imaju Excel podešavanja (uvoz je na stranici Import podataka)
            if (excel == null)
                btnExport.Visibility = Visibility.Collapsed;
            this.tableName = tableName;
            this.selectQuery = selectQuery;
            this.columns = columns;
            this.pkColumn = pkColumn;
            this.activeColumn = activeColumn;
            this.customSave = customSave;
            this.lookups = lookups ?? new Dictionary<string, (string, string, string)>();
            txtTitle.Text = title;
            filter = new DataGridFilter(dataGrid);
            filter.Promenjeno += OsveziBrojZapisa;
            LoadLookups();
            LoadData();
        }

        private void LoadLookups()
        {
            foreach (var kv in lookups)
            {
                try
                {
                    lookupTables[kv.Key] = DatabaseHelper.ReaderTabela(konekcija, kv.Value.sql);
                }
                catch { }
            }
        }

        private void LoadData()
        {
            try
            {
                dataTable = DatabaseHelper.ReaderTabela(konekcija, selectQuery);
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Greška pri učitavanju: " + ex.Message);
                dataTable = new DataTable();
                return;
            }

            dataGrid.Columns.Clear();
            foreach (string col in columns)
            {
                if (lookupTables.ContainsKey(col))
                {
                    var info = lookups[col];
                    var lt = lookupTables[col];

                    DataGridComboBoxColumn cbCol = new DataGridComboBoxColumn();
                    cbCol.Header = info.displayMember;
                    cbCol.ItemsSource = lt.DefaultView;
                    cbCol.SelectedValueBinding = new System.Windows.Data.Binding(col);
                    cbCol.SelectedValuePath = info.valueMember;
                    cbCol.DisplayMemberPath = info.displayMember;
                    cbCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star);

                    dataGrid.Columns.Add(cbCol);
                }
                else
                {
                    DataGridTextColumn dgCol = new DataGridTextColumn();
                    dgCol.Header = col;
                    dgCol.Binding = new System.Windows.Data.Binding(col);

                    if (col == pkColumn)
                    {
                        dgCol.IsReadOnly = true;
                        dgCol.Width = 60;
                    }
                    else if (col == activeColumn)
                    {
                        dgCol.Width = 60;
                    }
                    else
                    {
                        dgCol.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
                    }

                    dataGrid.Columns.Add(dgCol);
                }
            }

            // Red za filtriranje ispod zaglavlja; lookup kolone se filtriraju po nazivu
            filter.Povezi(dataTable, FilterLookups());

            dataGrid.ItemsSource = dataTable.DefaultView;
            OsveziBrojZapisa();
        }

        private Dictionary<string, FilterLookup> FilterLookups()
        {
            var rez = new Dictionary<string, FilterLookup>();
            foreach (var kv in lookupTables)
                rez[kv.Key] = new FilterLookup
                {
                    Tabela = kv.Value,
                    ValueMember = lookups[kv.Key].valueMember,
                    DisplayMember = lookups[kv.Key].displayMember
                };
            return rez;
        }

        private ExcelUvozIzvoz NapraviExcel()
        {
            return new ExcelUvozIzvoz(konekcija, title, tableName, selectQuery, columns,
                pkColumn, activeColumn, dataTable, FilterLookups(), excel);
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = title + "_" + DateTime.Now.ToString("yyyy-MM-dd") + ".xlsx"
            };
            if (dlg.ShowDialog() != true) return;

            try
            {
                int broj = NapraviExcel().Izvezi(dlg.FileName);
                string poruka = broj == 0
                    ? "Tabela je prazna - napravljen je šablon za uvoz sa oglednim primerom."
                    : "Izvezeno zapisa: " + broj + ".";
                var odg = System.Windows.Forms.MessageBox.Show(
                    poruka + "\n\n" + dlg.FileName + "\n\nOtvoriti fajl?",
                    "Export to Excel", System.Windows.Forms.MessageBoxButtons.YesNo,
                    System.Windows.Forms.MessageBoxIcon.Information);
                if (odg == System.Windows.Forms.DialogResult.Yes)
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Greška pri izvozu: " + ex.Message, "Greška",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        private void OsveziBrojZapisa()
        {
            txtCount.Text = filter.Aktivan
                ? "Prikazano " + filter.BrojPrikazanih + " od " + filter.BrojUkupno + " zapisa"
                : filter.BrojUkupno + " zapisa";
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            // Novi red mora biti vidljiv - poništi filtere
            filter.Ponisti();

            DataRow newRow = dataTable.NewRow();

            // Izračunaj sledeći ID za PK kolonu
            int maxId = 0;
            foreach (DataRow row in dataTable.Rows)
            {
                if (row.RowState == DataRowState.Deleted) continue;
                int id = Convert.ToInt32(row[pkColumn]);
                if (id > maxId) maxId = id;
            }

            // Postavi default vrednosti
            foreach (DataColumn col in dataTable.Columns)
            {
                if (col.ColumnName == pkColumn)
                    newRow[col] = maxId + 1;
                else if (col.DataType == typeof(string))
                    newRow[col] = "";
                else if (col.DataType == typeof(int) || col.DataType == typeof(long))
                    newRow[col] = 0;
                else if (col.DataType == typeof(double) || col.DataType == typeof(float))
                    newRow[col] = 0.0;
                else if (col.DataType == typeof(bool))
                    newRow[col] = true;
            }

            // Aktivna/aktivan default = 1
            if (dataTable.Columns.Contains(activeColumn))
                newRow[activeColumn] = 1;

            dataTable.Rows.Add(newRow);
            dataGrid.ScrollIntoView(dataGrid.Items[dataGrid.Items.Count - 1]);
            dataGrid.SelectedItem = dataGrid.Items[dataGrid.Items.Count - 1];
            OsveziBrojZapisa();
        }

        private void btnObrisi_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem == null)
            {
                System.Windows.Forms.MessageBox.Show("Izaberite red za brisanje.");
                return;
            }

            DataRowView row = dataGrid.SelectedItem as DataRowView;
            if (row == null) return;

            var result = System.Windows.Forms.MessageBox.Show(
                "Da li ste sigurni da želite da deaktivirate ovaj zapis?",
                "Brisanje", System.Windows.Forms.MessageBoxButtons.YesNo,
                System.Windows.Forms.MessageBoxIcon.Warning);

            if (result == System.Windows.Forms.DialogResult.Yes)
            {
                try
                {
                    DataRow dr = row.Row;

                    // Novi red koji još nije sačuvan u bazi - samo ga ukloni iz prikaza
                    if (dr.RowState == DataRowState.Added)
                    {
                        dr.Delete();
                        OsveziBrojZapisa();
                        return;
                    }

                    // Soft delete u bazi
                    long pkValue = Convert.ToInt64(dr[pkColumn]);
                    using (SqliteConnection con = new SqliteConnection(konekcija))
                    {
                        con.Open();
                        using (SqliteCommand cmd = new SqliteCommand(
                            "UPDATE " + tableName + " SET " + activeColumn + " = 0 WHERE " + pkColumn + " = @pk", con))
                        {
                            cmd.Parameters.AddWithValue("@pk", pkValue);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Skloni red iz prikaza - AcceptChanges samo nad ovim redom,
                    // da nesačuvane izmene u drugim redovima ostanu za "Sačuvaj izmene"
                    dr.Delete();
                    dr.AcceptChanges();
                    OsveziBrojZapisa();
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "Greška pri brisanju: " + ex.Message, "Greška",
                        System.Windows.Forms.MessageBoxButtons.OK,
                        System.Windows.Forms.MessageBoxIcon.Error);
                }
            }
        }

        private void btnSacuvaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int updated = 0;
                int inserted = 0;

                using (SqliteConnection con = new SqliteConnection(konekcija))
                {
                    con.Open();

                    using (SqliteCommand fkOff = new SqliteCommand("PRAGMA foreign_keys = OFF", con))
                        fkOff.ExecuteNonQuery();

                    using (SqliteTransaction txn = con.BeginTransaction())
                    {
                        foreach (DataRow row in dataTable.Rows)
                        {
                            if (row.RowState == DataRowState.Deleted) continue;
                            if (row.RowState == DataRowState.Unchanged) continue;

                            if (row.RowState == DataRowState.Added)
                            {
                                // INSERT novi red
                                string cols = string.Join(", ", columns);
                                string parStr = "";
                                for (int i = 0; i < columns.Length; i++)
                                {
                                    if (i > 0) parStr += ", ";
                                    parStr += "@p" + i;
                                }

                                using (SqliteCommand cmd = new SqliteCommand(
                                    "INSERT INTO " + tableName + " (" + cols + ") VALUES (" + parStr + ")",
                                    con, txn))
                                {
                                    for (int i = 0; i < columns.Length; i++)
                                    {
                                        object val = row[columns[i]];
                                        if (val == null || val == DBNull.Value) val = 0;
                                        cmd.Parameters.AddWithValue("@p" + i, val);
                                    }
                                    cmd.ExecuteNonQuery();
                                    inserted++;
                                }
                            }
                            else if (row.RowState == DataRowState.Modified)
                            {
                                // UPDATE postojeći red
                                string setClause = "";
                                for (int i = 0; i < columns.Length; i++)
                                {
                                    if (columns[i] == pkColumn) continue;
                                    if (setClause.Length > 0) setClause += ", ";
                                    setClause += columns[i] + " = @p" + i;
                                }

                                using (SqliteCommand cmd = new SqliteCommand(
                                    "UPDATE " + tableName + " SET " + setClause +
                                    " WHERE " + pkColumn + " = @pk",
                                    con, txn))
                                {
                                    for (int i = 0; i < columns.Length; i++)
                                    {
                                        if (columns[i] == pkColumn) continue;
                                        object val = row[columns[i]];
                                        if (val == null || val == DBNull.Value) val = 0;
                                        cmd.Parameters.AddWithValue("@p" + i, val);
                                    }
                                    cmd.Parameters.AddWithValue("@pk", Convert.ToInt64(row[pkColumn]));
                                    cmd.ExecuteNonQuery();
                                    updated++;
                                }
                            }
                        }

                        // Custom save logika (npr. za konobari kartice)
                        if (customSave != null)
                            customSave(dataTable, con, txn);

                        txn.Commit();
                    }

                    using (SqliteCommand fkOn = new SqliteCommand("PRAGMA foreign_keys = ON", con))
                        fkOn.ExecuteNonQuery();
                }

                System.Windows.Forms.MessageBox.Show(
                    "Izmenjeno: " + updated + ", Dodato: " + inserted,
                    "Uspeh", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Information);

                // Ponovo učitaj podatke iz baze da budu konzistentni
                LoadData();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Greška: " + ex.Message, "Greška",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Da li postoje izmene u tabeli koje nisu sačuvane u bazu
        /// </summary>
        public bool ImaNesacuvanihIzmena()
        {
            dataGrid.CommitEdit(DataGridEditingUnit.Row, true);
            return dataTable != null && dataTable.GetChanges() != null;
        }
    }
}
