namespace WpfAmsterdam
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle25 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle26 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle27 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle28 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle29 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle30 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle31 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle32 = new System.Windows.Forms.DataGridViewCellStyle();
            btnZatvoriSto = new System.Windows.Forms.Button();
            DataGridView1 = new System.Windows.Forms.DataGridView();
            Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            IdArtikal = new System.Windows.Forms.DataGridViewComboBoxColumn();
            ArtikliBindingSource1 = new System.Windows.Forms.BindingSource(components);
            DsArtikli = new DsArtikli();
            DeoPorcije = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Komada = new System.Windows.Forms.DataGridViewTextBoxColumn();
            JedMere = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Cena = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Ukupno = new System.Windows.Forms.DataGridViewTextBoxColumn();
            SplitContainer2 = new System.Windows.Forms.SplitContainer();
            btnPrebaci = new System.Windows.Forms.Button();
            lblSuma = new System.Windows.Forms.Label();
            DataGridView2 = new System.Windows.Forms.DataGridView();
            Id1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            IdArtikal1 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            DeoPorcije1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Komada1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            JedMere1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Cena1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Ukupno1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            vreme = new System.Windows.Forms.DataGridViewTextBoxColumn();
            rtb1 = new System.Windows.Forms.RichTextBox();
            KategorijaDataGridView = new System.Windows.Forms.DataGridView();
            btnKat = new System.Windows.Forms.DataGridViewButtonColumn();
            KategorijaBindingSource = new System.Windows.Forms.BindingSource(components);
            Label1 = new System.Windows.Forms.Label();
            flPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            Button1 = new System.Windows.Forms.Button();
            btnUpisi = new System.Windows.Forms.Button();
            Label2 = new System.Windows.Forms.Label();
            lblUkupno = new System.Windows.Forms.Label();
            btnPonisti = new System.Windows.Forms.Button();
            btnCena = new System.Windows.Forms.Button();
            lblCena = new System.Windows.Forms.Label();
            lblJM = new System.Windows.Forms.Label();
            btnDeo = new System.Windows.Forms.Button();
            lblDeo = new System.Windows.Forms.Label();
            btnKomada = new System.Windows.Forms.Button();
            lblKomada = new System.Windows.Forms.Label();
            flPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            Panel2 = new System.Windows.Forms.Panel();
            btnRacun = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)DataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ArtikliBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DsArtikli).BeginInit();
            ((System.ComponentModel.ISupportInitialize)SplitContainer2).BeginInit();
            SplitContainer2.Panel1.SuspendLayout();
            SplitContainer2.Panel2.SuspendLayout();
            SplitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)KategorijaDataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)KategorijaBindingSource).BeginInit();
            Panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnZatvoriSto
            // 
            btnZatvoriSto.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnZatvoriSto.BackColor = System.Drawing.Color.Red;
            btnZatvoriSto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnZatvoriSto.ForeColor = System.Drawing.Color.White;
            btnZatvoriSto.Location = new System.Drawing.Point(1078, 1);
            btnZatvoriSto.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnZatvoriSto.Name = "btnZatvoriSto";
            btnZatvoriSto.Size = new System.Drawing.Size(110, 72);
            btnZatvoriSto.TabIndex = 0;
            btnZatvoriSto.Text = "Zatvori sto";
            btnZatvoriSto.UseVisualStyleBackColor = false;
            btnZatvoriSto.Click += btnZatvoriSto_Click;
            // 
            // DataGridView1
            // 
            DataGridView1.AllowUserToAddRows = false;
            DataGridView1.AllowUserToDeleteRows = false;
            DataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.Bisque;
            DataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle17;
            DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Id, IdArtikal, DeoPorcije, Komada, JedMere, Cena, Ukupno });
            DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            DataGridView1.Location = new System.Drawing.Point(0, 0);
            DataGridView1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            DataGridView1.Name = "DataGridView1";
            DataGridView1.ReadOnly = true;
            DataGridView1.RowHeadersWidth = 11;
            DataGridView1.Size = new System.Drawing.Size(175, 138);
            DataGridView1.TabIndex = 1;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            Id.DefaultCellStyle = dataGridViewCellStyle18;
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Width = 40;
            // 
            // IdArtikal
            // 
            IdArtikal.DataPropertyName = "IdArtikal";
            IdArtikal.DataSource = ArtikliBindingSource1;
            IdArtikal.DisplayMember = "NazivKasa";
            IdArtikal.DisplayStyleForCurrentCellOnly = true;
            IdArtikal.HeaderText = "Artikal";
            IdArtikal.Name = "IdArtikal";
            IdArtikal.ReadOnly = true;
            IdArtikal.ValueMember = "IdArtikal";
            IdArtikal.Width = 170;
            // 
            // ArtikliBindingSource1
            // 
            ArtikliBindingSource1.DataMember = "Artikli";
            ArtikliBindingSource1.DataSource = DsArtikli;
            // 
            // DsArtikli
            // 
            DsArtikli.DataSetName = "dsArtikli";
            //DsArtikli.Relations.AddRange(new System.Data.DataRelation[] { new System.Data.DataRelation("Kategorija_Kategorija1", "Kategorija", "Kategorija1", new string[] { "IdKat" }, new string[] { "IdKat" }, false), new System.Data.DataRelation("Kategorija1_Artikli", "Kategorija1", "Artikli", new string[] { "IdKat1" }, new string[] { "IdKat1" }, false) });
            // 
            // DeoPorcije
            // 
            DeoPorcije.DataPropertyName = "DeoPorcije";
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            DeoPorcije.DefaultCellStyle = dataGridViewCellStyle19;
            DeoPorcije.HeaderText = "deo";
            DeoPorcije.Name = "DeoPorcije";
            DeoPorcije.ReadOnly = true;
            DeoPorcije.Width = 40;
            // 
            // Komada
            // 
            Komada.DataPropertyName = "Komada";
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            Komada.DefaultCellStyle = dataGridViewCellStyle20;
            Komada.HeaderText = "kom.";
            Komada.Name = "Komada";
            Komada.ReadOnly = true;
            Komada.Width = 50;
            // 
            // JedMere
            // 
            JedMere.DataPropertyName = "JedMere";
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            JedMere.DefaultCellStyle = dataGridViewCellStyle21;
            JedMere.HeaderText = "jm.";
            JedMere.Name = "JedMere";
            JedMere.ReadOnly = true;
            JedMere.Width = 40;
            // 
            // Cena
            // 
            Cena.DataPropertyName = "Cena";
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopRight;
            dataGridViewCellStyle22.Format = "N0";
            dataGridViewCellStyle22.NullValue = "0";
            Cena.DefaultCellStyle = dataGridViewCellStyle22;
            Cena.HeaderText = "cena";
            Cena.Name = "Cena";
            Cena.ReadOnly = true;
            Cena.Width = 60;
            // 
            // Ukupno
            // 
            Ukupno.DataPropertyName = "Ukupno";
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle23.Format = "N0";
            dataGridViewCellStyle23.NullValue = "0";
            Ukupno.DefaultCellStyle = dataGridViewCellStyle23;
            Ukupno.HeaderText = "Uk.";
            Ukupno.Name = "Ukupno";
            Ukupno.ReadOnly = true;
            Ukupno.Width = 60;
            // 
            // SplitContainer2
            // 
            SplitContainer2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            SplitContainer2.Location = new System.Drawing.Point(1018, 75);
            SplitContainer2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            SplitContainer2.Name = "SplitContainer2";
            SplitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // SplitContainer2.Panel1
            // 
            SplitContainer2.Panel1.Controls.Add(DataGridView1);
            // 
            // SplitContainer2.Panel2
            // 
            SplitContainer2.Panel2.Controls.Add(btnPrebaci);
            SplitContainer2.Panel2.Controls.Add(lblSuma);
            SplitContainer2.Panel2.Controls.Add(DataGridView2);
            SplitContainer2.Panel2.Controls.Add(rtb1);
            SplitContainer2.Size = new System.Drawing.Size(175, 553);
            SplitContainer2.SplitterDistance = 138;
            SplitContainer2.SplitterWidth = 5;
            SplitContainer2.TabIndex = 0;
            // 
            // btnPrebaci
            // 
            btnPrebaci.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnPrebaci.BackColor = System.Drawing.SystemColors.Control;
            btnPrebaci.BackgroundImage = Properties.Resources._00450_printer;
            btnPrebaci.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btnPrebaci.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnPrebaci.ForeColor = System.Drawing.Color.White;
            btnPrebaci.Image = Properties.Resources._00450_printer;
            btnPrebaci.Location = new System.Drawing.Point(33, 314);
            btnPrebaci.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPrebaci.Name = "btnPrebaci";
            btnPrebaci.Size = new System.Drawing.Size(139, 85);
            btnPrebaci.TabIndex = 14;
            btnPrebaci.UseVisualStyleBackColor = false;
            btnPrebaci.Click += btnPrebaci_Click;
            // 
            // lblSuma
            // 
            lblSuma.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lblSuma.BackColor = System.Drawing.Color.Gold;
            lblSuma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblSuma.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblSuma.ForeColor = System.Drawing.Color.Black;
            lblSuma.Location = new System.Drawing.Point(0, 314);
            lblSuma.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSuma.Name = "lblSuma";
            lblSuma.Size = new System.Drawing.Size(25, 41);
            lblSuma.TabIndex = 13;
            lblSuma.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DataGridView2
            // 
            DataGridView2.AllowUserToAddRows = false;
            DataGridView2.AllowUserToDeleteRows = false;
            DataGridView2.AllowUserToOrderColumns = true;
            dataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(128, 255, 255);
            DataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle24;
            DataGridView2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { Id1, IdArtikal1, DeoPorcije1, Komada1, JedMere1, Cena1, Ukupno1, vreme });
            DataGridView2.Location = new System.Drawing.Point(0, 3);
            DataGridView2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            DataGridView2.Name = "DataGridView2";
            DataGridView2.ReadOnly = true;
            DataGridView2.RowHeadersWidth = 11;
            DataGridView2.Size = new System.Drawing.Size(175, 304);
            DataGridView2.TabIndex = 0;
            // 
            // Id1
            // 
            Id1.DataPropertyName = "Id";
            dataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            Id1.DefaultCellStyle = dataGridViewCellStyle25;
            Id1.HeaderText = "Id";
            Id1.Name = "Id1";
            Id1.ReadOnly = true;
            Id1.Width = 40;
            // 
            // IdArtikal1
            // 
            IdArtikal1.DataPropertyName = "IdArtikal";
            IdArtikal1.DataSource = ArtikliBindingSource1;
            IdArtikal1.DisplayMember = "NazivKasa";
            IdArtikal1.DisplayStyleForCurrentCellOnly = true;
            IdArtikal1.HeaderText = "Artikal";
            IdArtikal1.Name = "IdArtikal1";
            IdArtikal1.ReadOnly = true;
            IdArtikal1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            IdArtikal1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            IdArtikal1.ValueMember = "IdArtikal";
            IdArtikal1.Width = 170;
            // 
            // DeoPorcije1
            // 
            DeoPorcije1.DataPropertyName = "DeoPorcije";
            dataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            DeoPorcije1.DefaultCellStyle = dataGridViewCellStyle26;
            DeoPorcije1.HeaderText = "deo";
            DeoPorcije1.Name = "DeoPorcije1";
            DeoPorcije1.ReadOnly = true;
            DeoPorcije1.Width = 40;
            // 
            // Komada1
            // 
            Komada1.DataPropertyName = "Komada";
            dataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            Komada1.DefaultCellStyle = dataGridViewCellStyle27;
            Komada1.HeaderText = "kom";
            Komada1.Name = "Komada1";
            Komada1.ReadOnly = true;
            Komada1.Width = 50;
            // 
            // JedMere1
            // 
            JedMere1.DataPropertyName = "JedMere";
            dataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            JedMere1.DefaultCellStyle = dataGridViewCellStyle28;
            JedMere1.HeaderText = "jm.";
            JedMere1.Name = "JedMere1";
            JedMere1.ReadOnly = true;
            JedMere1.Width = 40;
            // 
            // Cena1
            // 
            Cena1.DataPropertyName = "Cena";
            dataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle29.Format = "N0";
            dataGridViewCellStyle29.NullValue = "0";
            Cena1.DefaultCellStyle = dataGridViewCellStyle29;
            Cena1.HeaderText = "cena";
            Cena1.Name = "Cena1";
            Cena1.ReadOnly = true;
            Cena1.Width = 60;
            // 
            // Ukupno1
            // 
            Ukupno1.DataPropertyName = "Ukupno";
            dataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle30.Format = "N0";
            dataGridViewCellStyle30.NullValue = "0";
            Ukupno1.DefaultCellStyle = dataGridViewCellStyle30;
            Ukupno1.HeaderText = "Uk.";
            Ukupno1.Name = "Ukupno1";
            Ukupno1.ReadOnly = true;
            Ukupno1.Width = 60;
            // 
            // vreme
            // 
            vreme.DataPropertyName = "vreme";
            vreme.HeaderText = "Vreme";
            vreme.Name = "vreme";
            vreme.ReadOnly = true;
            vreme.Width = 70;
            // 
            // rtb1
            // 
            rtb1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            rtb1.Location = new System.Drawing.Point(0, 359);
            rtb1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            rtb1.Name = "rtb1";
            rtb1.Size = new System.Drawing.Size(25, 40);
            rtb1.TabIndex = 16;
            rtb1.Text = "";
            // 
            // KategorijaDataGridView
            // 
            KategorijaDataGridView.AllowUserToAddRows = false;
            KategorijaDataGridView.AllowUserToDeleteRows = false;
            KategorijaDataGridView.AllowUserToResizeColumns = false;
            KategorijaDataGridView.AllowUserToResizeRows = false;
            dataGridViewCellStyle31.BackColor = System.Drawing.Color.BurlyWood;
            KategorijaDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle31;
            KategorijaDataGridView.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            KategorijaDataGridView.AutoGenerateColumns = false;
            KategorijaDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            KategorijaDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            KategorijaDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            KategorijaDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            KategorijaDataGridView.ColumnHeadersVisible = false;
            KategorijaDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { btnKat });
            KategorijaDataGridView.DataSource = KategorijaBindingSource;
            KategorijaDataGridView.Location = new System.Drawing.Point(2, 8);
            KategorijaDataGridView.Name = "KategorijaDataGridView";
            KategorijaDataGridView.RowHeadersVisible = false;
            KategorijaDataGridView.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.SaddleBrown;
            KategorijaDataGridView.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            KategorijaDataGridView.RowTemplate.Height = 70;
            KategorijaDataGridView.RowTemplate.ReadOnly = true;
            KategorijaDataGridView.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            KategorijaDataGridView.ScrollBars = System.Windows.Forms.ScrollBars.None;
            KategorijaDataGridView.Size = new System.Drawing.Size(130, 536);
            KategorijaDataGridView.TabIndex = 0;
            KategorijaDataGridView.CellContentClick += KategorijaDataGridView_CellContentClick;
            // 
            // btnKat
            // 
            btnKat.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            btnKat.DataPropertyName = "Kategorija";
            dataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle32.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            dataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            btnKat.DefaultCellStyle = dataGridViewCellStyle32;
            btnKat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnKat.HeaderText = "Kategorija";
            btnKat.Name = "btnKat";
            btnKat.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            btnKat.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // KategorijaBindingSource
            // 
            KategorijaBindingSource.DataMember = "Kategorija";
            KategorijaBindingSource.DataSource = DsArtikli;
            // 
            // Label1
            // 
            Label1.BackColor = System.Drawing.Color.DarkOliveGreen;
            Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label1.ForeColor = System.Drawing.Color.White;
            Label1.Location = new System.Drawing.Point(161, 5);
            Label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label1.Name = "Label1";
            Label1.Size = new System.Drawing.Size(180, 69);
            Label1.TabIndex = 3;
            Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flPanel2
            // 
            flPanel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            flPanel2.AutoScroll = true;
            flPanel2.BackColor = System.Drawing.Color.Transparent;
            flPanel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            flPanel2.Location = new System.Drawing.Point(498, 77);
            flPanel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            flPanel2.Name = "flPanel2";
            flPanel2.Size = new System.Drawing.Size(512, 550);
            flPanel2.TabIndex = 15;
            // 
            // Button1
            // 
            Button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            Button1.BackColor = System.Drawing.Color.DarkOliveGreen;
            Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Button1.ForeColor = System.Drawing.Color.White;
            Button1.Location = new System.Drawing.Point(751, 1);
            Button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Button1.Name = "Button1";
            Button1.Size = new System.Drawing.Size(92, 75);
            Button1.TabIndex = 6;
            Button1.Text = "--";
            Button1.UseVisualStyleBackColor = false;
            Button1.Click += Button1_Click;
            // 
            // btnUpisi
            // 
            btnUpisi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnUpisi.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            btnUpisi.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btnUpisi.FlatAppearance.BorderSize = 0;
            btnUpisi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpisi.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnUpisi.ForeColor = System.Drawing.Color.White;
            btnUpisi.Location = new System.Drawing.Point(850, 2);
            btnUpisi.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnUpisi.Name = "btnUpisi";
            btnUpisi.Size = new System.Drawing.Size(105, 72);
            btnUpisi.TabIndex = 13;
            btnUpisi.Text = "Upiši";
            btnUpisi.UseVisualStyleBackColor = false;
            btnUpisi.Click += btnUpisi_Click;
            // 
            // Label2
            // 
            Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            Label2.BackColor = System.Drawing.Color.DarkOliveGreen;
            Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            Label2.ForeColor = System.Drawing.Color.White;
            Label2.Location = new System.Drawing.Point(348, 5);
            Label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            Label2.Name = "Label2";
            Label2.Size = new System.Drawing.Size(289, 69);
            Label2.TabIndex = 4;
            Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUkupno
            // 
            lblUkupno.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblUkupno.BackColor = System.Drawing.Color.Gold;
            lblUkupno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblUkupno.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblUkupno.ForeColor = System.Drawing.Color.Black;
            lblUkupno.Location = new System.Drawing.Point(225, 104);
            lblUkupno.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblUkupno.Name = "lblUkupno";
            lblUkupno.Size = new System.Drawing.Size(105, 85);
            lblUkupno.TabIndex = 12;
            lblUkupno.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPonisti
            // 
            btnPonisti.BackColor = System.Drawing.SystemColors.Control;
            btnPonisti.BackgroundImage = Properties.Resources.delete;
            btnPonisti.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            btnPonisti.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnPonisti.ForeColor = System.Drawing.Color.White;
            btnPonisti.Location = new System.Drawing.Point(225, 196);
            btnPonisti.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPonisti.Name = "btnPonisti";
            btnPonisti.Size = new System.Drawing.Size(105, 85);
            btnPonisti.TabIndex = 15;
            btnPonisti.UseVisualStyleBackColor = false;
            btnPonisti.Click += btnPonisti_Click;
            // 
            // btnCena
            // 
            btnCena.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnCena.BackColor = System.Drawing.Color.DarkOliveGreen;
            btnCena.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnCena.ForeColor = System.Drawing.Color.White;
            btnCena.Location = new System.Drawing.Point(1, 196);
            btnCena.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnCena.Name = "btnCena";
            btnCena.Size = new System.Drawing.Size(105, 85);
            btnCena.TabIndex = 11;
            btnCena.Text = "cena";
            btnCena.UseVisualStyleBackColor = false;
            btnCena.Click += btnCena_Click;
            // 
            // lblCena
            // 
            lblCena.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblCena.BackColor = System.Drawing.Color.DarkOliveGreen;
            lblCena.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblCena.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblCena.ForeColor = System.Drawing.Color.White;
            lblCena.Location = new System.Drawing.Point(113, 196);
            lblCena.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCena.Name = "lblCena";
            lblCena.Size = new System.Drawing.Size(105, 85);
            lblCena.TabIndex = 10;
            lblCena.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblJM
            // 
            lblJM.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblJM.BackColor = System.Drawing.Color.DarkOliveGreen;
            lblJM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblJM.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblJM.ForeColor = System.Drawing.Color.White;
            lblJM.Location = new System.Drawing.Point(225, 12);
            lblJM.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblJM.Name = "lblJM";
            lblJM.Size = new System.Drawing.Size(105, 85);
            lblJM.TabIndex = 9;
            lblJM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDeo
            // 
            btnDeo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnDeo.BackColor = System.Drawing.Color.DarkOliveGreen;
            btnDeo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnDeo.ForeColor = System.Drawing.Color.White;
            btnDeo.Location = new System.Drawing.Point(2, 104);
            btnDeo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnDeo.Name = "btnDeo";
            btnDeo.Size = new System.Drawing.Size(105, 85);
            btnDeo.TabIndex = 8;
            btnDeo.Text = "deo porcije";
            btnDeo.UseVisualStyleBackColor = false;
            btnDeo.Click += btnDeo_Click;
            // 
            // lblDeo
            // 
            lblDeo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblDeo.BackColor = System.Drawing.Color.DarkOliveGreen;
            lblDeo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblDeo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblDeo.ForeColor = System.Drawing.Color.White;
            lblDeo.Location = new System.Drawing.Point(113, 104);
            lblDeo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDeo.Name = "lblDeo";
            lblDeo.Size = new System.Drawing.Size(105, 85);
            lblDeo.TabIndex = 7;
            lblDeo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnKomada
            // 
            btnKomada.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            btnKomada.BackColor = System.Drawing.Color.DarkOliveGreen;
            btnKomada.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            btnKomada.ForeColor = System.Drawing.Color.White;
            btnKomada.Location = new System.Drawing.Point(2, 12);
            btnKomada.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnKomada.Name = "btnKomada";
            btnKomada.Size = new System.Drawing.Size(105, 85);
            btnKomada.TabIndex = 6;
            btnKomada.Text = "komada";
            btnKomada.UseVisualStyleBackColor = false;
            btnKomada.Click += btnKomada_Click;
            // 
            // lblKomada
            // 
            lblKomada.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblKomada.BackColor = System.Drawing.Color.DarkOliveGreen;
            lblKomada.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lblKomada.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            lblKomada.ForeColor = System.Drawing.Color.White;
            lblKomada.Location = new System.Drawing.Point(644, 5);
            lblKomada.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblKomada.Name = "lblKomada";
            lblKomada.Size = new System.Drawing.Size(100, 69);
            lblKomada.TabIndex = 5;
            lblKomada.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flPanel1
            // 
            flPanel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            flPanel1.BackColor = System.Drawing.Color.Transparent;
            flPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            flPanel1.Location = new System.Drawing.Point(161, 75);
            flPanel1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            flPanel1.Name = "flPanel1";
            flPanel1.Size = new System.Drawing.Size(344, 270);
            flPanel1.TabIndex = 4;
            // 
            // Panel2
            // 
            Panel2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            Panel2.BackColor = System.Drawing.Color.Transparent;
            Panel2.Controls.Add(btnPonisti);
            Panel2.Controls.Add(lblUkupno);
            Panel2.Controls.Add(lblJM);
            Panel2.Controls.Add(btnKomada);
            Panel2.Controls.Add(lblDeo);
            Panel2.Controls.Add(btnCena);
            Panel2.Controls.Add(btnDeo);
            Panel2.Controls.Add(lblCena);
            Panel2.Location = new System.Drawing.Point(161, 341);
            Panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            Panel2.Name = "Panel2";
            Panel2.Size = new System.Drawing.Size(344, 287);
            Panel2.TabIndex = 0;
            // 
            // btnRacun
            // 
            btnRacun.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnRacun.BackColor = System.Drawing.Color.Red;
            btnRacun.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            btnRacun.ForeColor = System.Drawing.Color.White;
            btnRacun.Location = new System.Drawing.Point(962, 1);
            btnRacun.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnRacun.Name = "btnRacun";
            btnRacun.Size = new System.Drawing.Size(108, 72);
            btnRacun.TabIndex = 14;
            btnRacun.Text = "Račun";
            btnRacun.UseVisualStyleBackColor = false;
            btnRacun.Click += btnRacun_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.Gray;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            ClientSize = new System.Drawing.Size(1196, 678);
            Controls.Add(flPanel2);
            Controls.Add(btnRacun);
            Controls.Add(lblKomada);
            Controls.Add(Panel2);
            Controls.Add(flPanel1);
            Controls.Add(Button1);
            Controls.Add(Label1);
            Controls.Add(KategorijaDataGridView);
            Controls.Add(btnUpisi);
            Controls.Add(Label2);
            Controls.Add(SplitContainer2);
            Controls.Add(btnZatvoriSto);
            DoubleBuffered = true;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Naručivanje";
            WindowState = System.Windows.Forms.FormWindowState.Maximized;
            Load += Form1_Load;
            Paint += Form1_Paint;
            ((System.ComponentModel.ISupportInitialize)DataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ArtikliBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)DsArtikli).EndInit();
            SplitContainer2.Panel1.ResumeLayout(false);
            SplitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)SplitContainer2).EndInit();
            SplitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)KategorijaDataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)KategorijaBindingSource).EndInit();
            Panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        internal System.Windows.Forms.Button btnZatvoriSto;
        internal System.Windows.Forms.DataGridView DataGridView1;
        internal System.Windows.Forms.SplitContainer SplitContainer2;
        internal System.Windows.Forms.DataGridView DataGridView2;
        internal WpfAmsterdam.DsArtikli DsArtikli;
        internal System.Windows.Forms.BindingSource KategorijaBindingSource;
        internal WpfAmsterdam.KategorijaTableAdapter KategorijaTableAdapter;
        internal WpfAmsterdam.Kategorija1TableAdapter Kategorija1TableAdapter;
        internal WpfAmsterdam.ArtikliTableAdapter ArtikliTableAdapter;
        internal System.Windows.Forms.DataGridView KategorijaDataGridView;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label Label2;
        internal System.Windows.Forms.Label lblKomada;
        internal System.Windows.Forms.Button btnKomada;
        internal System.Windows.Forms.Button btnDeo;
        internal System.Windows.Forms.Label lblDeo;
        internal System.Windows.Forms.Button btnCena;
        internal System.Windows.Forms.Label lblCena;
        internal System.Windows.Forms.Label lblJM;
        internal System.Windows.Forms.Label lblUkupno;
        internal System.Windows.Forms.Button btnUpisi;
        internal System.Windows.Forms.BindingSource ArtikliBindingSource1;
        internal System.Windows.Forms.FlowLayoutPanel flPanel1;
        internal System.Windows.Forms.Button btnPrebaci;
        internal System.Windows.Forms.Button btnPonisti;
        internal System.Windows.Forms.Panel Panel2;
        internal System.Windows.Forms.DataGridViewButtonColumn btnKat;
        internal System.Windows.Forms.FlowLayoutPanel flPanel2;
        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.RichTextBox rtb1;
        internal System.Windows.Forms.Label lblSuma;
        internal System.Windows.Forms.Button btnRacun;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Id;
        internal System.Windows.Forms.DataGridViewComboBoxColumn IdArtikal;
        internal System.Windows.Forms.DataGridViewTextBoxColumn DeoPorcije;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Komada;
        internal System.Windows.Forms.DataGridViewTextBoxColumn JedMere;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Cena;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Ukupno;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Id1;
        internal System.Windows.Forms.DataGridViewComboBoxColumn IdArtikal1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn DeoPorcije1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Komada1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn JedMere1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Cena1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn Ukupno1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn vreme;
    }
}
