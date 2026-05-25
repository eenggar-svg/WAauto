	using ExcelDataReader;
	using Microsoft.Playwright;
	using System.Data;
	using System.Text.RegularExpressions;

	namespace WAuto
	{
		public partial class Form1 : Form
		{
			private IPlaywright? _playwright;
			private IBrowserContext? _contextUtama;
			private IBrowserContext? _contextPartner;
			private IPage? _pageUtama;
			private IPage? _pagePartner;

			private Form? _qrForm;
			private PictureBox? _qrBox;

			private bool _stopProcess = false;
			private int _prevModeIndex = -1;
			private bool _sedangReset = false;

			public Form1()
			{
				InitializeComponent();
				System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

				LoadConfig();
				UpdateUIState();

				// EVENT SAVE OTOMATIS SAAT KELUAR APLIKASI
				this.FormClosing += new FormClosingEventHandler(Form1_FormClosing);

				// --- PERBAIKAN DI SINI (LOGIKA REM TANGAN) ---

				// 1. Event Save Template Pesan (Paling Kritis)
				// Kita ubah agar dia mengecek "Apakah sedang Reset?" sebelum menyimpan.
				txtPesan.TextChanged += (s, e) =>
				{
					// JIKA TIDAK SEDANG RESET -> SIMPAN
					// JIKA SEDANG RESET -> DIAM SAJA (JANGAN SIMPAN)
					if (_sedangReset == false)
					{
						SimpanTemplateSaatIni(cmbMode.SelectedIndex);
					}
				};

				// 2. Event Save Nomor HP (Opsional, biasanya aman dibiarkan standar)
				txtNomorUtama.TextChanged += (s, e) =>
				{
					if (!_sedangReset) Properties.Settings.Default.NoUtama = txtNomorUtama.Text;
				};

				txtNomorPartner.TextChanged += (s, e) =>
				{
					if (!_sedangReset) Properties.Settings.Default.NoPartner = txtNomorPartner.Text;
				};
			}

			// Event saat tombol X ditekan
			private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
			{
				SaveConfigUtama();
			}

			// --- UI HELPER: UPDATE TAMPILAN SESUAI PILIHAN ---
			// --- LOGIC FITUR (ULTAH/TAGIHAN/DLL) ---
			// --- LOGIC FITUR (ULTAH/TAGIHAN/DLL) ---
			private void cmbMode_SelectedIndexChanged(object sender, EventArgs e)
			{
				int newMode = cmbMode.SelectedIndex;

				// 1. Simpan dulu template mode sebelumnya
				// PERBAIKAN: Tambahkan syarat "&& !_sedangReset"
				// Artinya: Jangan simpan kalau sedang proses Reset
				if (!_sedangReset && _prevModeIndex != -1 && _prevModeIndex != newMode)
				{
					SimpanTemplateSaatIni(_prevModeIndex);
					Properties.Settings.Default.Save();
				}

				// 2. Load template untuk mode baru
				UpdateTextTemplate(newMode);

				// 3. Update UI
				UpdateUIState();

				// 4. Update pelacak
				_prevModeIndex = newMode;
			}

			// --- LOGIC BARU: GANTI MODE BROWSER TANPA HILANG TEKS ---
			private async void cmbBrowserMode_SelectedIndexChanged(object sender, EventArgs e)
			{
				// 1. Simpan Konfigurasi Browser Terakhir
				Properties.Settings.Default.LastBrowser = cmbBrowserMode.SelectedIndex;
				Properties.Settings.Default.Save();

				// 2. Update Tampilan (Matikan/Hidupkan tombol Gambar)
				UpdateUIState();

				// 3. RESET BROWSER (PENTING!)
				// Ini memaksa bot untuk membuka ulang browser dengan settingan baru saat tombol START ditekan nanti.

				if (_contextUtama != null)
				{
					try { await _contextUtama.CloseAsync(); } catch { }
					_contextUtama = null;
					_pageUtama = null;
					lblStatusUtama.Text = "OFF"; lblStatusUtama.ForeColor = Color.Red;
				}

				if (_contextPartner != null)
				{
					try { await _contextPartner.CloseAsync(); } catch { }
					_contextPartner = null;
					_pagePartner = null;
					lblStatusPartner.Text = "OFF"; lblStatusPartner.ForeColor = Color.Red;
				}
			}

		// --- LOGIC GANTI TAMPILAN (UPDATE: STATISTIK WARMING) ---
		// --- LOGIC GANTI TAMPILAN (UPDATE: STATISTIK WARMING) ---
		private void UpdateUIState()
		{
			int mode = cmbMode.SelectedIndex;
			int browserMode = cmbBrowserMode.SelectedIndex;

			// 1. LOGIKA GAMBAR
			if (browserMode == 1)
			{
				txtImgPath.Enabled = false; txtImgPath.Text = ""; txtImgPath.PlaceholderText = "(Fitur Gambar Mati di Mode No Browser)";
				btnImgBrowse.Enabled = false; btnImgBrowse.BackColor = Color.LightGray;
			}
			else
			{
				txtImgPath.Enabled = true; txtImgPath.PlaceholderText = "Gambar (Wajib Mode Browser)";
				btnImgBrowse.Enabled = true; btnImgBrowse.BackColor = SystemColors.Control;
			}

			// 2. LOGIKA GRID & FITUR
			if (mode == 3) // === JIKA MODE WARMING UP ===
			{
				// UI Input
				grpInput.Visible = false; grpWarming.Visible = true;
				txtPesan.PlaceholderText = "Kalimat Warming (dipisah koma)...";
				btnStart.Text = "MULAI WARMING UP"; btnStart.BackColor = Color.Gold;

				btnLoginPartner.Enabled = true; btnLoginPartner.BackColor = SystemColors.Control;

				// --- RESET & SETUP GRID STATISTIK ---
				dgvData.DataSource = null;
				dgvData.Rows.Clear();
				dgvData.Columns.Clear(); // Hapus kolom sisa Excel/Mode lain

				// Buat 2 Kolom Saja
				dgvData.Columns.Add("Param", "Parameter");
				dgvData.Columns.Add("Val", "Nilai");

				dgvData.Columns[0].Width = 150;
				dgvData.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

				// Isi Data Awal (4 Baris Statis)
				dgvData.Rows.Add("Total Siklus", "0");
				dgvData.Rows.Add("Dikirim (Utama)", "0");
				dgvData.Rows.Add("Dibalas (Partner)", "0");
				dgvData.Rows.Add("Status", "Menunggu...");

				// Matikan sort biar baris gak acak-acakan
				foreach (DataGridViewColumn col in dgvData.Columns) col.SortMode = DataGridViewColumnSortMode.NotSortable;
			}
			else // === JIKA MODE EXCEL (1, 2, 3) ===
			{
				// UI Input
				grpInput.Visible = true; grpWarming.Visible = false;
				txtPesan.PlaceholderText = mode == 0 ? "Template Ultah ({Nama}, {Sapaan}, {Umur})..." :
										   mode == 1 ? "Template Tagihan ({Nama}, {TotalBayar})..." :
										   "Isi Pesan Broadcast...";
				btnStart.Text = "MULAI KIRIM"; btnStart.BackColor = Color.MediumSeaGreen;

				btnLoginPartner.Enabled = false; btnLoginPartner.BackColor = Color.LightGray;

				// --- BERSIHKAN GRID HANYA JIKA DARI BEKAS WARMING UP ---
				// Jika dari mode Ultah ke Tagihan, Grid TIDAK AKAN DIHAPUS.
				if (dgvData.Columns.Count > 0 && dgvData.Columns[0].Name == "Param")
				{
					dgvData.DataSource = null;
					dgvData.Rows.Clear();
					dgvData.Columns.Clear();
					txtFilePath.Text = "";
				}
			}
		}

		// --- HELPER: KUNCI / BUKA KUNCI TOMBOL (SAFETY LOCK) ---
		private void SetUIBusy(bool isBusy)
			{
				// Jika isBusy = true (Sedang Jalan) -> Enabled jadi false (Mati/Abu-abu)
				// Jika isBusy = false (Selesai/Idle) -> Enabled jadi true (Nyala Normal)

				bool isIdle = !isBusy;

				// 1. MATIKAN SEMUA CONTAINER (Otomatis isinya ikut mati)
				grpKoneksi.Enabled = isIdle; // Login, Dropdown Mode & Browser mati
				grpInput.Enabled = isIdle;   // Input Excel & Gambar mati
				grpWarming.Enabled = isIdle; // Input Nomor Warming mati
				grpSettings.Enabled = isIdle;// Setting Delay & Limit mati

				// 2. MATIKAN PESAN & TOMBOL START
				txtPesan.Enabled = isIdle;   // Jadi abu-abu & tidak bisa diketik
				btnStart.Enabled = isIdle;   // Tidak bisa diklik lagi

				// 3. TOMBOL STOP (Hanya nyala saat Busy)
				btnStop.Enabled = isBusy;

				// 4. VISUALISASI WARNA (Opsional biar keren)
				if (isBusy)
				{
					btnStart.BackColor = Color.Gray; // Jadi abu-abu
					btnStop.BackColor = Color.Red;   // Jadi Merah Terang (Tanda bahaya/stop)
					btnStop.Text = "STOP PROSES";
				}
				else
				{
					btnStart.BackColor = Color.MediumSeaGreen; // Balik Hijau
					btnStop.BackColor = Color.IndianRed;       // Balik Merah Kalem
					btnStop.Text = "STOP";

					// PENTING: Kembalikan logika enable/disable tombol spesifik
					// (Misal: Tombol Gambar harus tetap mati kalau mode No Browser)
					UpdateUIState();
				}
			}

			// --- CORE: INISIALISASI ---
			private async Task InitPlaywright()
			{
				if (_playwright != null) return;
				string browserPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "browsers");
				Environment.SetEnvironmentVariable("PLAYWRIGHT_BROWSERS_PATH", browserPath);
				_playwright = await Playwright.CreateAsync();
			}

			// --- POPUP QR ---
			private void TampilkanPopupQR(byte[] imageBytes)
			{
				if (InvokeRequired) { Invoke(new Action(() => TampilkanPopupQR(imageBytes))); return; }
				if (_qrForm == null || _qrForm.IsDisposed)
				{
					_qrForm = new Form();
					_qrForm.Text = "Scan QR Code (Mode No Browser)";
					_qrForm.Size = new Size(350, 400);
					_qrForm.StartPosition = FormStartPosition.CenterScreen;
					_qrForm.TopMost = true;
					_qrBox = new PictureBox();
					_qrBox.Dock = DockStyle.Fill;
					_qrBox.SizeMode = PictureBoxSizeMode.Zoom;
					_qrForm.Controls.Add(_qrBox);
					_qrForm.Show();
				}
				// Bitmap copies pixel data before stream is disposed
				using (var ms = new MemoryStream(imageBytes))
				{
					if (_qrBox != null) _qrBox.Image = new Bitmap(ms);
				}
			}

			private void TutupPopupQR()
			{
				if (InvokeRequired) { Invoke(new Action(() => TutupPopupQR())); return; }
				if (_qrForm != null && !_qrForm.IsDisposed)
				{
					_qrForm.Close();
					_qrForm = null;
				}
			}

			// --- BUKA BROWSER ---
			private async Task<IPage> BukaDanCekBrowser(string profil, bool isHeadless)
			{
				await InitPlaywright();
				string userDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "WA_Profiles", profil);
				Directory.CreateDirectory(userDir);

				var options = new BrowserTypeLaunchPersistentContextOptions
				{
					Headless = isHeadless,
					Channel = "chrome",
					Args = new[] { "--disable-gpu", "--no-sandbox" },
					ViewportSize = ViewportSize.NoViewport
				};

				IBrowserContext context;
				if (_playwright == null) await InitPlaywright();

				try { context = await _playwright!.Chromium.LaunchPersistentContextAsync(userDir, options); }
				catch { options.Channel = null; context = await _playwright!.Chromium.LaunchPersistentContextAsync(userDir, options); }

				IPage page = context.Pages.Count > 0 ? context.Pages[0] : await context.NewPageAsync();
				await page.GotoAsync("https://web.whatsapp.com");

				try
				{
					int maxWait = 20;
					for (int i = 0; i < maxWait; i++)
					{
						if (await page.Locator("#side").IsVisibleAsync())
						{
							TutupPopupQR();
							break;
						}
						if (isHeadless)
						{
							var qrCanvas = page.Locator("canvas[aria-label='Scan me!'], canvas");
							if (await qrCanvas.CountAsync() > 0 && await qrCanvas.First.IsVisibleAsync())
							{
								byte[] qrBytes = await qrCanvas.First.ScreenshotAsync();
								TampilkanPopupQR(qrBytes);
							}
						}
						await Task.Delay(3000);
						if (i == maxWait - 1) { TutupPopupQR(); throw new Exception("Waktu habis! Gagal Login."); }
					}
				}
				catch (Exception)
				{
					await context.CloseAsync();
					TutupPopupQR();
					throw;
				}

				if (profil == "Profil_Utama") _contextUtama = context;
				else _contextPartner = context;

				return page;
			}

			// --- TOMBOL LOGIN (UPDATED: BACA DARI DROPDOWN) ---
			private async void btnLoginUtama_Click(object sender, EventArgs e)
			{
				try
				{
					if (_contextUtama != null) { MessageBox.Show("Sudah terbuka!"); return; }
					bool isHeadless = cmbBrowserMode.SelectedIndex == 1; // 1 = No Browser
					_pageUtama = await BukaDanCekBrowser("Profil_Utama", isHeadless);
					lblStatusUtama.Text = "OPEN"; lblStatusUtama.ForeColor = Color.Green;
				}
				catch (Exception ex) { MessageBox.Show(ex.Message); }
			}

			private async void btnLoginPartner_Click(object sender, EventArgs e)
			{
				try
				{
					if (_contextPartner != null) { MessageBox.Show("Sudah terbuka!"); return; }
					bool isHeadless = cmbBrowserMode.SelectedIndex == 1;
					_pagePartner = await BukaDanCekBrowser("Profil_Partner", isHeadless);
					lblStatusPartner.Text = "OPEN"; lblStatusPartner.ForeColor = Color.Green;
				}
				catch (Exception ex) { MessageBox.Show(ex.Message); }
			}

		// --- IMPORT EXCEL (TAMBAH KOLOM STATUS) ---
		// --- IMPORT EXCEL (DENGAN PENANGANAN ERROR KEREN & SAPU BERSIH) ---
		private void btnBrowse_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Filter = "Excel Files|*.xlsx;*.xls";

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				try
				{
					using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
					{
						using (var reader = ExcelReaderFactory.CreateReader(stream))
						{
							var conf = new ExcelDataSetConfiguration
							{
								ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
							};

							DataSet ds = reader.AsDataSet(conf);
							DataTable dt = ds.Tables[0];

							if (!dt.Columns.Contains("Status"))
							{
								dt.Columns.Add("Status", typeof(string));
							}

							// --- PERBAIKAN: SAPU BERSIH SISA DATA LAMA ---
							dgvData.DataSource = null;
							dgvData.Rows.Clear();
							dgvData.Columns.Clear();

							// Masukkan data yang baru dan fresh
							dgvData.DataSource = dt;
							txtFilePath.Text = ofd.FileName;

							Log($"Berhasil memuat data: {dt.Rows.Count} baris.");
						}
					}
				}
				catch (IOException)
				{
					MessageBox.Show(
						"Gagal Membaca File Excel!\n\n" +
						"Sepertinya file ini SEDANG DIBUKA di Microsoft Excel.\n" +
						"Mohon TUTUP dulu file Excel-nya, lalu coba masukkan lagi.",
						"File Sedang Digunakan",
						MessageBoxButtons.OK,
						MessageBoxIcon.Warning);
				}
				catch (Exception ex)
				{
					MessageBox.Show(
						"Terjadi kesalahan saat membaca file:\n" + ex.Message,
						"Gagal Memuat",
						MessageBoxButtons.OK,
						MessageBoxIcon.Error);
				}
			}
		}
		private void btnImgBrowse_Click(object sender, EventArgs e) { OpenFileDialog ofd = new OpenFileDialog(); if (ofd.ShowDialog() == DialogResult.OK) txtImgPath.Text = ofd.FileName; }

			// --- START LOGIC UTAMA ---
			private async void btnStart_Click(object sender, EventArgs e)
			{
				// 1. CEK DULU SEBELUM KUNCI
				if (cmbMode.SelectedIndex != 3 && dgvData.DataSource == null)
				{
					MessageBox.Show("Data Excel Kosong! Masukkan file dulu.");
					return;
				}

				// 2. KUNCI UI
				SetUIBusy(true);

				try
				{
					bool isHeadless = cmbBrowserMode.SelectedIndex == 1;

					// --- AUTO RESTART UTAMA ---
					if (_pageUtama == null || _pageUtama.IsClosed)
					{
						Log("Browser Utama tertutup. Membuka otomatis...");
						_contextUtama = null;
						_pageUtama = await BukaDanCekBrowser("Profil_Utama", isHeadless);
						lblStatusUtama.Text = "OPEN"; lblStatusUtama.ForeColor = Color.Green;
						Log("Browser Utama SIAP.");
					}

					// --- AUTO RESTART PARTNER ---
					if (cmbMode.SelectedIndex == 3)
					{
						if (_pagePartner == null || _pagePartner.IsClosed)
						{
							Log("Browser Partner tertutup. Membuka otomatis...");
							_contextPartner = null;
							_pagePartner = await BukaDanCekBrowser("Profil_Partner", isHeadless);
							lblStatusPartner.Text = "OPEN"; lblStatusPartner.ForeColor = Color.Green;
						}
					}

					_stopProcess = false;
					int limit = (int)numLimit.Value;
					int counter = 0;
					Random rnd = new Random();
					int minMs = (int)numDelay.Value * 1000;
					int maxMs = (int)numDelayMax.Value * 1000;
					if (maxMs < minMs) maxMs = minMs;

					Log("=== MULAI ===");

					// ==========================================
					// MASUK LOOPING
					// ==========================================
					// MODE 4: WARMING UP
					if (cmbMode.SelectedIndex == 3)
					{
						string[] kalimats = txtPesan.Text.Split(',');

						dgvData.Rows[0].Cells[1].Value = "0";
						dgvData.Rows[1].Cells[1].Value = "0";
						dgvData.Rows[2].Cells[1].Value = "0";
						dgvData.Rows[3].Cells[1].Value = "Sedang Berjalan...";
						dgvData.Rows[3].Cells[1].Style.ForeColor = Color.Green;

						int msgUtamaCount = 0;
						int msgPartnerCount = 0;

						while (!_stopProcess)
						{
							if (limit > 0 && counter >= limit) { Log("Limit tercapai."); break; }

							string msg1 = kalimats[rnd.Next(kalimats.Length)];
							string msg2 = kalimats[rnd.Next(kalimats.Length)];

							// 1. KIRIM UTAMA -> PARTNER
							await KirimPesan(_pageUtama, txtNomorPartner.Text, msg1, "", isHeadless);
							msgUtamaCount++;
							dgvData.Rows[1].Cells[1].Value = msgUtamaCount.ToString();

							await Task.Delay(2000);
							if (_stopProcess) break;

							// 2. KIRIM PARTNER -> UTAMA
							await KirimPesan(_pagePartner, txtNomorUtama.Text, msg2, "", isHeadless);
							msgPartnerCount++;
							dgvData.Rows[2].Cells[1].Value = msgPartnerCount.ToString();

							counter++;
							dgvData.Rows[0].Cells[1].Value = counter.ToString();

							int currentDelay = rnd.Next(minMs, maxMs + 1);
							Log($"Siklus {counter} selesai. Jeda {currentDelay / 1000} det...");
							dgvData.Rows[3].Cells[1].Value = $"Jeda {currentDelay / 1000} detik...";

							await Task.Delay(currentDelay);
							dgvData.Rows[3].Cells[1].Value = "Sedang Berjalan...";
						}

						dgvData.Rows[3].Cells[1].Value = "Selesai / Berhenti.";
						dgvData.Rows[3].Cells[1].Style.ForeColor = Color.Red;
					}
					else // EXCEL LIST
					{
						DataTable dt = (DataTable)dgvData.DataSource;
						string template = txtPesan.Text;
						string img = txtImgPath.Text;

						// Load Custom Tags
						Dictionary<string, string> customMap = new Dictionary<string, string>();
						string rawTags = Properties.Settings.Default.CustomTags;
						if (!string.IsNullOrEmpty(rawTags))
						{
							foreach (string pair in rawTags.Split('|'))
							{
								var parts = pair.Split(':');
								if (parts.Length == 2) customMap[parts[1]] = parts[0];
							}
						}

						for (int i = 0; i < dt.Rows.Count; i++)
						{
							if (_stopProcess) { Log("Stop User."); break; }
							DataRow row = dt.Rows[i];

							// Gunakan Helper AmbilDataKolom untuk NoHP juga (biar aman kalau di excel tulisannya 'nohp')
							string noHP = AmbilDataKolom(dt, row, "NoHP");
							if (string.IsNullOrEmpty(noHP)) { noHP = AmbilDataKolom(dt, row, "No HP"); } // Coba variasi spasi

							if (string.IsNullOrEmpty(noHP)) { row["Status"] = "Skip"; continue; }

							row["Status"] = "Mengirim...";
							dgvData.InvalidateRow(i); Application.DoEvents();

							string finalMsg = template;

						// ==========================================================
						// 1. REPLACE DEFAULT (Bisa dipakai di SEMUA MODE)
						// ==========================================================

						// --- [BARU] LOGIKA SAPAAN UNIVERSAL ---
						// Cari dari kolom "Gender", "Jenis Kelamin", atau "JK"
						string valGender = AmbilDataKolom(dt, row, "Gender");
						if (valGender == "") valGender = AmbilDataKolom(dt, row, "JenisKelamin");
						if (valGender == "") valGender = AmbilDataKolom(dt, row, "JK");

						string sapaan = "Bapak/Ibu"; // Default jika kolom Excelnya kosong
						if (!string.IsNullOrEmpty(valGender))
						{
							string c = valGender.ToUpper().Trim();
							if (c == "L" || c == "M" || c == "PRIA" || c == "LAKI-LAKI") sapaan = "Bapak";
							else if (c == "P" || c == "F" || c == "WANITA" || c == "PEREMPUAN") sapaan = "Ibu";
						}
						finalMsg = GantiTag(finalMsg, "{Sapaan}", sapaan);

						// {Nama}
						string valNama = AmbilDataKolom(dt, row, "Nama");
						finalMsg = GantiTag(finalMsg, "{Nama}", valNama);

						// {Norek} 
						string valNorek = AmbilDataKolom(dt, row, "Norek");
						if (valNorek == "") valNorek = AmbilDataKolom(dt, row, "NoRek");
						if (valNorek == "") valNorek = AmbilDataKolom(dt, row, "Rekening");
						finalMsg = GantiTag(finalMsg, "{Norek}", valNorek);

						// {Tglp2p} 
						string valTgl = AmbilDataKolom(dt, row, "TglP2P");
						if (valTgl == "") valTgl = AmbilDataKolom(dt, row, "TglBayar");
						if (valTgl == "") valTgl = AmbilDataKolom(dt, row, "JatuhTempo");

						if (!string.IsNullOrEmpty(valTgl))
						{
							try { DateTime d = DateTime.Parse(valTgl); valTgl = d.ToString("dd MMMM yyyy"); }
							catch { }
						}
						finalMsg = GantiTag(finalMsg, "{TglP2P}", valTgl);

						// {namarm} & {nohprm}
						string valNamaRM = AmbilDataKolom(dt, row, "NamaRM");
						if (valNamaRM == "") valNamaRM = AmbilDataKolom(dt, row, "Mantri");
						finalMsg = GantiTag(finalMsg, "{namarm}", valNamaRM);

						string valNoHPRM = AmbilDataKolom(dt, row, "NOHPRM");
						if (valNoHPRM == "") valNoHPRM = AmbilDataKolom(dt, row, "ContactRM");
						finalMsg = GantiTag(finalMsg, "{nohprm}", valNoHPRM);


						// ==========================================================
						// B. LOGIKA SPESIFIK PER MODE
						// ==========================================================
						if (cmbMode.SelectedIndex == 0) // ULTAH
						{
							try
							{
								string tglStr = AmbilDataKolom(dt, row, "TglLahir");
								if (string.IsNullOrEmpty(tglStr)) { row["Status"] = "Skip Tgl"; dgvData.InvalidateRow(i); continue; }

								DateTime tgl = DateTime.Parse(tglStr);
								if (tgl.Day != DateTime.Now.Day || tgl.Month != DateTime.Now.Month)
								{ row["Status"] = "Skip (Bukan Ultah)"; dgvData.InvalidateRow(i); continue; }

								int umur = DateTime.Now.Year - tgl.Year;

								// LOGIKA SAPAAN SUDAH DIPINDAH KE ATAS, CUKUP GANTI UMUR SAJA DISINI
								finalMsg = GantiTag(finalMsg, "{Umur}", umur.ToString());
							}
							catch { row["Status"] = "Error Data"; dgvData.InvalidateRow(i); continue; }
						}
						else if (cmbMode.SelectedIndex == 1) // TAGIHAN
						{
							try
							{
								// Kumpulan Nominal Pinjaman
								double total = 0; double.TryParse(AmbilDataKolom(dt, row, "TotalBayar"), out total);
								finalMsg = GantiTag(finalMsg, "{TotalBayar}", total.ToString("N0"));

								double valPlafond = 0; double.TryParse(AmbilDataKolom(dt, row, "Plafond"), out valPlafond);
								finalMsg = GantiTag(finalMsg, "{Plafond}", valPlafond.ToString("N0"));

								double valOS = 0; double.TryParse(AmbilDataKolom(dt, row, "OS"), out valOS);
								finalMsg = GantiTag(finalMsg, "{OS}", valOS.ToString("N0"));

								double valPokok = 0; double.TryParse(AmbilDataKolom(dt, row, "Tgkpokok"), out valPokok);
								finalMsg = GantiTag(finalMsg, "{Tgkpokok}", valPokok.ToString("N0"));

								double valBunga = 0; double.TryParse(AmbilDataKolom(dt, row, "TgkBunga"), out valBunga);
								finalMsg = GantiTag(finalMsg, "{TgkBunga}", valBunga.ToString("N0"));

								double valPenalti = 0; double.TryParse(AmbilDataKolom(dt, row, "Tgkpenalti"), out valPenalti);
								finalMsg = GantiTag(finalMsg, "{Tgkpenalti}", valPenalti.ToString("N0"));
							}
							catch { }
						}

						// ==========================================================
						// 2. REPLACE CUSTOM DYNAMIC (Sihir Tambahan Anti Case-Sensitive)
						// ==========================================================
						foreach (var kvp in customMap)
							{
								string kodePanggilan = kvp.Key;   // Misal: {TuPok}
								string headerExcel = kvp.Value;   // Misal: TunggakanPokok

								// Ambil data pakai helper sakti (Header Excel besar/kecil tetap terbaca)
								string nilaiData = AmbilDataKolom(dt, row, headerExcel);

								// Ganti text pakai helper sakti (Kode {tupok}/{TUPOK} tetap terganti)
								finalMsg = GantiTag(finalMsg, kodePanggilan, nilaiData);
							}

							// 3. KIRIM PESAN
							string hasil = await KirimPesan(_pageUtama, noHP, finalMsg, img, isHeadless);
							row["Status"] = hasil;
							dgvData.InvalidateRow(i);

							counter++;
							int currentDelay = rnd.Next(minMs, maxMs + 1);
							Log($"Selesai ke-{counter}. Jeda {currentDelay / 1000} det...");
							await Task.Delay(currentDelay);
						}
					}

					Log("=== PROSES SELESAI ===");
				}
				catch (Exception ex)
				{
					Log("Error Fatal: " + ex.Message);
				}
				finally
				{
					SetUIBusy(false);
					_stopProcess = false;
				}
			}

			private void btnFormatPesan_Click(object sender, EventArgs e)
			{
				FormFormatPesan frm = new FormFormatPesan();
				frm.ShowDialog(); // Buka sebagai popup modal
			}

			private void btnResetConfig_Click(object sender, EventArgs e)
			{
				DialogResult tanya = MessageBox.Show(
					"Yakin Reset Default? Template pesan akan diganti baru.",
					"Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

				if (tanya == DialogResult.Yes)
				{
					// 1. TARIK REM TANGAN (Matikan Auto Save sementara)
					// Agar saat kita mengosongkan kotak, dia tidak menyimpan "kosong" ke memori
					_sedangReset = true;

					// 2. KOSONGKAN KOTAK PESAN DULU (VISUAL)
					// Sesuai permintaan Bapak, kita bersihkan dulu layarnya
					txtPesan.Text = "";
					txtPesan.Refresh(); // Paksa layar update biar kelihatan kosong

					// 3. RESET PROPERTI LAMA
					Properties.Settings.Default.Reset();

					// 4. TEMPEL TEMPLATE BARU KE PROPERTI (Hardcoded)

					// --- TAGIHAN (NEW) ---
					Properties.Settings.Default.TemplateTagihan =
@"Kepada Yth.
*{Sapaan} {Nama}*,
				
Berdasarkan catatan administratif Bank BRI Kredit Pinjaman {sapaan} terdapat kewajiban yang harus segera diselesaikan dengan rincian sebagai berikut : 

No. Rekening : {Norek}
Plafond : Rp. {Plafond}
Sisa Pinjaman : Rp. {OS}
Tunggakan pokok : Rp. {Tgkpokok}
Tunggakan bunga : Rp. {TgkBunga}
Tunggakan penalty : Rp. {Tgkpenalti}

*Total Tunggakan : Rp. {TotalBayar}*

Tanggal Jatuh Tempo Pembayaran {TglP2P}

Catatan  : Kewajiban tersebut diatas belum termasuk bunga, denda dan biaya lain yang akan timbul kemudian hari,

Kami himbau agar pembayaran dapat dilakukan tepat waktu, agar Riwayat BI Checking (SLIK) {Sapaan} tetap terjaga dengan baik 

Terima kasih apabila {Sapaan} telah melakukan pembayaran, harap abaikan pesan ini.
Jika terdapat pertanyaan dapat menghubungi Relationship Manager kami an. {namarm}, di no HP {nohprm}.

Salam
PT. Bank Rakyat Indonesia (Persero), Tbk. Berizin dan diawasi oleh Otoritas Jasa Keuangan";

					// --- ULTAH (NEW) ---
					Properties.Settings.Default.TemplateUltah = 
@"*Kepada Yth.*
*{Sapaan} {Nama}*,

*Selamat Ulang Tahun*, 
yang ke-{Umur}

Kami segenap manajemen dan staf Bank BRI KCP Pangkalan Brandan, mendoakan semoga {Sapaan} senantiasa diberikan kesehatan, kebahagiaan, dan kesuksesan yang terus mengalir.

Terima kasih atas kepercayaan {Sapaan} kepada kami selama ini. Merupakan kehormatan bagi kami untuk terus menjadi mitra dalam setiap pencapaian {Sapaan}.

Hormat Kami, 
*BRI KCP Pangkalan Brandan*
Jl. Thamrin No.74B, 
Kab. Langkat, Sumatera Utara
PT. Bank Rakyat Indonesia (Persero), Tbk. Berizin dan diawasi oleh Otoritas Jasa Keuangan";

					// --- LAINNYA ---
					Properties.Settings.Default.TemplateBroadcast = "Assalamualaikum, Selamat Pagi Bapak/Ibu Nasabah BRI yang terhormat. Mohon waktunya sebentar...";
					Properties.Settings.Default.TemplateWarming = "Pagi gimana kondisi pencairan kredit cabangmu hari ini, Masih agak lambat karena banyak nasabah tertahan aturan baru BPJS Kesehatan, Wah sama nih di sini juga banyak yang ngeluh ribet urus kepesertaan aktifnya, Niat pemerintah memang bagus buat mitigasi risiko kesehatan masyarakat bawah, Tapi eksekusinya di lapangan sering bikin SLA pencairan kita jadi molor panjang, Padahal target kuartal ini makin tinggi di tengah likuiditas yang makin ketat, Betul cost of fund kita naik terus gara-gara suku bunga acuan nggak turun-turun, Imbasnya ke net interest margin yang makin tergerus ya, Makanya saya fokus ke efisiensi operasional buat nekan biaya, Caranya gimana tuh, Saya lagi bikin script kecil pakai Power Query buat otomatisasi laporan harian, Wah menarik tuh biar tim nggak usah ribet hitung manual lagi kan, Tepat sekali karena fokus saya adalah kecepatan dan efisiensi proses aplikasinya, Estetika tampilan juga penting biar gampang dioperasikan sama anak-anak cabang, Setuju banget kalau kodenya ribet di belakang sih nggak masalah yang penting outputnya cepat, Nanti kalau scriptnya udah stabil saya share ke cabangmu juga ya, Boleh banget itu sangat membantu mumpung staf cabang banyak yang lagi cuti sakit, Emangnya pada sakit apa, Biasa musim pancaroba ditambah polusi udara lagi tinggi jadinya banyak yang kena ISPA, Wah bahaya juga ya kalau frontliner pada tumbang pelayanan bisa kacau, Itu makanya isu kesehatan masyarakat ini efek dominonya langsung ke ekonomi riil, Apalagi kalau nasabah mikro kita yang sakit pasti langsung macet cicilannya, Betul jaring pengaman sosial kayak BPJS itu krusial banget buat jaga daya beli, Sayangnya kebijakan fiskal pemerintah tahun ini kayaknya lebih fokus ke infrastruktur, Iya padahal sektor UMKM ini tulang punggung perputaran uang di daerah, Ngomong-ngomong soal politik kemarin ada wacana subsidi pupuk mau dikurangi lagi, Waduh nasabah sektor pertanian kita bisa teriak kalau harga pupuk naik lagi, Harus mulai mitigasi risiko dari sekarang tuh perketat analisa cash flow mereka, Nanti saya instruksikan tim analis buat lebih detail ngecek pengeluaran operasional petani, Kalau bisa bikin early warning system pakai data mutasi rekening mereka, Nah itu dia ide bagus bisa diintegrasikan sama script yang lagi kamu buat nggak, Bisa aja nanti saya tambahin logic buat deteksi penurunan saldo rata-rata yang drastis, Keren jadi kita bisa proaktif sebelum mereka beneran gagal bayar, Harus gitu sekarang kalau ngandelin cara manual terus kita bakal ketinggalan sama bank digital, Apalagi aplikasi bank digital sekarang UI/UX nya mulus banget bikin nasabah gampang pindah, Kita sebagai bank konvensional punya keunggulan di jaringan dan trust, Tinggal gimana kita modernisasi proses di belakang layar biar secepat mereka, Setuju banget makanya ngoprek kode program itu investasi jangka panjang buat karir kita juga, Iya selain jualan kita juga harus melek teknologi biar nggak digilas zaman, Oh ya denger-denger OJK mau ngerem restrukturisasi kredit tahun depan ya, Iya makanya pencadangan kita harus kuat kalau nggak laba bisa anjlok kena NPL, Ngeri juga ya dinamika ekonomi makro sekarang serba nggak pasti, Investor juga masih banyak yang wait and see nunggu kabinet baru jalan efektif, Efeknya perputaran uang seret dan orang lebih milih nyimpan duit di deposito, Makanya target DPK kita aman tapi target kreditnya yang ngos-ngosan, Yaudah kita maksimalkan nasabah eksisting aja tawarkan top up buat yang lancar, Betul strategi paling aman di tengah ketidakpastian politik dan ekonomi gini, Semangat terus bro kejar setoran bulan ini, Siap kamu juga semangat ngoprek scriptnya biar cepet kelar, Eh ngomong-ngomong kamu ngikutin berita perang dagang yang baru nggak, Ngikutin dikit katanya tarif impor bahan baku industri mau dinaikin lagi ya, Iya itu bikin pusing nasabah korporasi kita yang main di sektor manufaktur, Cost produksi mereka pasti bengkak dan ujung-ujungnya harga barang ke konsumen naik, Inflasi lagi inflasi lagi daya beli makin hancur dong, Siklusnya emang gitu makanya peran bank sentral krusial banget buat stabilin nilai tukar, Tapi kalau intervensi pasar terus cadangan devisa kita bisa tipis, Serba salah emang jadi pembuat kebijakan di situasi geopolitik panas gini, Makanya kita di level operasional cabang fokus aja jaga kualitas aset, Bener banget jangan sampai gara-gara ngejar target kita asal approve kredit, Validasi lapangan harga mati sekarang nggak bisa cuma percaya data di kertas, Makanya saya suruh mantri-mantri untuk lebih sering ngopi bareng nasabah, Pendekatan personal emang paling ampuh buat tau kondisi riil usaha mereka, Sambil diedukasi juga pelan-pelan soal pentingnya asuransi dan BPJS, Iya jangan sampai mereka baru sadar pas udah masuk rumah sakit dan tagihan membludak, Soalnya biaya kesehatan sekarang naiknya nggak masuk akal inflasi medis tinggi banget, RS juga banyak yang naikkan tarif rawat inap sepihak, Susah dikontrol sih industri kesehatan kita masih terlalu komersil, Beruntung kita di kantor masih dicover asuransi pegawai yang lumayan, Bersyukur banget makanya kerja harus makin produktif buat balas budi ke perusahaan, Yoi oh ya script buatanmu itu butuh spesifikasi PC khusus nggak buat jalannya, Nggak kok jalan di laptop standar kantor juga enteng karena saya optimasi algoritma processingnya, Wah emang beda kalau sistemnya dirancang buat kebutuhan lapangan yang serba cepat, Hahaha biasa aja cuma suka belajar logic pemrograman buat ngebantu kerjaan aja, Tapi efeknya masif loh buat ningkatin kecepatan layanan di front office, Harapannya sih gitu biar kita bisa fokus mikir strategi bukan abis waktu ngetik laporan, Setuju banget waktu adalah uang apalagi di dunia perbankan yang serba cepat, Sip deh saya balik ke dashboard dulu ya ada approval kredit yang harus dicek, Oke selamat bertugas jangan lupa ngopi biar fokus, Eh ngomong-ngomong sore nanti ada meeting zoom sama wilayah nggak, Ada bahas evaluasi performa kuartal satu dan proyeksi NPL, Berarti harus siapin data presentasi lagi nih, Tenang aja datanya udah saya tarik pakai script yang kemarin, Wah mantap beneran kepake ya ilmu ngopreknya, Jelas dong kan fokus saya efisiensi biar proses di aplikasi cepat, Kalau kodenya ribet nggak masalah yang penting pas diklik langsung keluar hasilnya, Betul estetika tampilan juga saya rapiin biar pimpinan enak bacanya, Btw anak-anak mantri di lapangan gimana progres akuisisi nasabah baru, Lumayan sih tapi cuaca lagi nggak menentu jadi mobilitas mereka agak terhambat, Apalagi daerah Pangkalan Brandan kan lumayan menantang medannya kalau lagi ujan, Iya nih genangan air sering bikin susah masuk ke pelosok, Harus ekstra hati-hati itu mantri kalau bawa motor dinas, Sudah saya ingatkan terus soal safety riding dan jaga kesehatan, Soalnya kalau mereka sakit kita juga yang pusing cari back up, Eh semalam market saham lumayan merah ya IHSG drop, Iya imbas sentimen global kayaknya pada taking profit, Kamu masih hold saham VKTR itu nggak, Masih dong trading plan saya kan jelas beli di area support, Rasio risk and reward-nya masih masuk akal buat di-hold jadi tenang aja, Keren nih jiwa bankernya dapet jiwa analis tradernya juga jalan, Hahaha lumayan buat kejar setoran tambahan dari capital gain, Asal jangan pakai uang panas aja mainnya, Oh pasti dong uang dingin semua lagian saya juga sering edukasi ke anak-anak soal investasi, Anakmu yang paling gede umur 13 tahun ya udah mulai diajarin investasi, Betul si Nauzan udah mulai tanya-tanya soal ginian kalau pas lihat saya buka chart, Bagus itu literasi keuangan sejak dini emang penting banget, Naufan yang umur 8 tahun juga sering ikutan dengerin walau belum terlalu paham, Namanya juga anak-anak yang penting mereka terbiasa dulu sama konsepnya, Apalagi zaman sekarang anak-anak gampang banget kena racun pinjol kalau nggak diedukasi, Makanya edukasi keluarga itu benteng pertama dari krisis ekonomi, Setuju banget weekend ini ada rencana kemana sama keluarga, Paling di rumah aja main game bareng anak-anak ngelepas penat, Main game apa tuh mobile apa PC, Dua-duanya sih kadang saya masih suka buka Clash of Clans buat santai, Wah legend tuh game masih aktif aja base-nya, Masih dong kadang saya jalani pakai Bluestack di PC juga biar layarnya gede, Hahaha dasar tech enthusiast ada aja idenya, Ya namanya juga suka ngoprek apalagi anak yang paling kecil umur 4 tahun suka liat visual gamenya, Asik banget tuh bonding time sama anak pakai teknologi, Eh balik ke soal kerjaan OJK katanya mau rilis aturan baru soal cyber security bank, Iya itu respon maraknya kasus peretasan di beberapa perusahaan besar belakangan ini, IT security kita di pusat sih harusnya udah mumpuni ya, Tapi tetap aja human error dari pegawai yang sering jadi celah masuknya, Makanya phising awareness harus terus disosialisasikan ke anak cabang, Jangan sembarangan klik file PDF atau link aneh di grup WA, Betul kemarin aja di grup ada bahas nasabah yang kena modus APK kurir paket, Saldo ludes ya kasihan banget kalau udah gitu kita nggak bisa cover, Susah memang kalau literasi digital masyarakat bawah masih minim, Pemerintah harusnya masukin kurikulum digital security ke program edukasi massal, Setuju biar nasabah kita nggak gampang dibobol maling online, Btw kamu ada rencana upgrade sistem dashboard mantri pakai bahasa C# nggak, Ada kepikiran sih pakai C# dan framework .NET biar lebih stabil, Soalnya kalau makin banyak baris data Power Query kadang agak ngos-ngosan, Betul C# lebih powerful buat handle database yang masif, Nanti saya coba pelajari lagi struktur kodenya kalau ada waktu luang sehabis urus cabang, Kalau butuh referensi ntar saya kirimin link tutorial langganan saya, Boleh banget bikin program kecil-kecilan gini lumayan ngasah otak terus, Sekaligus bikin kerjaan cabang makin gampang dan cepat prosesnya, Tepat sekali kecepatan itu kunci di era digital banking sekarang, Apalagi saingan kita bukan cuma sesama bank tapi juga fintech P2P lending, Mereka berani kasih approval dalam hitungan menit tanpa agunan, Itu dia tantangan terbesar kita karena kita terikat aturan mitigasi risiko yang ketat, Makanya analisa kredit pakai program buatanmu itu ngebantu banget motong waktu, Biar mantri kita bisa bersaing dari sisi kecepatan pencairan tanpa abai kehati-hatian, Eh tadi denger berita ada desas-desus reshuffle di kementerian ekonomi ya, Serius wah bisa ngaruh ke kebijakan suku bunga makro nggak ya, Biasanya sih ada gejolak sesaat di pasar merespon kepastian politik, Semoga aja regulasi yang baru pro ke pemulihan daya beli UMKM, Kalau daya beli warga naik otomatis kelancaran kredit mikro kita ikut aman, Semuanya memang saling terhubung makro ekonomi dan mikro perbankan, Itulah seninya jadi pemimpin cabang harus ngerti urusan makro sampai urusan ngoding aplikasi, Hahaha bener banget multi tasking kelas berat tiap hari, Makanya butuh istirahat cukup dan ngopi yang banyak biar otak nggak nge-hang, Ngopi di warkop depan cabang aja enak tuh sekalian nyari info dari warga, Betul pendekatan kultural gitu kadang lebih jujur ketimbang data di atas kertas, Warga lebih terbuka ngomongin kondisi bisnis riil mereka pas lagi ngopi santai, Yaudah bro ada nasabah komersial udah nunggu di ruangan nih, Siap layani dulu yang VVIP jangan lupa tawarin cross selling produk kita, Aman itu udah jadi insting banker, Sukses ya semoga target kredit dan CASA cabangmu bulan ini tembus, Amin kamu juga semangat terus ngoprek dan ngejar targetnya, Ditunggu update script terbarunya kalau udah fix ya, Siap nanti saya kirim file kodenya sekalian, Mari lanjut kerja keras kejar setoran";

					// 5. SIMPAN KE MEMORI FILE
					Properties.Settings.Default.Save();

					// 6. LOAD BALIK DARI MEMORI KE VARIABEL
					LoadConfig();

					// 7. TAMPILKAN KE LAYAR (Isi ulang kotak yang tadi kosong)
					UpdateTextTemplate(cmbMode.SelectedIndex);

					// 8. LEPAS REM TANGAN (Hidupkan Auto Save lagi)
					_sedangReset = false;

					MessageBox.Show("Selesai! Template sudah bersih dan diperbarui.", "Sukses");
				}
			}

			// --- CORE: KIRIM PESAN (RETURN STRING STATUS) ---
			private async Task<string> KirimPesan(IPage? page, string noHP, string pesan, string imagePath, bool isHeadless)
			{
				try
				{
					Log($"-> {noHP}...");
					if (page == null || page.IsClosed) { Log("Browser mati."); return "Browser Mati"; }

					// 1. FORMAT NOMOR
					string noBersih = Regex.Replace(noHP, "[^0-9]", "");
					if (noBersih.StartsWith("0")) noBersih = "62" + noBersih.Substring(1);
					else if (noBersih.StartsWith("8")) noBersih = "62" + noBersih;

					// =========================================================
					// 2. BUKA CHAT (VERSI UNIVERSAL: WA BISNIS & WA BIASA)
					// =========================================================
					try { await page.Locator("body").ClickAsync(); } catch { }

					// 1. Reset state WA barangkali ada obrolan yang masih terbuka
					await page.Keyboard.PressAsync("Escape");
					await page.Keyboard.PressAsync("Escape");
					await page.WaitForTimeoutAsync(500);

					// 2. Tembak langsung tombol New Chat berdasarkan data-icon
					var btnNewChat = page.Locator("span[data-icon='new-chat-outline']").First;
					try
					{
						await btnNewChat.WaitForAsync(new LocatorWaitForOptions { Timeout = 5000 });
						await btnNewChat.ClickAsync();
					}
					catch
					{
						Log("Peringatan: Tombol UI tertutup, menggunakan shortcut...");
						await page.Keyboard.PressAsync("Control+Alt+N");
					}

					// Wajib jeda agar laci pencarian selesai dirender oleh React
					await page.WaitForTimeoutAsync(1500);

					// 3. TARGET KOLOM PENCARIAN (GABUNGAN WA BIASA & BISNIS)
					// Playwright mencari <input> (WA Biasa) ATAU <div> (WA Bisnis)
					var searchBox = page.Locator("input[role='textbox'], div[contenteditable='true']").First;

					try
					{
						await searchBox.ClickAsync();
					}
					catch { }

					// 4. Bersihkan kolom
					await page.Keyboard.PressAsync("Control+A");
					await page.Keyboard.PressAsync("Backspace");

					// 5. Eksekusi Ketik Cepat
					await page.Keyboard.TypeAsync(noBersih, new KeyboardTypeOptions { Delay = 15 });
					await page.WaitForTimeoutAsync(1500); // Jeda loading server WA

					// --- 6. CEK VALIDASI NOMOR DISINI (UNIVERSAL ID & EN) ---
					var notFound = page.Locator("span:has-text('Tidak ada hasil'), span:has-text('No results')").First;
					if (await notFound.IsVisibleAsync())
					{
						Log("GAGAL: Nomor tidak terdaftar.");
						await page.Keyboard.PressAsync("Escape");
						await page.Keyboard.PressAsync("Escape");
						return "Nomor Salah ❌";
					}

					// --- 7. MASUK KE OBROLAN (ANTI NYANGKUT UNTUK WA BIASA) ---
					await searchBox.PressAsync("Enter");
					await page.WaitForTimeoutAsync(500);

					var mainHeader = page.Locator("#main header");
					if (!await mainHeader.IsVisibleAsync())
					{
						// Simulasi manusia memilih kontak (Solusi jitu WA Biasa)
						await page.Keyboard.PressAsync("ArrowDown");
						await page.Keyboard.PressAsync("Enter");
					}

					// Tunggu Chat Terbuka
					try
					{
						await mainHeader.WaitForAsync(new LocatorWaitForOptions { Timeout = 7000 });
					}
					catch
					{
						Log("TIMEOUT: Gagal membuka obrolan.");
						await page.Keyboard.PressAsync("Escape");
						await page.Keyboard.PressAsync("Escape");
						return "Timeout ⏳";
					}

					var chatBox = page.Locator("#main footer div[contenteditable='true'][role='textbox']").First;
					await chatBox.WaitForAsync();

					// 3. KIRIM GAMBAR
					if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
					{
						Log("Mengirim Gambar...");
						if (isHeadless)
						{
							var btnAttach = page.Locator("div[title='Lampirkan'], div[title='Attach'], span[data-icon='plus']").First;
							await btnAttach.ClickAsync();
							var inputFile = page.Locator("input[type='file']").First;
							await inputFile.SetInputFilesAsync(imagePath);
						}
						else
						{
							SetClipboardImage(imagePath);
							await page.WaitForTimeoutAsync(500);
							await chatBox.ClickAsync();
							await page.Keyboard.PressAsync("Control+V");
						}

						var sendBtnImg = page.Locator("span[data-icon='send']").Last;
						await sendBtnImg.WaitForAsync(new LocatorWaitForOptions { Timeout = 15000 });

						if (!string.IsNullOrEmpty(pesan))
						{
							var captionBox = page.Locator("div[contenteditable='true'][role='textbox']").Last;
							if (await captionBox.IsVisibleAsync()) { await captionBox.ClickAsync(); await page.Keyboard.TypeAsync(pesan); }
							await page.WaitForTimeoutAsync(500);
						}
						await sendBtnImg.ClickAsync();
						await page.WaitForTimeoutAsync(3000);
						Log("Gambar Terkirim.");
					}
					// 4. KIRIM TEKS
					else if (!string.IsNullOrEmpty(pesan))
					{
						await chatBox.ClickAsync();
						if (isHeadless) await chatBox.FillAsync(pesan);
						else
						{
							SetClipboardText(pesan);
							await page.WaitForTimeoutAsync(300);
							await page.Keyboard.PressAsync("Control+V");
						}
						await page.WaitForTimeoutAsync(500);
						await chatBox.PressAsync("Enter");
						Log("Teks Terkirim.");
					}

					return "Sukses ✅"; // RETURN SUKSES
				}
				catch (Exception ex)
				{
					Log("Err Kirim: " + ex.Message);
					return "Error: " + ex.Message; // RETURN ERROR SYSTEM
				}
			}

			// --- HELPER CLIPBOARD DENGAN RETRY (ANTI CRASH) ---

			private void SetClipboardText(string text)
			{
				Thread t = new Thread(() =>
				{
					// Coba 5 kali kesempatan
					for (int i = 0; i < 5; i++)
					{
						try
						{
							Clipboard.SetText(text);
							return; // Jika berhasil, langsung keluar (Sukses)
						}
						catch
						{
							// Jika gagal, tunggu 100 milidetik lalu coba lagi
							Thread.Sleep(100);
						}
					}

					// Jika sudah 5x masih gagal, baru munculkan notif (tapi jangan crash)
					MessageBox.Show("Gagal menyalin teks ke Clipboard. Komputer sedang sibuk.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				});
				t.SetApartmentState(ApartmentState.STA);
				t.Start();
				t.Join();
			}

			private void SetClipboardImage(string path)
			{
				Thread t = new Thread(() => {
					// Coba 5 kali kesempatan
					for (int i = 0; i < 5; i++)
					{
						try
						{
							var coll = new System.Collections.Specialized.StringCollection();
							coll.Add(path);
							Clipboard.SetFileDropList(coll);
							return; // Sukses
						}
						catch
						{
							Thread.Sleep(100); // Tunggu sebentar, coba lagi
						}
					}

					MessageBox.Show("Gagal menyalin Gambar. Komputer sedang sibuk.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
				});
				t.SetApartmentState(ApartmentState.STA);
				t.Start();
				t.Join();
			}

			private void btnStop_Click(object sender, EventArgs e) => _stopProcess = true;

			private void Log(string pesan)
			{
				if (InvokeRequired) { Invoke(new Action(() => Log(pesan))); return; }
				lstLog.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {pesan}");
			}
			// --- LOGIKA PENYIMPANAN OTOMATIS ---

			private void LoadConfig()
			{
				// 1. SET DEFAULT TEXT JIKA KOSONG (Tulisan Standar)
				if (string.IsNullOrEmpty(Properties.Settings.Default.TemplateUltah))
				{
					Properties.Settings.Default.TemplateUltah = 
@"*Kepada Yth.*
*{Sapaan} {Nama}*,

*Selamat Ulang Tahun*, 
yang ke-{Umur}

Kami segenap manajemen dan staf Bank BRI KCP Pangkalan Brandan, mendoakan semoga {Sapaan} senantiasa diberikan kesehatan, kebahagiaan, dan kesuksesan yang terus mengalir.

Terima kasih atas kepercayaan {Sapaan} kepada kami selama ini. Merupakan kehormatan bagi kami untuk terus menjadi mitra dalam setiap pencapaian {Sapaan}.

Hormat Kami, 
*BRI KCP Pangkalan Brandan*
Jl. Thamrin No.74B, 
Kab. Langkat, Sumatera Utara
PT. Bank Rakyat Indonesia (Persero), Tbk. Berizin dan diawasi oleh Otoritas Jasa Keuangan";
				}
				if (string.IsNullOrEmpty(Properties.Settings.Default.TemplateTagihan))
				{
					// PENTING: Pakai tanda @ di depan, dan tulis seperti surat biasa (tanpa tanda +)
					Properties.Settings.Default.TemplateTagihan =
@"Kepada Yth.
*{Sapaan} {Nama}*,
				
Berdasarkan catatan administratif Bank BRI Kredit Pinjaman {sapaan} terdapat kewajiban yang harus segera diselesaikan dengan rincian sebagai berikut : 

No. Rekening : {Norek}
Plafond : Rp. {Plafond}
Sisa Pinjaman : Rp. {OS}
Tunggakan pokok : Rp. {Tgkpokok}
Tunggakan bunga : Rp. {TgkBunga}
Tunggakan penalty : Rp. {Tgkpenalti}

*Total Tunggakan : Rp. {TotalBayar}*

Tanggal Jatuh Tempo Pembayaran {TglP2P}

Catatan  : Kewajiban tersebut diatas belum termasuk bunga, denda dan biaya lain yang akan timbul kemudian hari,

Kami himbau agar pembayaran dapat dilakukan tepat waktu, agar Riwayat BI Checking (SLIK) {Sapaan} tetap terjaga dengan baik 

Terima kasih apabila {Sapaan} telah melakukan pembayaran, harap abaikan pesan ini.
Jika terdapat pertanyaan dapat menghubungi Relationship Manager kami an. {namarm}, di no HP {nohprm}.

Salam
PT. Bank Rakyat Indonesia (Persero), Tbk. Berizin dan diawasi oleh Otoritas Jasa Keuangan";

			}
			if (string.IsNullOrEmpty(Properties.Settings.Default.TemplateBroadcast))
				{
					// Default Broadcast (Bisa diubah user nanti)
					Properties.Settings.Default.TemplateBroadcast = "Assalamualaikum, Selamat Pagi Bapak/Ibu Nasabah BRI yang terhormat. Mohon waktunya sebentar...";
				}
				if (string.IsNullOrEmpty(Properties.Settings.Default.TemplateWarming))
				{
					Properties.Settings.Default.TemplateWarming = "Halo apa kabar,Lagi dimana bro,Gimana kabar keluarga,Info loker,Besok ngopi yuk,Siap laksanakan,Oke siap";
				}
				Properties.Settings.Default.Save();

				// 2. LOAD NOMOR HP
				txtNomorUtama.Text = Properties.Settings.Default.NoUtama;
				txtNomorPartner.Text = Properties.Settings.Default.NoPartner;

				// 3. LOAD PILIHAN TERAKHIR
				try
				{
					cmbBrowserMode.SelectedIndex = Properties.Settings.Default.LastBrowser;
					cmbMode.SelectedIndex = Properties.Settings.Default.LastFitur;
				}
				catch
				{
					cmbBrowserMode.SelectedIndex = 0;
					cmbMode.SelectedIndex = 2; // Default Broadcast
				}

				// Set Mode Awal untuk pelacakan
				_prevModeIndex = cmbMode.SelectedIndex;

				// 4. LOAD TEXT SESUAI MODE YANG TERPILIH SAAT INI
				UpdateTextTemplate(cmbMode.SelectedIndex);
			}

			private void SaveConfigUtama()
			{
				try
				{
					// 1. Masukkan data ke memori
					Properties.Settings.Default.NoUtama = txtNomorUtama.Text;
					Properties.Settings.Default.NoPartner = txtNomorPartner.Text;
					Properties.Settings.Default.LastBrowser = cmbBrowserMode.SelectedIndex;
					Properties.Settings.Default.LastFitur = cmbMode.SelectedIndex;

					SimpanTemplateSaatIni(_prevModeIndex);

					// 2. Coba Simpan
					Properties.Settings.Default.Save();
				}
				catch (Exception)
				{
					// JIKA ERROR (File Corrupt), LAKUKAN RESET OTOMATIS
					try
					{
						Properties.Settings.Default.Reset(); // Hapus file config yang rusak

						// Masukkan ulang data (karena Reset menghapus memori juga)
						Properties.Settings.Default.NoUtama = txtNomorUtama.Text;
						Properties.Settings.Default.NoPartner = txtNomorPartner.Text;
						Properties.Settings.Default.LastBrowser = cmbBrowserMode.SelectedIndex;
						Properties.Settings.Default.LastFitur = cmbMode.SelectedIndex;
						SimpanTemplateSaatIni(_prevModeIndex);

						Properties.Settings.Default.Save(); // Simpan ulang (File baru bersih)
					}
					catch { } 
				}
			}

			private void SimpanTemplateSaatIni(int modeIndex)
			{
				// Simpan isi textbox ke memori sesuai mode index
				if (modeIndex == 0) Properties.Settings.Default.TemplateUltah = txtPesan.Text;
				else if (modeIndex == 1) Properties.Settings.Default.TemplateTagihan = txtPesan.Text;
				else if (modeIndex == 2) Properties.Settings.Default.TemplateBroadcast = txtPesan.Text; // SEKARANG DISIMPAN
				else if (modeIndex == 3) Properties.Settings.Default.TemplateWarming = txtPesan.Text;
			}

			private void UpdateTextTemplate(int newMode)
			{
				// Tampilkan teks dari memori ke layar
				if (newMode == 0) txtPesan.Text = Properties.Settings.Default.TemplateUltah;
				else if (newMode == 1) txtPesan.Text = Properties.Settings.Default.TemplateTagihan;
				else if (newMode == 2) txtPesan.Text = Properties.Settings.Default.TemplateBroadcast;
				else if (newMode == 3) txtPesan.Text = Properties.Settings.Default.TemplateWarming;
			}
			// --- HELPER 1: GANTI TEXT ANTI CASE-SENSITIVE (AMAN NULL / FIX CS8603) ---
			private string GantiTag(string? pesanAsli, string tagPencarian, string? nilaiBaru)
			{
				// 1. Jika pesan asli kosong/null, kembalikan string kosong ""
				if (string.IsNullOrEmpty(pesanAsli)) return "";

				// 2. Jika nilai pengganti null, ganti jadi string kosong ""
				string strNilai = nilaiBaru ?? "";

				try
				{
					// Regex.Escape aman, tapi kita pastikan tagPencarian tidak null
					string pattern = Regex.Escape(tagPencarian ?? "");

					// Lakukan Replace
					return Regex.Replace(pesanAsli, pattern, strNilai, RegexOptions.IgnoreCase);
				}
				catch
				{
					// Jika terjadi error aneh di Regex, kembalikan pesan asli saja daripada crash
					return pesanAsli;
				}
			}

			// --- HELPER 2: CARI DATA EXCEL ANTI CASE-SENSITIVE (AMAN NULL / FIX CS8603) ---
			private string AmbilDataKolom(DataTable dt, DataRow row, string namaKolomDicari)
			{
				if (dt == null || row == null) return "";

				// 1. Cek Exact Match (Cepat)
				if (dt.Columns.Contains(namaKolomDicari))
				{
					var val = row[namaKolomDicari];
					// FIX CS8603: Tambahkan '?? ""' di paling belakang
					// Artinya: Jika val null ATAU val.ToString() null, maka return ""
					return (val == null || val == DBNull.Value) ? "" : val.ToString() ?? "";
				}

				// 2. Cek Loop Case-Insensitive (Agak lambat tapi teliti)
				foreach (DataColumn col in dt.Columns)
				{
					if (col.ColumnName.Trim().Equals(namaKolomDicari.Trim(), StringComparison.OrdinalIgnoreCase))
					{
						var val = row[col];
						// FIX CS8603: Tambahkan '?? ""' di paling belakang juga
						return (val == null || val == DBNull.Value) ? "" : val.ToString() ?? "";
					}
				}
				return ""; // Tidak ketemu, return string kosong
			}
		}
	}