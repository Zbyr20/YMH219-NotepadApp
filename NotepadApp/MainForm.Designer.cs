namespace NotepadApp
{
    partial class MainForm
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuSaveToDisk = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRestore = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSep2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuFormat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBold = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuItalic = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUnderline = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAutoSave = new System.Windows.Forms.ToolStripMenuItem();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.lstNotes = new System.Windows.Forms.ListBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.grpEditor = new System.Windows.Forms.GroupBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnBold = new System.Windows.Forms.Button();
            this.btnItalic = new System.Windows.Forms.Button();
            this.btnUnderline = new System.Windows.Forms.Button();
            this.lblDirty = new System.Windows.Forms.Label();
            this.rtbContent = new System.Windows.Forms.RichTextBox();
            this.lblDates = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnRevert = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblFile = new System.Windows.Forms.ToolStripStatusLabel();
            this.exportDialog = new System.Windows.Forms.SaveFileDialog();
            this.backupSaveDialog = new System.Windows.Forms.SaveFileDialog();
            this.backupOpenDialog = new System.Windows.Forms.OpenFileDialog();
            this.menuStrip.SuspendLayout();
            this.grpList.SuspendLayout();
            this.grpEditor.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip
            //
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuFile,
            this.mnuFormat,
            this.mnuSettings});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(960, 24);
            this.menuStrip.TabIndex = 0;
            //
            // mnuFile
            //
            this.mnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNew,
            this.mnuSave,
            this.mnuDelete,
            this.mnuExport,
            this.mnuSep1,
            this.mnuSaveToDisk,
            this.mnuBackup,
            this.mnuRestore,
            this.mnuOpenFolder,
            this.mnuSep2,
            this.mnuExit});
            this.mnuFile.Name = "mnuFile";
            this.mnuFile.Size = new System.Drawing.Size(51, 20);
            this.mnuFile.Text = "&Dosya";
            //
            // mnuNew
            //
            this.mnuNew.Name = "mnuNew";
            this.mnuNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuNew.Size = new System.Drawing.Size(290, 22);
            this.mnuNew.Text = "Yeni Not";
            this.mnuNew.Click += new System.EventHandler(this.BtnNew_Click);
            //
            // mnuSave
            //
            this.mnuSave.Name = "mnuSave";
            this.mnuSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mnuSave.Size = new System.Drawing.Size(290, 22);
            this.mnuSave.Text = "Notu Kaydet";
            this.mnuSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // mnuDelete
            //
            this.mnuDelete.Name = "mnuDelete";
            this.mnuDelete.Size = new System.Drawing.Size(290, 22);
            this.mnuDelete.Text = "Notu Sil";
            this.mnuDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            //
            // mnuExport
            //
            this.mnuExport.Name = "mnuExport";
            this.mnuExport.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.mnuExport.Size = new System.Drawing.Size(290, 22);
            this.mnuExport.Text = "Notu .txt Olarak Dışa Aktar...";
            this.mnuExport.Click += new System.EventHandler(this.BtnExport_Click);
            //
            // mnuSep1
            //
            this.mnuSep1.Name = "mnuSep1";
            this.mnuSep1.Size = new System.Drawing.Size(287, 6);
            //
            // mnuSaveToDisk
            //
            this.mnuSaveToDisk.Name = "mnuSaveToDisk";
            this.mnuSaveToDisk.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift)
            | System.Windows.Forms.Keys.S)));
            this.mnuSaveToDisk.Size = new System.Drawing.Size(290, 22);
            this.mnuSaveToDisk.Text = "Tüm Notları Diske Kaydet";
            this.mnuSaveToDisk.Click += new System.EventHandler(this.MnuSaveToDisk_Click);
            //
            // mnuBackup
            //
            this.mnuBackup.Name = "mnuBackup";
            this.mnuBackup.Size = new System.Drawing.Size(290, 22);
            this.mnuBackup.Text = "Yedek Al (JSON)...";
            this.mnuBackup.Click += new System.EventHandler(this.MnuBackup_Click);
            //
            // mnuRestore
            //
            this.mnuRestore.Name = "mnuRestore";
            this.mnuRestore.Size = new System.Drawing.Size(290, 22);
            this.mnuRestore.Text = "Yedekten Yükle (JSON)...";
            this.mnuRestore.Click += new System.EventHandler(this.MnuRestore_Click);
            //
            // mnuOpenFolder
            //
            this.mnuOpenFolder.Name = "mnuOpenFolder";
            this.mnuOpenFolder.Size = new System.Drawing.Size(290, 22);
            this.mnuOpenFolder.Text = "Kayıt Klasörünü Aç";
            this.mnuOpenFolder.Click += new System.EventHandler(this.MnuOpenFolder_Click);
            //
            // mnuSep2
            //
            this.mnuSep2.Name = "mnuSep2";
            this.mnuSep2.Size = new System.Drawing.Size(287, 6);
            //
            // mnuExit
            //
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Size = new System.Drawing.Size(290, 22);
            this.mnuExit.Text = "Çıkış";
            this.mnuExit.Click += new System.EventHandler(this.MnuExit_Click);
            //
            // mnuFormat
            //
            this.mnuFormat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBold,
            this.mnuItalic,
            this.mnuUnderline});
            this.mnuFormat.Name = "mnuFormat";
            this.mnuFormat.Size = new System.Drawing.Size(55, 20);
            this.mnuFormat.Text = "&Biçim";
            //
            // mnuBold
            //
            this.mnuBold.Name = "mnuBold";
            this.mnuBold.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuBold.Size = new System.Drawing.Size(200, 22);
            this.mnuBold.Text = "Kalın";
            this.mnuBold.Click += new System.EventHandler(this.BtnBold_Click);
            //
            // mnuItalic
            //
            this.mnuItalic.Name = "mnuItalic";
            this.mnuItalic.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
            this.mnuItalic.Size = new System.Drawing.Size(200, 22);
            this.mnuItalic.Text = "İtalik";
            this.mnuItalic.Click += new System.EventHandler(this.BtnItalic_Click);
            //
            // mnuUnderline
            //
            this.mnuUnderline.Name = "mnuUnderline";
            this.mnuUnderline.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.mnuUnderline.Size = new System.Drawing.Size(200, 22);
            this.mnuUnderline.Text = "Altı Çizili";
            this.mnuUnderline.Click += new System.EventHandler(this.BtnUnderline_Click);
            //
            // mnuSettings
            //
            this.mnuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAutoSave});
            this.mnuSettings.Name = "mnuSettings";
            this.mnuSettings.Size = new System.Drawing.Size(62, 20);
            this.mnuSettings.Text = "&Ayarlar";
            //
            // mnuAutoSave
            //
            this.mnuAutoSave.Checked = true;
            this.mnuAutoSave.CheckOnClick = true;
            this.mnuAutoSave.CheckState = System.Windows.Forms.CheckState.Checked;
            this.mnuAutoSave.Name = "mnuAutoSave";
            this.mnuAutoSave.Size = new System.Drawing.Size(280, 22);
            this.mnuAutoSave.Text = "Her işlemden sonra otomatik kaydet";
            this.mnuAutoSave.Click += new System.EventHandler(this.MnuAutoSave_Click);
            //
            // grpList
            //
            this.grpList.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpList.Controls.Add(this.txtSearch);
            this.grpList.Controls.Add(this.cmbFilter);
            this.grpList.Controls.Add(this.lstNotes);
            this.grpList.Controls.Add(this.lblCount);
            this.grpList.Controls.Add(this.btnNew);
            this.grpList.Controls.Add(this.btnDelete);
            this.grpList.Location = new System.Drawing.Point(12, 32);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(310, 548);
            this.grpList.TabIndex = 1;
            this.grpList.TabStop = false;
            this.grpList.Text = "Notlar";
            //
            // txtSearch
            //
            this.txtSearch.Location = new System.Drawing.Point(10, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "🔍 Başlık, içerik veya kategoride ara...";
            this.txtSearch.Size = new System.Drawing.Size(290, 23);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearch_TextChanged);
            //
            // cmbFilter
            //
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.Location = new System.Drawing.Point(10, 52);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(290, 23);
            this.cmbFilter.TabIndex = 1;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.CmbFilter_SelectedIndexChanged);
            //
            // lstNotes
            //
            this.lstNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstNotes.HorizontalScrollbar = true;
            this.lstNotes.IntegralHeight = false;
            this.lstNotes.ItemHeight = 15;
            this.lstNotes.Location = new System.Drawing.Point(10, 82);
            this.lstNotes.Name = "lstNotes";
            this.lstNotes.Size = new System.Drawing.Size(290, 390);
            this.lstNotes.TabIndex = 2;
            this.lstNotes.SelectedIndexChanged += new System.EventHandler(this.LstNotes_SelectedIndexChanged);
            //
            // lblCount
            //
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCount.ForeColor = System.Drawing.Color.DimGray;
            this.lblCount.Location = new System.Drawing.Point(10, 476);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(290, 18);
            this.lblCount.TabIndex = 3;
            this.lblCount.Text = "0 not";
            //
            // btnNew
            //
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNew.Location = new System.Drawing.Point(10, 502);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(140, 34);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "+ Yeni Not";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.BtnNew_Click);
            //
            // btnDelete
            //
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDelete.Location = new System.Drawing.Point(160, 502);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(140, 34);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "🗑 Sil";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            //
            // grpEditor
            //
            this.grpEditor.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEditor.Controls.Add(this.lblTitle);
            this.grpEditor.Controls.Add(this.txtTitle);
            this.grpEditor.Controls.Add(this.lblCategory);
            this.grpEditor.Controls.Add(this.cmbCategory);
            this.grpEditor.Controls.Add(this.btnBold);
            this.grpEditor.Controls.Add(this.btnItalic);
            this.grpEditor.Controls.Add(this.btnUnderline);
            this.grpEditor.Controls.Add(this.lblDirty);
            this.grpEditor.Controls.Add(this.rtbContent);
            this.grpEditor.Controls.Add(this.lblDates);
            this.grpEditor.Controls.Add(this.btnSave);
            this.grpEditor.Controls.Add(this.btnRevert);
            this.grpEditor.Controls.Add(this.btnExport);
            this.grpEditor.Location = new System.Drawing.Point(334, 32);
            this.grpEditor.Name = "grpEditor";
            this.grpEditor.Size = new System.Drawing.Size(614, 548);
            this.grpEditor.TabIndex = 2;
            this.grpEditor.TabStop = false;
            this.grpEditor.Text = "Düzenleyici";
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(12, 26);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(40, 15);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Başlık:";
            //
            // txtTitle
            //
            this.txtTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtTitle.Location = new System.Drawing.Point(80, 21);
            this.txtTitle.MaxLength = 100;
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(522, 27);
            this.txtTitle.TabIndex = 1;
            this.txtTitle.TextChanged += new System.EventHandler(this.Editor_Changed);
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(12, 61);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(55, 15);
            this.lblCategory.TabIndex = 2;
            this.lblCategory.Text = "Kategori:";
            //
            // cmbCategory
            //
            this.cmbCategory.Location = new System.Drawing.Point(80, 58);
            this.cmbCategory.MaxLength = 40;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(200, 23);
            this.cmbCategory.TabIndex = 3;
            this.cmbCategory.TextChanged += new System.EventHandler(this.Editor_Changed);
            //
            // btnBold
            //
            this.btnBold.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBold.Location = new System.Drawing.Point(300, 56);
            this.btnBold.Name = "btnBold";
            this.btnBold.Size = new System.Drawing.Size(32, 27);
            this.btnBold.TabIndex = 4;
            this.btnBold.TabStop = false;
            this.btnBold.Text = "K";
            this.btnBold.UseVisualStyleBackColor = true;
            this.btnBold.Click += new System.EventHandler(this.BtnBold_Click);
            //
            // btnItalic
            //
            this.btnItalic.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.btnItalic.Location = new System.Drawing.Point(336, 56);
            this.btnItalic.Name = "btnItalic";
            this.btnItalic.Size = new System.Drawing.Size(32, 27);
            this.btnItalic.TabIndex = 5;
            this.btnItalic.TabStop = false;
            this.btnItalic.Text = "İ";
            this.btnItalic.UseVisualStyleBackColor = true;
            this.btnItalic.Click += new System.EventHandler(this.BtnItalic_Click);
            //
            // btnUnderline
            //
            this.btnUnderline.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Underline);
            this.btnUnderline.Location = new System.Drawing.Point(372, 56);
            this.btnUnderline.Name = "btnUnderline";
            this.btnUnderline.Size = new System.Drawing.Size(32, 27);
            this.btnUnderline.TabIndex = 6;
            this.btnUnderline.TabStop = false;
            this.btnUnderline.Text = "A";
            this.btnUnderline.UseVisualStyleBackColor = true;
            this.btnUnderline.Click += new System.EventHandler(this.BtnUnderline_Click);
            //
            // lblDirty
            //
            this.lblDirty.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDirty.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblDirty.Location = new System.Drawing.Point(412, 61);
            this.lblDirty.Name = "lblDirty";
            this.lblDirty.Size = new System.Drawing.Size(190, 18);
            this.lblDirty.TabIndex = 7;
            this.lblDirty.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rtbContent
            //
            this.rtbContent.AcceptsTab = true;
            this.rtbContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbContent.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbContent.Location = new System.Drawing.Point(12, 92);
            this.rtbContent.Name = "rtbContent";
            this.rtbContent.Size = new System.Drawing.Size(590, 376);
            this.rtbContent.TabIndex = 8;
            this.rtbContent.Text = "";
            this.rtbContent.TextChanged += new System.EventHandler(this.Editor_Changed);
            //
            // lblDates
            //
            this.lblDates.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDates.ForeColor = System.Drawing.Color.DimGray;
            this.lblDates.Location = new System.Drawing.Point(12, 476);
            this.lblDates.Name = "lblDates";
            this.lblDates.Size = new System.Drawing.Size(590, 18);
            this.lblDates.TabIndex = 9;
            this.lblDates.Text = "Oluşturma: -     Son düzenleme: -";
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.Location = new System.Drawing.Point(12, 502);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 34);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "💾 Kaydet (Ctrl+S)";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            //
            // btnRevert
            //
            this.btnRevert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRevert.Location = new System.Drawing.Point(170, 502);
            this.btnRevert.Name = "btnRevert";
            this.btnRevert.Size = new System.Drawing.Size(150, 34);
            this.btnRevert.TabIndex = 11;
            this.btnRevert.Text = "↶ Değişiklikleri Geri Al";
            this.btnRevert.UseVisualStyleBackColor = true;
            this.btnRevert.Click += new System.EventHandler(this.BtnRevert_Click);
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Location = new System.Drawing.Point(432, 502);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(170, 34);
            this.btnExport.TabIndex = 12;
            this.btnExport.Text = "📄 .txt Olarak Dışa Aktar";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblFile});
            this.statusStrip.Location = new System.Drawing.Point(0, 588);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(960, 22);
            this.statusStrip.TabIndex = 3;
            //
            // lblStatus
            //
            this.lblStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 17);
            this.lblStatus.Text = "Hazır";
            //
            // lblFile
            //
            this.lblFile.ForeColor = System.Drawing.Color.DimGray;
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(40, 17);
            this.lblFile.Text = "Dosya:";
            //
            // exportDialog
            //
            this.exportDialog.DefaultExt = "txt";
            this.exportDialog.Filter = "Metin dosyası (*.txt)|*.txt";
            this.exportDialog.Title = "Notu düz metin olarak dışa aktar";
            //
            // backupSaveDialog
            //
            this.backupSaveDialog.DefaultExt = "json";
            this.backupSaveDialog.Filter = "JSON dosyası (*.json)|*.json";
            this.backupSaveDialog.Title = "Tüm notları yedekle";
            //
            // backupOpenDialog
            //
            this.backupOpenDialog.Filter = "JSON dosyası (*.json)|*.json";
            this.backupOpenDialog.Title = "Yedek dosyasını seçin";
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 610);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.grpEditor);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 Not Defteri";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            this.grpEditor.ResumeLayout(false);
            this.grpEditor.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnuFile;
        private System.Windows.Forms.ToolStripMenuItem mnuNew;
        private System.Windows.Forms.ToolStripMenuItem mnuSave;
        private System.Windows.Forms.ToolStripMenuItem mnuDelete;
        private System.Windows.Forms.ToolStripMenuItem mnuExport;
        private System.Windows.Forms.ToolStripSeparator mnuSep1;
        private System.Windows.Forms.ToolStripMenuItem mnuSaveToDisk;
        private System.Windows.Forms.ToolStripMenuItem mnuBackup;
        private System.Windows.Forms.ToolStripMenuItem mnuRestore;
        private System.Windows.Forms.ToolStripMenuItem mnuOpenFolder;
        private System.Windows.Forms.ToolStripSeparator mnuSep2;
        private System.Windows.Forms.ToolStripMenuItem mnuExit;
        private System.Windows.Forms.ToolStripMenuItem mnuFormat;
        private System.Windows.Forms.ToolStripMenuItem mnuBold;
        private System.Windows.Forms.ToolStripMenuItem mnuItalic;
        private System.Windows.Forms.ToolStripMenuItem mnuUnderline;
        private System.Windows.Forms.ToolStripMenuItem mnuSettings;
        private System.Windows.Forms.ToolStripMenuItem mnuAutoSave;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.ListBox lstNotes;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpEditor;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnBold;
        private System.Windows.Forms.Button btnItalic;
        private System.Windows.Forms.Button btnUnderline;
        private System.Windows.Forms.Label lblDirty;
        private System.Windows.Forms.RichTextBox rtbContent;
        private System.Windows.Forms.Label lblDates;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnRevert;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblFile;
        private System.Windows.Forms.SaveFileDialog exportDialog;
        private System.Windows.Forms.SaveFileDialog backupSaveDialog;
        private System.Windows.Forms.OpenFileDialog backupOpenDialog;
    }
}
