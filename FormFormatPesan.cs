using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WAuto
{
	public partial class FormFormatPesan : Form
	{
		// Variabel UI (Boleh Null)
		private DataGridView? dgvCustom;
		private Button? btnSimpan;
		private Button? btnHapus;

		public FormFormatPesan()
		{
			// 1. Setup Tampilan
			SetupManualUI();

			// 2. Load Data (Sekarang fungsinya sudah ada di bawah)
			LoadData();
		}

		private void SetupManualUI()
		{
			this.Text = "Atur Format Pesan Custom";
			this.FormBorderStyle = FormBorderStyle.FixedDialog; // Tidak bisa di-resize
			this.MaximizeBox = false;
			this.MinimizeBox = false;

			// UKURAN FORM (Area Dalam Bersih = 450x450)
			this.ClientSize = new Size(450, 450);
			this.StartPosition = FormStartPosition.CenterParent;

			// Layout Variables
			int margin = 12;
			int buttonHeight = 45;
			int bottomArea = 70;

			// Hitung ukuran Grid otomatis
			int gridW = this.ClientSize.Width - (margin * 2);
			int gridH = this.ClientSize.Height - margin - bottomArea;

			// 1. GRID
			dgvCustom = new DataGridView();
			dgvCustom.Location = new Point(margin, margin);
			dgvCustom.Size = new Size(gridW, gridH);
			dgvCustom.AllowUserToAddRows = true;
			dgvCustom.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
			dgvCustom.BackgroundColor = SystemColors.ControlLight;

			dgvCustom.Columns.Add("Header", "Nama Header di Excel");
			dgvCustom.Columns.Add("Kode TAG {}", "Kode Panggilan Tag di Pesan {}");
			this.Controls.Add(dgvCustom);

			// Hitung Posisi Y Tombol (Pasti Nempel Bawah)
			int btnY = this.ClientSize.Height - buttonHeight - margin;

			// 2. BUTTON HAPUS
			btnHapus = new Button();
			btnHapus.Text = "Hapus Baris";
			btnHapus.Location = new Point(margin, btnY);
			btnHapus.Size = new Size(110, buttonHeight);
			btnHapus.BackColor = Color.IndianRed;
			btnHapus.ForeColor = Color.White;
			btnHapus.Click += (s, e) => {
				if (dgvCustom != null && dgvCustom.CurrentRow != null && !dgvCustom.CurrentRow.IsNewRow)
					dgvCustom.Rows.Remove(dgvCustom.CurrentRow);
			};
			this.Controls.Add(btnHapus);

			// 3. BUTTON SIMPAN 
			btnSimpan = new Button();
			btnSimpan.Text = "SIMPAN PENGATURAN";

			int simpanX = margin + 110 + 10;
			int simpanW = this.ClientSize.Width - simpanX - margin;

			btnSimpan.Location = new Point(simpanX, btnY);
			btnSimpan.Size = new Size(simpanW, buttonHeight);
			btnSimpan.BackColor = Color.MediumSeaGreen;
			btnSimpan.ForeColor = Color.White;
			btnSimpan.Font = new Font("Segoe UI", 10, FontStyle.Bold);
			btnSimpan.Click += BtnSimpan_Click;
			this.Controls.Add(btnSimpan);
		}

		// --- FUNGSI LOAD DATA (YANG TADI HILANG) ---
		private void LoadData()
		{
			if (dgvCustom == null) return;

			string raw = Properties.Settings.Default.CustomTags;
			if (string.IsNullOrEmpty(raw)) return;

			string[] rows = raw.Split('|');
			foreach (string r in rows)
			{
				string[] cell = r.Split(':');
				if (cell.Length == 2)
				{
					dgvCustom.Rows.Add(cell[0], cell[1]);
				}
			}
		}

		// --- FUNGSI SIMPAN DATA (YANG TADI HILANG) ---
		private void BtnSimpan_Click(object? sender, EventArgs e)
		{
			if (dgvCustom == null) return;

			StringBuilder sb = new StringBuilder();
			foreach (DataGridViewRow row in dgvCustom.Rows)
			{
				if (row.IsNewRow) continue;

				string header = row.Cells[0].Value?.ToString() ?? "";
				string kode = row.Cells[1].Value?.ToString() ?? "";

				if (!string.IsNullOrEmpty(header) && !string.IsNullOrEmpty(kode))
				{
					if (sb.Length > 0) sb.Append("|");
					sb.Append($"{header}:{kode}");
				}
			}

			Properties.Settings.Default.CustomTags = sb.ToString();
			Properties.Settings.Default.Save();
			MessageBox.Show("Format Custom Tersimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
			this.Close();
		}
	}
}