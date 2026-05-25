# WAuto — WhatsApp Automation Bot

Windows Forms app (.NET 8.0) untuk otomasi pengiriman pesan WhatsApp via WhatsApp Web menggunakan Playwright. Dibuat untuk BRI KCP Pangkalan Brandan.

## Tech Stack

- **Platform**: .NET 8.0 Windows Forms
- **Browser Automation**: Microsoft.Playwright 1.58.0 (Chromium)
- **Excel Reading**: ExcelDataReader 3.8.0 + ExcelDataReader.DataSet

## Struktur File

```
WAuto/
├── Program.cs               # Entry point, global exception handler
├── Form1.cs                 # Form utama — semua logika inti ada di sini
├── Form1.Designer.cs        # Auto-generated UI layout
├── FormFormatPesan.cs       # Popup untuk atur custom tag Excel → {tag}
├── FormFormatPesan.Designer.cs
├── WAuto.csproj
├── App.config
├── Properties/
│   ├── Settings.Designer.cs # Auto-generated settings class
│   └── Settings.settings    # Definisi user-scoped settings
├── WA_Profiles/             # Chromium user data dir (JANGAN di-commit — ada di .gitignore)
│   ├── Profil_Utama/        # Sesi WA akun pengirim utama
│   └── Profil_Partner/      # Sesi WA akun partner (untuk Warming Up)
└── .gitignore
```

## Mode Fitur (cmbMode index)

| Index | Nama | Deskripsi |
|-------|------|-----------|
| 0 | Ultah | Kirim ucapan ulang tahun ke nasabah yang HUT hari ini (filter dari kolom TglLahir) |
| 1 | Tagihan | Kirim tagihan pinjaman dengan rincian nominal dari Excel |
| 2 | Broadcast | Kirim pesan bebas ke semua nomor di Excel |
| 3 | Warming Up | Dua akun WA saling kirim pesan secara otomatis (anti-ban warming) |

## Mode Browser (cmbBrowserMode index)

| Index | Nama | Catatan |
|-------|------|---------|
| 0 | Browser Visible | Chrome terbuka di layar, paste gambar via clipboard |
| 1 | No Browser (Headless) | Tanpa tampilan, QR ditampilkan lewat popup Form, gambar via `input[type=file]` |

## Tag Template Pesan

Tag diganti case-insensitive oleh `GantiTag()` menggunakan Regex.Replace.

| Tag | Sumber Kolom Excel | Keterangan |
|-----|--------------------|-----------|
| `{Nama}` | Nama | Nama nasabah |
| `{Sapaan}` | Gender / JK / JenisKelamin | L/M/PRIA → Bapak, P/F/WANITA → Ibu |
| `{Norek}` | Norek / NoRek / Rekening | Nomor rekening |
| `{TglP2P}` | TglP2P / TglBayar / JatuhTempo | Tanggal diformat "dd MMMM yyyy" |
| `{namarm}` | NamaRM / Mantri | Nama Relationship Manager |
| `{nohprm}` | NOHPRM / ContactRM | No HP RM |
| `{Umur}` | Dihitung dari TglLahir | Khusus Mode Ultah |
| `{TotalBayar}` | TotalBayar | Khusus Mode Tagihan, format N0 |
| `{Plafond}` | Plafond | Khusus Mode Tagihan |
| `{OS}` | OS | Outstanding, Mode Tagihan |
| `{Tgkpokok}` | Tgkpokok | Tunggakan pokok |
| `{TgkBunga}` | TgkBunga | Tunggakan bunga |
| `{Tgkpenalti}` | Tgkpenalti | Tunggakan penalti |
| `{tag custom}` | Diatur di FormFormatPesan | Tag dinamis user-defined |

## Settings yang Disimpan (User-Scoped)

Disimpan di `%APPDATA%\WAuto\` via `Properties.Settings.Default`.

| Property | Tipe | Keterangan |
|----------|------|-----------|
| `TemplateUltah` | string | Template pesan Mode Ultah |
| `TemplateTagihan` | string | Template pesan Mode Tagihan |
| `TemplateBroadcast` | string | Template pesan Mode Broadcast |
| `TemplateWarming` | string | Kalimat warming (dipisah koma) |
| `NoUtama` | string | Nomor HP akun WA utama |
| `NoPartner` | string | Nomor HP akun WA partner |
| `LastBrowser` | int | Index browser mode terakhir |
| `LastFitur` | int | Index fitur/mode terakhir |
| `CustomTags` | string | Format: `Header:Tag|Header2:Tag2` |

## Alur Pengiriman Pesan (KirimPesan)

1. Format nomor HP → strip non-digit, konversi `0xxx` / `8xxx` → `62xxx`
2. Tekan Escape × 2 untuk reset state WA
3. Klik tombol "New Chat" (atau shortcut Ctrl+Alt+N sebagai fallback)
4. Ketik nomor di search box
5. Jika muncul "Tidak ada hasil" → return `"Nomor Salah ❌"`
6. Enter → buka chat, tunggu `#main header` muncul
7. Kirim gambar (via file input headless / clipboard visible) lalu teks sebagai caption
8. Atau kirim teks saja via chatbox Enter

## Catatan Penting untuk Development

- **WA_Profiles/** mengandung session cookies WhatsApp → **jangan commit, sudah ada di .gitignore**
- `[STAThread]` hanya boleh di `Program.Main()`, jangan di method lain
- `new Bitmap(ms)` bukan `Image.FromStream(ms)` karena stream di-dispose setelah `using` block selesai
- `_sedangReset = true` dipakai sebagai "rem tangan" saat reset config agar event `TextChanged` tidak menulis ulang ke settings
- Mode Warming Up membutuhkan dua akun WA aktif (Utama + Partner)
- `AmbilDataKolom()` mencari kolom Excel case-insensitive
- `GantiTag()` melakukan replace tag case-insensitive via Regex

## Build & Run

```
dotnet build
dotnet run
```

Atau buka `WAuto.csproj` di Visual Studio 2022+ dan tekan F5.

Playwright browser diinstall otomatis ke `bin/Debug/net8.0-windows/browsers/` saat build pertama.
