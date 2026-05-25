namespace WAuto
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			// UTAMA
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();

			// --- BAGIAN KIRI (KONTROL) ---
			this.grpKoneksi = new System.Windows.Forms.GroupBox();
			this.btnLoginUtama = new System.Windows.Forms.Button();
			this.lblStatusUtama = new System.Windows.Forms.Label();
			this.btnLoginPartner = new System.Windows.Forms.Button();
			this.lblStatusPartner = new System.Windows.Forms.Label();
			this.labelBrowser = new System.Windows.Forms.Label();
			this.cmbBrowserMode = new System.Windows.Forms.ComboBox();
			this.labelMode = new System.Windows.Forms.Label();
			this.cmbMode = new System.Windows.Forms.ComboBox();

			this.grpInput = new System.Windows.Forms.GroupBox();
			this.txtFilePath = new System.Windows.Forms.TextBox();
			this.btnBrowse = new System.Windows.Forms.Button();
			this.txtImgPath = new System.Windows.Forms.TextBox();
			this.btnImgBrowse = new System.Windows.Forms.Button();

			this.grpWarming = new System.Windows.Forms.GroupBox();
			this.label4 = new System.Windows.Forms.Label();
			this.txtNomorUtama = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.txtNomorPartner = new System.Windows.Forms.TextBox();

			this.lblPesan = new System.Windows.Forms.Label();
			this.txtPesan = new System.Windows.Forms.TextBox();

			// --- TOMBOL FORMAT BARU (Diinisialisasi disini) ---
			this.btnFormatPesan = new System.Windows.Forms.Button();

			this.grpSettings = new System.Windows.Forms.GroupBox();
			this.labelDelay = new System.Windows.Forms.Label();
			this.numDelay = new System.Windows.Forms.NumericUpDown();
			this.labelSampai = new System.Windows.Forms.Label();
			this.numDelayMax = new System.Windows.Forms.NumericUpDown();
			this.labelLimit = new System.Windows.Forms.Label();
			this.numLimit = new System.Windows.Forms.NumericUpDown();
			this.lblKetLimit = new System.Windows.Forms.Label();

			this.btnStart = new System.Windows.Forms.Button();
			this.btnStop = new System.Windows.Forms.Button();

			// --- BAGIAN KANAN (MONITOR) ---
			this.dgvData = new System.Windows.Forms.DataGridView();
			this.lstLog = new System.Windows.Forms.ListBox();
			this.lblMonitor = new System.Windows.Forms.Label();

			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.grpKoneksi.SuspendLayout();
			this.grpInput.SuspendLayout();
			this.grpWarming.SuspendLayout();
			this.grpSettings.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numDelay)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numDelayMax)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.numLimit)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
			this.SuspendLayout();

			// ==========================================
			// SPLIT CONTAINER
			// ==========================================
			this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.Location = new System.Drawing.Point(5, 5);
			this.splitContainer1.Name = "splitContainer1";
			this.splitContainer1.Size = new System.Drawing.Size(790, 500);
			this.splitContainer1.SplitterDistance = 360;
			this.splitContainer1.TabIndex = 0;

			// 1. GROUP KONEKSI
			this.grpKoneksi.Text = "Koneksi & Mode Operasi";
			this.grpKoneksi.Location = new System.Drawing.Point(5, 5);
			this.grpKoneksi.Size = new System.Drawing.Size(350, 90);

			this.btnLoginUtama.Text = "Login WA1"; this.btnLoginUtama.Location = new System.Drawing.Point(10, 22); this.btnLoginUtama.Size = new System.Drawing.Size(80, 25); this.btnLoginUtama.Click += new System.EventHandler(this.btnLoginUtama_Click);
			this.lblStatusUtama.Text = "OFF"; this.lblStatusUtama.Location = new System.Drawing.Point(95, 27); this.lblStatusUtama.AutoSize = true; this.lblStatusUtama.ForeColor = System.Drawing.Color.Red;

			this.btnLoginPartner.Text = "Login WA2"; this.btnLoginPartner.Location = new System.Drawing.Point(10, 52); this.btnLoginPartner.Size = new System.Drawing.Size(80, 25); this.btnLoginPartner.Click += new System.EventHandler(this.btnLoginPartner_Click);
			this.lblStatusPartner.Text = "OFF"; this.lblStatusPartner.Location = new System.Drawing.Point(95, 57); this.lblStatusPartner.AutoSize = true; this.lblStatusPartner.ForeColor = System.Drawing.Color.Red;

			this.labelBrowser.Text = "Browser:"; this.labelBrowser.Location = new System.Drawing.Point(140, 20); this.labelBrowser.AutoSize = true;
			this.cmbBrowserMode.Location = new System.Drawing.Point(220, 18); this.cmbBrowserMode.Size = new System.Drawing.Size(120, 23);
			this.cmbBrowserMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbBrowserMode.Items.AddRange(new object[] { "Browser", "No Browser" });
			this.cmbBrowserMode.SelectedIndex = 0;
			this.cmbBrowserMode.SelectedIndexChanged += new System.EventHandler(this.cmbBrowserMode_SelectedIndexChanged);

			this.labelMode.Text = "Pilih Fitur:"; this.labelMode.Location = new System.Drawing.Point(140, 50); this.labelMode.AutoSize = true;
			this.cmbMode.Location = new System.Drawing.Point(220, 48); this.cmbMode.Size = new System.Drawing.Size(120, 23);
			this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cmbMode.Items.AddRange(new object[] { "1. Ulang Tahun", "2. Tagihan", "3. Broadcast", "4. Warming Up" });
			this.cmbMode.SelectedIndex = 2;
			this.cmbMode.SelectedIndexChanged += new System.EventHandler(this.cmbMode_SelectedIndexChanged);

			this.grpKoneksi.Controls.Add(this.btnLoginUtama); this.grpKoneksi.Controls.Add(this.lblStatusUtama);
			this.grpKoneksi.Controls.Add(this.btnLoginPartner); this.grpKoneksi.Controls.Add(this.lblStatusPartner);
			this.grpKoneksi.Controls.Add(this.labelBrowser); this.grpKoneksi.Controls.Add(this.cmbBrowserMode);
			this.grpKoneksi.Controls.Add(this.labelMode); this.grpKoneksi.Controls.Add(this.cmbMode);

			// 2. INPUT EXCEL
			this.grpInput.Text = "Input Data Excel";
			this.grpInput.Location = new System.Drawing.Point(5, 100);
			this.grpInput.Size = new System.Drawing.Size(350, 85);

			this.txtFilePath.PlaceholderText = "File Excel (.xlsx)"; this.txtFilePath.Location = new System.Drawing.Point(10, 22); this.txtFilePath.Size = new System.Drawing.Size(250, 23);
			this.btnBrowse.Text = "Cari"; this.btnBrowse.Location = new System.Drawing.Point(265, 21); this.btnBrowse.Size = new System.Drawing.Size(75, 25); this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
			this.txtImgPath.PlaceholderText = "Gambar (Wajib Mode Browser)"; this.txtImgPath.Location = new System.Drawing.Point(10, 52); this.txtImgPath.Size = new System.Drawing.Size(250, 23);
			this.btnImgBrowse.Text = "Gambar"; this.btnImgBrowse.Location = new System.Drawing.Point(265, 51); this.btnImgBrowse.Size = new System.Drawing.Size(75, 25); this.btnImgBrowse.Click += new System.EventHandler(this.btnImgBrowse_Click);

			this.grpInput.Controls.Add(this.txtFilePath); this.grpInput.Controls.Add(this.btnBrowse);
			this.grpInput.Controls.Add(this.txtImgPath); this.grpInput.Controls.Add(this.btnImgBrowse);

			// 3. INPUT WARMING
			this.grpWarming.Text = "Target Nomor Warming";
			this.grpWarming.Location = new System.Drawing.Point(5, 100);
			this.grpWarming.Size = new System.Drawing.Size(350, 85);
			this.grpWarming.Visible = false;

			this.label4.Text = "WA 1:"; this.label4.Location = new System.Drawing.Point(10, 25); this.label4.AutoSize = true;
			this.txtNomorUtama.Location = new System.Drawing.Point(70, 22); this.txtNomorUtama.Size = new System.Drawing.Size(260, 23);
			this.label1.Text = "WA 2:"; this.label1.Location = new System.Drawing.Point(10, 55); this.label1.AutoSize = true;
			this.txtNomorPartner.Location = new System.Drawing.Point(70, 52); this.txtNomorPartner.Size = new System.Drawing.Size(260, 23);

			this.grpWarming.Controls.Add(this.label4); this.grpWarming.Controls.Add(this.txtNomorUtama);
			this.grpWarming.Controls.Add(this.label1); this.grpWarming.Controls.Add(this.txtNomorPartner);

			// 4. PESAN & FORMAT BARU
			this.lblPesan.Text = "Isi Pesan / Template:"; this.lblPesan.Location = new System.Drawing.Point(5, 195); this.lblPesan.AutoSize = true;
			this.txtPesan.Location = new System.Drawing.Point(5, 215); this.txtPesan.Multiline = true; this.txtPesan.Size = new System.Drawing.Size(350, 90); this.txtPesan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

			// --- SETTING TOMBOL FORMAT PESAN (INTEGRATED) ---
			this.btnFormatPesan.Text = "⚙ Format Pesan Custom";
			this.btnFormatPesan.Location = new System.Drawing.Point(5, 310);
			this.btnFormatPesan.Size = new System.Drawing.Size(230, 25);
			this.btnFormatPesan.BackColor = System.Drawing.Color.LightSlateGray;
			this.btnFormatPesan.ForeColor = System.Drawing.Color.White;
			this.btnFormatPesan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnFormatPesan.Click += new System.EventHandler(this.btnFormatPesan_Click);

			// --- 2. TOMBOL RESET DEFAULT (KANAN - BARU) ---
			this.btnResetConfig = new System.Windows.Forms.Button();
			this.btnResetConfig.Text = "⟲ Reset Default";
			// Posisi X = 5 + 230 + 10 (spasi) = 245
			this.btnResetConfig.Location = new System.Drawing.Point(245, 310);
			this.btnResetConfig.Size = new System.Drawing.Size(110, 25);
			this.btnResetConfig.BackColor = System.Drawing.Color.Salmon; // Warna merah muda (hati-hati)
			this.btnResetConfig.ForeColor = System.Drawing.Color.White;
			this.btnResetConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnResetConfig.Click += new System.EventHandler(this.btnResetConfig_Click);


			// 5. SETTINGS (SUDAH DIGESER KE BAWAH)
			this.grpSettings.Text = "Setting";
			this.grpSettings.Location = new System.Drawing.Point(5, 340); // Y: 340
			this.grpSettings.Size = new System.Drawing.Size(350, 60);

			this.labelDelay.Text = "Jeda (dtk):"; this.labelDelay.Location = new System.Drawing.Point(10, 25); this.labelDelay.AutoSize = true;
			this.numDelay.Location = new System.Drawing.Point(85, 23); this.numDelay.Value = 5; this.numDelay.Size = new System.Drawing.Size(35, 23);
			this.labelSampai.Text = "-"; this.labelSampai.Location = new System.Drawing.Point(125, 25); this.labelSampai.AutoSize = true;
			this.numDelayMax.Location = new System.Drawing.Point(140, 23); this.numDelayMax.Value = 10; this.numDelayMax.Size = new System.Drawing.Size(35, 23);
			this.labelLimit.Text = "Stop @:"; this.labelLimit.Location = new System.Drawing.Point(200, 25); this.labelLimit.AutoSize = true;
			this.numLimit.Location = new System.Drawing.Point(250, 23); this.numLimit.Value = 0; this.numLimit.Size = new System.Drawing.Size(40, 23);
			this.lblKetLimit.Text = "(0= ∞)"; this.lblKetLimit.Location = new System.Drawing.Point(295, 25); this.lblKetLimit.AutoSize = true;

			this.grpSettings.Controls.Add(this.labelDelay); this.grpSettings.Controls.Add(this.numDelay);
			this.grpSettings.Controls.Add(this.labelSampai); this.grpSettings.Controls.Add(this.numDelayMax);
			this.grpSettings.Controls.Add(this.labelLimit); this.grpSettings.Controls.Add(this.numLimit);
			this.grpSettings.Controls.Add(this.lblKetLimit);

			// 6. ACTION START/STOP (SUDAH DIGESER KE BAWAH)
			this.btnStart.Text = "MULAI"; this.btnStart.BackColor = System.Drawing.Color.MediumSeaGreen; this.btnStart.ForeColor = System.Drawing.Color.White; this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnStart.Location = new System.Drawing.Point(5, 410); 
			this.btnStart.Size = new System.Drawing.Size(240, 45);
			this.btnStart.Click += new System.EventHandler(this.btnStart_Click);

			this.btnStop.Text = "STOP"; this.btnStop.BackColor = System.Drawing.Color.IndianRed; this.btnStop.ForeColor = System.Drawing.Color.White; this.btnStop.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
			this.btnStop.Location = new System.Drawing.Point(250, 410);
			this.btnStop.Size = new System.Drawing.Size(105, 45);
			this.btnStop.Click += new System.EventHandler(this.btnStop_Click);

			// ADD TO PANEL 1 (URUTAN PENTING)
			this.splitContainer1.Panel1.Controls.Add(this.grpKoneksi);
			this.splitContainer1.Panel1.Controls.Add(this.grpInput);
			this.splitContainer1.Panel1.Controls.Add(this.grpWarming);
			this.splitContainer1.Panel1.Controls.Add(this.lblPesan);
			this.splitContainer1.Panel1.Controls.Add(this.txtPesan);
			this.splitContainer1.Panel1.Controls.Add(this.btnFormatPesan);
			this.splitContainer1.Panel1.Controls.Add(this.btnResetConfig);
			this.splitContainer1.Panel1.Controls.Add(this.grpSettings);
			this.splitContainer1.Panel1.Controls.Add(this.btnStart);
			this.splitContainer1.Panel1.Controls.Add(this.btnStop);

			// KANAN
			this.lblMonitor.Text = "Monitor Data & Status Realtime"; this.lblMonitor.Location = new System.Drawing.Point(5, 5); this.lblMonitor.AutoSize = true; this.lblMonitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
			this.dgvData.Location = new System.Drawing.Point(5, 30);
			this.dgvData.Size = new System.Drawing.Size(420, 290);
			this.dgvData.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.lstLog.Location = new System.Drawing.Point(5, 330);
			this.lstLog.Size = new System.Drawing.Size(420, 150);
			this.lstLog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));

			this.splitContainer1.Panel2.Controls.Add(this.lblMonitor);
			this.splitContainer1.Panel2.Controls.Add(this.dgvData);
			this.splitContainer1.Panel2.Controls.Add(this.lstLog);

			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 500);
			this.Controls.Add(this.splitContainer1);
			this.Name = "Form1";
			this.Text = "WAuto v.1.0";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

			this.splitContainer1.Panel1.ResumeLayout(false); this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false); this.splitContainer1.Panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
			this.splitContainer1.ResumeLayout(false);
			this.grpKoneksi.ResumeLayout(false); this.grpKoneksi.PerformLayout();
			this.grpInput.ResumeLayout(false); this.grpInput.PerformLayout();
			this.grpWarming.ResumeLayout(false); this.grpWarming.PerformLayout();
			this.grpSettings.ResumeLayout(false); this.grpSettings.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.numDelay)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numDelayMax)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.numLimit)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
			this.ResumeLayout(false);
		}

		#endregion

		// Variabel UI
		private System.Windows.Forms.SplitContainer splitContainer1;
		private System.Windows.Forms.GroupBox grpKoneksi;
		private System.Windows.Forms.Button btnLoginUtama, btnLoginPartner;
		private System.Windows.Forms.Label lblStatusUtama, lblStatusPartner;
		private System.Windows.Forms.Label labelMode;
		private System.Windows.Forms.ComboBox cmbMode;
		private System.Windows.Forms.Label labelBrowser;
		private System.Windows.Forms.ComboBox cmbBrowserMode;
		private System.Windows.Forms.GroupBox grpInput;
		private System.Windows.Forms.GroupBox grpWarming;
		private System.Windows.Forms.TextBox txtFilePath, txtImgPath;
		private System.Windows.Forms.Button btnBrowse, btnImgBrowse;
		private System.Windows.Forms.TextBox txtNomorUtama, txtNomorPartner;
		private System.Windows.Forms.Label label4, label1;
		private System.Windows.Forms.Label lblPesan;
		private System.Windows.Forms.TextBox txtPesan;
		private System.Windows.Forms.Button btnFormatPesan;
		private System.Windows.Forms.Button btnResetConfig;
		private System.Windows.Forms.GroupBox grpSettings;
		private System.Windows.Forms.NumericUpDown numDelay, numDelayMax, numLimit;
		private System.Windows.Forms.Label labelDelay, labelSampai, labelLimit, lblKetLimit;
		private System.Windows.Forms.Button btnStart, btnStop;
		private System.Windows.Forms.Label lblMonitor;
		private System.Windows.Forms.DataGridView dgvData;
		private System.Windows.Forms.ListBox lstLog;
	}
}