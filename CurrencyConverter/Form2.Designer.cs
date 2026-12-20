namespace CurrencyConverter
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlRates = new System.Windows.Forms.Panel();
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.lblCurrencyCount = new System.Windows.Forms.Label();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlConvert = new System.Windows.Forms.Panel();
            this.lblUnitRate = new System.Windows.Forms.Label();
            this.btnAddFav = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.btnSwap = new System.Windows.Forms.Button();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.lblConvertTitle = new System.Windows.Forms.Label();
            this.pnlFavorites = new System.Windows.Forms.Panel();
            this.lblFavHint = new System.Windows.Forms.Label();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.colFavFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFavTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteFav = new System.Windows.Forms.Button();
            this.btnUsePair = new System.Windows.Forms.Button();
            this.lblFavTitle = new System.Windows.Forms.Label();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.cmbHistoryCurrency = new System.Windows.Forms.ComboBox();
            this.lblAvgRate = new System.Windows.Forms.Label();
            this.lblMaxRate = new System.Windows.Forms.Label();
            this.lblMinRate = new System.Windows.Forms.Label();
            this.lblDaysCount = new System.Windows.Forms.Label();
            this.pnlChart = new System.Windows.Forms.Panel();
            this.btnShowChart = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
            this.labei6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlRates.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.pnlConvert.SuspendLayout();
            this.pnlFavorites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.pnlHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.MediumBlue;
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConvert);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.btnMenu);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(180, 453);
            this.pnlSidebar.TabIndex = 0;
            this.pnlSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlSidebar_Paint);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Thistle;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Location = new System.Drawing.Point(26, 368);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(130, 35);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.Thistle;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Location = new System.Drawing.Point(26, 307);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(130, 35);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.Thistle;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Location = new System.Drawing.Point(26, 250);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(130, 35);
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.Thistle;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Location = new System.Drawing.Point(26, 191);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(130, 35);
            this.btnConvert.TabIndex = 3;
            this.btnConvert.Text = "تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnRates
            // 
            this.btnRates.BackColor = System.Drawing.Color.Thistle;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Location = new System.Drawing.Point(26, 134);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(130, 35);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = false;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.Thistle;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Location = new System.Drawing.Point(26, 80);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(130, 35);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.Thistle;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Location = new System.Drawing.Point(26, 26);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(130, 35);
            this.btnMenu.TabIndex = 0;
            this.btnMenu.Text = "القائمة";
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlRates);
            this.pnlMain.Controls.Add(this.label4);
            this.pnlMain.Controls.Add(this.label3);
            this.pnlMain.Controls.Add(this.label2);
            this.pnlMain.Controls.Add(this.label1);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(180, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(642, 453);
            this.pnlMain.TabIndex = 1;
            this.pnlMain.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMain_Paint);
            // 
            // pnlRates
            // 
            this.pnlRates.Controls.Add(this.cmbDates);
            this.pnlRates.Controls.Add(this.lblCurrencyCount);
            this.pnlRates.Controls.Add(this.dgvRates);
            this.pnlRates.Controls.Add(this.btnImportJson);
            this.pnlRates.Controls.Add(this.lblDate);
            this.pnlRates.Controls.Add(this.label5);
            this.pnlRates.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRates.Location = new System.Drawing.Point(0, 0);
            this.pnlRates.Name = "pnlRates";
            this.pnlRates.Size = new System.Drawing.Size(642, 453);
            this.pnlRates.TabIndex = 4;
            this.pnlRates.Visible = false;
            this.pnlRates.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRates_Paint);
            // 
            // cmbDates
            // 
            this.cmbDates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new System.Drawing.Point(390, 86);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(121, 24);
            this.cmbDates.TabIndex = 5;
            this.cmbDates.SelectedIndexChanged += new System.EventHandler(this.cmbDates_SelectedIndexChanged);
            // 
            // lblCurrencyCount
            // 
            this.lblCurrencyCount.AutoSize = true;
            this.lblCurrencyCount.Location = new System.Drawing.Point(538, 412);
            this.lblCurrencyCount.Name = "lblCurrencyCount";
            this.lblCurrencyCount.Size = new System.Drawing.Size(92, 17);
            this.lblCurrencyCount.TabIndex = 4;
            this.lblCurrencyCount.Text = "عدد العملات:0";
            this.lblCurrencyCount.Click += new System.EventHandler(this.lblCurrencyCount_Click);
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToResizeRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Location = new System.Drawing.Point(12, 134);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.RowHeadersWidth = 51;
            this.dgvRates.RowTemplate.Height = 26;
            this.dgvRates.Size = new System.Drawing.Size(615, 259);
            this.dgvRates.TabIndex = 3;
            // 
            // btnImportJson
            // 
            this.btnImportJson.Location = new System.Drawing.Point(136, 81);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(121, 23);
            this.btnImportJson.TabIndex = 2;
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.UseVisualStyleBackColor = true;
            this.btnImportJson.Click += new System.EventHandler(this.btnImportJson_Click);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(526, 86);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(43, 17);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "التاريخ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(233, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 21);
            this.label5.TabIndex = 0;
            this.label5.Text = "أسعار العملات اليومية";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(390, 169);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(240, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(218, 125);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(413, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(354, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(277, 21);
            this.label2.TabIndex = 1;
            this.label2.Text = "مرحباً بك في نظام تحويل العملات";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(432, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "نظام تحويل العملات";
            // 
            // pnlConvert
            // 
            this.pnlConvert.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlConvert.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlConvert.Controls.Add(this.lblUnitRate);
            this.pnlConvert.Controls.Add(this.btnAddFav);
            this.pnlConvert.Controls.Add(this.btnCalculate);
            this.pnlConvert.Controls.Add(this.txtResult);
            this.pnlConvert.Controls.Add(this.lblResultTitle);
            this.pnlConvert.Controls.Add(this.cmbTo);
            this.pnlConvert.Controls.Add(this.lblTo);
            this.pnlConvert.Controls.Add(this.btnSwap);
            this.pnlConvert.Controls.Add(this.txtAmount);
            this.pnlConvert.Controls.Add(this.lblLatestDate);
            this.pnlConvert.Controls.Add(this.lblAmount);
            this.pnlConvert.Controls.Add(this.cmbFrom);
            this.pnlConvert.Controls.Add(this.lblFrom);
            this.pnlConvert.Controls.Add(this.lblConvertTitle);
            this.pnlConvert.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConvert.ForeColor = System.Drawing.Color.Linen;
            this.pnlConvert.Location = new System.Drawing.Point(180, 0);
            this.pnlConvert.Name = "pnlConvert";
            this.pnlConvert.Size = new System.Drawing.Size(642, 453);
            this.pnlConvert.TabIndex = 6;
            // 
            // lblUnitRate
            // 
            this.lblUnitRate.AutoSize = true;
            this.lblUnitRate.BackColor = System.Drawing.Color.BurlyWood;
            this.lblUnitRate.Location = new System.Drawing.Point(369, 374);
            this.lblUnitRate.Name = "lblUnitRate";
            this.lblUnitRate.Size = new System.Drawing.Size(140, 17);
            this.lblUnitRate.TabIndex = 13;
            this.lblUnitRate.Text = "1 USD = 1.0000 USD";
            // 
            // btnAddFav
            // 
            this.btnAddFav.BackColor = System.Drawing.Color.DarkBlue;
            this.btnAddFav.Location = new System.Drawing.Point(467, 317);
            this.btnAddFav.Name = "btnAddFav";
            this.btnAddFav.Size = new System.Drawing.Size(112, 30);
            this.btnAddFav.TabIndex = 12;
            this.btnAddFav.Text = "إضافة للمفضلة";
            this.btnAddFav.UseVisualStyleBackColor = false;
            this.btnAddFav.Click += new System.EventHandler(this.btnAddFav_Click);
            // 
            // btnCalculate
            // 
            this.btnCalculate.BackColor = System.Drawing.Color.DarkBlue;
            this.btnCalculate.Location = new System.Drawing.Point(308, 317);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(83, 31);
            this.btnCalculate.TabIndex = 11;
            this.btnCalculate.Text = "التحويل";
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(369, 277);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(121, 24);
            this.txtResult.TabIndex = 10;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultTitle.ForeColor = System.Drawing.Color.Black;
            this.lblResultTitle.Location = new System.Drawing.Point(496, 277);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(135, 21);
            this.lblResultTitle.TabIndex = 9;
            this.lblResultTitle.Text = "المبلغ بعد التحويل";
            // 
            // cmbTo
            // 
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(369, 240);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(121, 24);
            this.cmbTo.TabIndex = 8;
            this.cmbTo.SelectedIndexChanged += new System.EventHandler(this.cmbTo_SelectedIndexChanged);
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.Black;
            this.lblTo.Location = new System.Drawing.Point(491, 239);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(77, 21);
            this.lblTo.TabIndex = 7;
            this.lblTo.Text = "إلى عملة";
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.DarkBlue;
            this.btnSwap.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSwap.Location = new System.Drawing.Point(369, 175);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(197, 49);
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(369, 145);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(121, 24);
            this.txtAmount.TabIndex = 5;
            this.txtAmount.Text = "100";
            this.txtAmount.TextChanged += new System.EventHandler(this.txtAmount_TextChanged);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.Black;
            this.lblAmount.Location = new System.Drawing.Point(518, 146);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(51, 21);
            this.lblAmount.TabIndex = 4;
            this.lblAmount.Text = "المبلغ";
            this.lblAmount.Click += new System.EventHandler(this.lblAmount_Click);
            // 
            // cmbFrom
            // 
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(369, 104);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(121, 24);
            this.cmbFrom.TabIndex = 3;
            this.cmbFrom.SelectedIndexChanged += new System.EventHandler(this.cmbFrom_SelectedIndexChanged);
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFrom.ForeColor = System.Drawing.Color.Black;
            this.lblFrom.Location = new System.Drawing.Point(496, 104);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(73, 21);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "من عملة";
            this.lblFrom.Click += new System.EventHandler(this.lblFrom_Click);
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLatestDate.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblLatestDate.Location = new System.Drawing.Point(342, 59);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new System.Drawing.Size(144, 21);
            this.lblLatestDate.TabIndex = 1;
            this.lblLatestDate.Text = "أحدث تاريخ للأسعار";
            this.lblLatestDate.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblConvertTitle
            // 
            this.lblConvertTitle.AutoSize = true;
            this.lblConvertTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConvertTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblConvertTitle.Location = new System.Drawing.Point(496, 26);
            this.lblConvertTitle.Name = "lblConvertTitle";
            this.lblConvertTitle.Size = new System.Drawing.Size(124, 21);
            this.lblConvertTitle.TabIndex = 0;
            this.lblConvertTitle.Text = "تحويل العملات";
            // 
            // pnlFavorites
            // 
            this.pnlFavorites.Controls.Add(this.lblFavHint);
            this.pnlFavorites.Controls.Add(this.dgvFavorites);
            this.pnlFavorites.Controls.Add(this.btnDeleteFav);
            this.pnlFavorites.Controls.Add(this.btnUsePair);
            this.pnlFavorites.Controls.Add(this.lblFavTitle);
            this.pnlFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFavorites.Location = new System.Drawing.Point(180, 0);
            this.pnlFavorites.Name = "pnlFavorites";
            this.pnlFavorites.Size = new System.Drawing.Size(642, 453);
            this.pnlFavorites.TabIndex = 14;
            // 
            // lblFavHint
            // 
            this.lblFavHint.AutoSize = true;
            this.lblFavHint.BackColor = System.Drawing.Color.CornflowerBlue;
            this.lblFavHint.Location = new System.Drawing.Point(313, 384);
            this.lblFavHint.Name = "lblFavHint";
            this.lblFavHint.Size = new System.Drawing.Size(254, 17);
            this.lblFavHint.TabIndex = 4;
            this.lblFavHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblFavHint.Click += new System.EventHandler(this.lblFavHint_Click);
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFavFrom,
            this.colFavTo});
            this.dgvFavorites.Location = new System.Drawing.Point(117, 134);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowHeadersWidth = 51;
            this.dgvFavorites.RowTemplate.Height = 26;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(449, 237);
            this.dgvFavorites.TabIndex = 3;
            this.dgvFavorites.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellContentClick);
            // 
            // colFavFrom
            // 
            this.colFavFrom.HeaderText = "من عملة";
            this.colFavFrom.MinimumWidth = 6;
            this.colFavFrom.Name = "colFavFrom";
            this.colFavFrom.ReadOnly = true;
            // 
            // colFavTo
            // 
            this.colFavTo.HeaderText = "إلى عملة";
            this.colFavTo.MinimumWidth = 6;
            this.colFavTo.Name = "colFavTo";
            this.colFavTo.ReadOnly = true;
            // 
            // btnDeleteFav
            // 
            this.btnDeleteFav.BackColor = System.Drawing.Color.DarkBlue;
            this.btnDeleteFav.Location = new System.Drawing.Point(216, 67);
            this.btnDeleteFav.Name = "btnDeleteFav";
            this.btnDeleteFav.Size = new System.Drawing.Size(120, 36);
            this.btnDeleteFav.TabIndex = 2;
            this.btnDeleteFav.Text = "حذف المحدد";
            this.btnDeleteFav.UseVisualStyleBackColor = false;
            this.btnDeleteFav.Click += new System.EventHandler(this.btnDeleteFav_Click);
            // 
            // btnUsePair
            // 
            this.btnUsePair.BackColor = System.Drawing.Color.DarkBlue;
            this.btnUsePair.Location = new System.Drawing.Point(369, 67);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new System.Drawing.Size(137, 35);
            this.btnUsePair.TabIndex = 1;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.UseVisualStyleBackColor = false;
            this.btnUsePair.Click += new System.EventHandler(this.btnUsePair_Click);
            // 
            // lblFavTitle
            // 
            this.lblFavTitle.AutoSize = true;
            this.lblFavTitle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFavTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblFavTitle.Location = new System.Drawing.Point(274, 20);
            this.lblFavTitle.Name = "lblFavTitle";
            this.lblFavTitle.Size = new System.Drawing.Size(157, 21);
            this.lblFavTitle.TabIndex = 0;
            this.lblFavTitle.Text = "التحويلات المفضلة";
            // 
            // pnlHistory
            // 
            this.pnlHistory.Controls.Add(this.cmbHistoryCurrency);
            this.pnlHistory.Controls.Add(this.lblAvgRate);
            this.pnlHistory.Controls.Add(this.lblMaxRate);
            this.pnlHistory.Controls.Add(this.lblMinRate);
            this.pnlHistory.Controls.Add(this.lblDaysCount);
            this.pnlHistory.Controls.Add(this.pnlChart);
            this.pnlHistory.Controls.Add(this.btnShowChart);
            this.pnlHistory.Controls.Add(this.label8);
            this.pnlHistory.Controls.Add(this.dtpToDate);
            this.pnlHistory.Controls.Add(this.dtpFromDate);
            this.pnlHistory.Controls.Add(this.labei6);
            this.pnlHistory.Controls.Add(this.label7);
            this.pnlHistory.Controls.Add(this.label6);
            this.pnlHistory.Location = new System.Drawing.Point(180, 0);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Size = new System.Drawing.Size(642, 453);
            this.pnlHistory.TabIndex = 5;
            this.pnlHistory.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHistory_Paint);
            // 
            // cmbHistoryCurrency
            // 
            this.cmbHistoryCurrency.FormattingEnabled = true;
            this.cmbHistoryCurrency.Location = new System.Drawing.Point(51, 43);
            this.cmbHistoryCurrency.Name = "cmbHistoryCurrency";
            this.cmbHistoryCurrency.Size = new System.Drawing.Size(121, 24);
            this.cmbHistoryCurrency.TabIndex = 13;
            // 
            // lblAvgRate
            // 
            this.lblAvgRate.AutoSize = true;
            this.lblAvgRate.Location = new System.Drawing.Point(200, 412);
            this.lblAvgRate.Name = "lblAvgRate";
            this.lblAvgRate.Size = new System.Drawing.Size(76, 17);
            this.lblAvgRate.TabIndex = 12;
            this.lblAvgRate.Text = "المتوسط: 0";
            // 
            // lblMaxRate
            // 
            this.lblMaxRate.AutoSize = true;
            this.lblMaxRate.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblMaxRate.Location = new System.Drawing.Point(310, 412);
            this.lblMaxRate.Name = "lblMaxRate";
            this.lblMaxRate.Size = new System.Drawing.Size(55, 17);
            this.lblMaxRate.TabIndex = 11;
            this.lblMaxRate.Text = "أعلى: 0";
            // 
            // lblMinRate
            // 
            this.lblMinRate.AutoSize = true;
            this.lblMinRate.Location = new System.Drawing.Point(445, 412);
            this.lblMinRate.Name = "lblMinRate";
            this.lblMinRate.Size = new System.Drawing.Size(53, 17);
            this.lblMinRate.TabIndex = 10;
            this.lblMinRate.Text = "أدنى: 0";
            // 
            // lblDaysCount
            // 
            this.lblDaysCount.AutoSize = true;
            this.lblDaysCount.Location = new System.Drawing.Point(561, 412);
            this.lblDaysCount.Name = "lblDaysCount";
            this.lblDaysCount.Size = new System.Drawing.Size(80, 17);
            this.lblDaysCount.TabIndex = 9;
            this.lblDaysCount.Text = "عدد الأيام: 0";
            // 
            // pnlChart
            // 
            this.pnlChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChart.Location = new System.Drawing.Point(71, 149);
            this.pnlChart.Name = "pnlChart";
            this.pnlChart.Size = new System.Drawing.Size(510, 244);
            this.pnlChart.TabIndex = 8;
            this.pnlChart.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChart_Paint);
            // 
            // btnShowChart
            // 
            this.btnShowChart.BackColor = System.Drawing.Color.DarkBlue;
            this.btnShowChart.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnShowChart.Location = new System.Drawing.Point(37, 90);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new System.Drawing.Size(182, 40);
            this.btnShowChart.TabIndex = 7;
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.UseVisualStyleBackColor = false;
            this.btnShowChart.Click += new System.EventHandler(this.btnShowChart_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(547, 113);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(60, 17);
            this.label8.TabIndex = 6;
            this.label8.Text = "إلى تاريخ";
            // 
            // dtpToDate
            // 
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(408, 108);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(127, 24);
            this.dtpToDate.TabIndex = 5;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(408, 67);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(127, 24);
            this.dtpFromDate.TabIndex = 4;
            // 
            // labei6
            // 
            this.labei6.AutoSize = true;
            this.labei6.Location = new System.Drawing.Point(550, 67);
            this.labei6.Name = "labei6";
            this.labei6.Size = new System.Drawing.Size(57, 17);
            this.labei6.TabIndex = 3;
            this.labei6.Text = "من تاريخ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(178, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 17);
            this.label7.TabIndex = 1;
            this.label7.Text = "العملة";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(381, 20);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(250, 21);
            this.label6.TabIndex = 0;
            this.label6.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 453);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.pnlFavorites);
            this.Controls.Add(this.pnlConvert);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "Form2";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Converter Application";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form2_FormClosing);
            this.Load += new System.EventHandler(this.Form2_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            this.pnlRates.ResumeLayout(false);
            this.pnlRates.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.pnlConvert.ResumeLayout(false);
            this.pnlConvert.PerformLayout();
            this.pnlFavorites.ResumeLayout(false);
            this.pnlFavorites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.Label lblCurrencyCount;
        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.Panel pnlConvert;
        private System.Windows.Forms.Label lblLatestDate;
        private System.Windows.Forms.Label lblConvertTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Button btnAddFav;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Label lblUnitRate;
        private System.Windows.Forms.Panel pnlFavorites;
        private System.Windows.Forms.Label lblFavTitle;
        private System.Windows.Forms.Button btnDeleteFav;
        private System.Windows.Forms.Button btnUsePair;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFavFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFavTo;
        private System.Windows.Forms.Label lblFavHint;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.Label labei6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnShowChart;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpFromDate;
        private System.Windows.Forms.Label lblAvgRate;
        private System.Windows.Forms.Label lblMaxRate;
        private System.Windows.Forms.Label lblMinRate;
        private System.Windows.Forms.Label lblDaysCount;
        private System.Windows.Forms.Panel pnlChart;
        private System.Windows.Forms.ComboBox cmbHistoryCurrency;
    }
}