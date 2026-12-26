# Secarik — Perpustakaan Pribadi & Catatan Zettelkasten

> Aplikasi desktop Windows (*100% offline*) untuk mengelola perpustakaan e-book PDF pribadi (**Secarik Ilmu**), menulis dan menghubungkan gagasan bergaya **Zettelkasten**, menyusun kerangka proyek tulisan hingga ekspor Markdown, melacak target membaca tahunan, serta menjelajahi statistik pengetahuan dan **Knowledge Graph** berarah secara interaktif.

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-214E3C?style=flat-square)
![Framework](https://img.shields.io/badge/.NET-8.0%20WinForms-214E3C?style=flat-square)
![Database](https://img.shields.io/badge/Database-SQLite%20v2%20%2B%20Dapper-A95135?style=flat-square)
![WebView2](https://img.shields.io/badge/Embedded-Edge%20WebView2-526B78?style=flat-square)
![Edition](https://img.shields.io/badge/UI%20%26%20Zettelkasten-V3-252C26?style=flat-square)

---

## Daftar Isi

1. [Tentang Aplikasi](#1-tentang-aplikasi)
2. [Fitur Utama](#2-fitur-utama)
3. [Pintasan Keyboard & Alur Kerja Cepat](#3-pintasan-keyboard--alur-kerja-cepat)
4. [Tampilan & Sistem Desain](#4-tampilan--sistem-desain)
5. [Arsitektur Sistem](#5-arsitektur-sistem)
6. [Skema Basis Data (SQLite v2)](#6-skema-basis-data-sqlite-v2)
7. [Teknologi & Dependensi](#7-teknologi--dependensi)
8. [Struktur Direktori](#8-struktur-direktori)
9. [Peta Kode Cepat](#9-peta-kode-cepat)
10. [Prasyarat, Cara Menjalankan & Pengujian Aman](#10-prasyarat-cara-menjalankan--pengujian-aman)
11. [Dokumentasi Produk & Teknis](#11-dokumentasi-produk--teknis)
12. [Ringkasan Kinerja (Benchmark Sintetis)](#12-ringkasan-kinerja-benchmark-sintetis)

---

## 1. Tentang Aplikasi

**Secarik** dirancang untuk mahasiswa, peneliti, dan pembaca aktif yang ingin menyatukan **perpustakaan PDF pribadi** dengan **ruang berpikir Zettelkasten** dalam satu aplikasi desktop lokal tanpa internet, tanpa akun, dan tanpa server eksternal.

Pada pembaruan **V3**, Secarik memisahkan kepemilikan antara **buku** dan **catatan**:
- Anda dapat langsung menangkap ide (`Catatan Cepat` / `Ide permanen`) bahkan ketika koleksi buku masih kosong.
- Menghapus buku dari katalog **tidak pernah menghapus catatan, kutipan, halaman referensi, maupun berkas PDF fisik** — sumber buku otomatis ditandai **"Di luar koleksi"** dan dapat dihubungkan ulang kapan saja.
- Tautan antar-catatan (`[[...]]`) diikat ke **ID catatan tujuan**, sehingga tetap akurat meski terdapat beberapa catatan berjudul kembar (bahkan dari buku yang sama) atau saat judul catatan tujuan diubah.

---

## 2. Fitur Utama

### Navigasi Header V3 & Panel `Menu & pintasan` (`Form1`)
- Header tunggal `72 px` dengan 5 menu utama sesuai urutan tetap: **`Beranda → Catatan → Koleksi → Target → Statistik`**.
- Panel geser kanan **`Menu & pintasan`** berisi akses cepat: **`+ Catat Cepat (Ctrl+N)`**, ruang kerja (**Proyek & Kerangka**, **Graf Pengetahuan**, **Target Membaca**, **Statistik**), pintasan catatan (**Kotak Masuk**, **Favorit**, **Catatan Tanpa Buku**), daftar **Tag Populer**, serta **Pengaturan** dan **Tentang**.
- Mode header ringkas otomatis saat jendela dipersempit hingga ukuran minimum `1040×680`.

### Beranda / Dashboard (`UC_Dashbord`)
- Tombol cepat **`Catat Cepat`** dan **`+ Tambah buku`** di kanan atas.
- **Kartu Hero bacaan aktif** (buku terakhir berstatus `Sedang Dibaca`) dan **kartu cincin Target Membaca** (`RingProgress`).
- **4 kartu metrik ringkasan**: Total Buku, Sedang Dibaca, Buku Selesai, dan Total Catatan (catatan multisumber dihitung tepat satu kali; draf sementara tidak menambah angka tersimpan).
- Daftar **Koleksi terbaru** dan **Catatan terbaru** lengkap dengan indikator jumlah catatan di **Kotak Masuk**, jenis catatan, dan ringkasan sumber.

### Ruang Menulis Zettelkasten (`UC_Catatan` + `FormZettelkastenDialogs`)
- **Tiga Jenis Catatan**:
  - **Cepat (`Kotak Masuk`)**: isi bermakna saja cukup (judul & buku opsional; baris pertama otomatis menjadi label tampilan).
  - **Referensi**: menyimpan satu atau beberapa sumber buku, nomor halaman PDF manual (termasuk beberapa halaman berbeda dari buku yang sama), dan kutipan.
  - **Ide permanen**: catatan gagasan mandiri yang dapat berdiri tanpa buku maupun merujuk banyak sumber.
  - Mendukung **konversi antarjenis** (mempertahankan `Note.Id`, isi, tanggal buat, tag, tautan, dan sumber), **duplikasi** (ID baru), dan **`Buat ide terkait`** (`A → B` tunggal tanpa membuat tautan balik palsu).
- **Area Menulis & Pemformatan Aman (`SecarikDocFormat`)**:
  - Proporsi ~25% daftar catatan kiri dan ~75% kolom menulis terpusat.
  - Toolbar format WYSIWYG (`H2`, **Bold**, *Italic*, Underline, Strikeout, daftar butir, daftar angka, kutipan) yang disimpan sebagai **teks kanonis + deskriptor JSON aman** di SQLite (tanpa raw HTML).
  - **Mode Pratinjau (`Eye`)**: tampilan baca-saja dengan tautan yang dapat diklik untuk melompat ke catatan tujuan beserta tombol `Kembali`, dan memulihkan seleksi/posisi gulir saat kembali menyunting.
  - **Mode Fokus**: menyembunyikan panel samping & navigasi sambil menjaga teks, posisi kursor, dan riwayat `Undo` tetap utuh (`Esc` untuk keluar).
  - **Draf Otomatis & Pemulihan (`NoteDrafts`)**: perubahan belum disimpan dicatat otomatis sebagai draf terpisah dan dipulihkan bila aplikasi tertutup mendadak; jika penulisan ke disk gagal, seluruh teks tetap aman di editor dengan tombol **`Coba lagi`**.
  - **Guard Navigasi 3 Pilihan**: saat meninggalkan catatan dengan perubahan belum disimpan, menawarkan `Simpan` / `Buang` / `Batal`.
- **Tautan Berbasis ID & Relasi Dua Arah (`NoteMentions` + `NoteLinks`)**:
  - Tombol **`Kaitkan [[`**, pintasan **`Ctrl+K`**, dan pengetikan **`[[`** membuka pemilih tautan terpadu di dekat kursor (menampilkan judul, `#Id`, jenis, sumber, dan cuplikan; mengecualikan catatan aktif; `Esc` membatalkan tanpa mengubah teks).
  - Bilah bawah yang dapat dilipat menampilkan **`Korelasi terdeteksi (Outgoing)`** dan **`Backlinks (Incoming)`** berbasis himpunan ID unik.
  - Panel kanan **`Graf lokal & sumber`** menampilkan visualisasi graf 1-hop (tetangga masuk/keluar langsung yang dapat diklik), daftar sumber buku + halaman, serta deteksi **`Penyebutan belum ditautkan`** (hanya ditautkan jika pengguna memilih secara eksplisit).
- **Pencarian & Filter Gabungan**:
  - Pencarian instan lintas judul, isi, `#tag`, judul buku, dan kutipan.
  - Filter gabungan: kategori, jenis (`Semua`, `Ide`, `Referensi`, `Kotak Masuk`), `★ Favorit`, `Tanpa Buku`, buku tertentu, `#tag`, dan urutan `Terbaru` / `Terlama`, disertai tombol **`Hapus filter`** tanpa mengosongkan catatan aktif di editor.

### Proyek & Kerangka Tulisan + Ekspor Markdown (`UC_Proyek`)
- Membuat proyek tulisan/riset (`Makalah`, `Presentasi`, dll.) yang merujuk catatan tanpa menggandakan isinya.
- Dua proyek yang merujuk catatan sama masing-masing menyimpan **urutan independen** (`Naikkan ↑` / `Turunkan ↓`).
- Melepas catatan dari proyek maupun mengarsipkan proyek tidak pernah menghapus catatan asli.
- **Ekspor Markdown (`.md`)**: mengekspor catatan tunggal maupun seluruh kerangka proyek (beserta berkas indeks `00-Proyek-*.md`) dalam UTF-8 Unicode lengkap dengan metadata sumber, kutipan, tautan relatif `.md`, dan penamaan berkas unik bebas timpa untuk catatan berjudul kembar.

### Koleksi Buku (**Secarik Ilmu**) & Pembaca PDF (`UC_Koleksi`, `FormBuku`, `FormDetailBuku`, `FormPembaca`)
- Mode tampilan **Grid Kartu** (sampul tipografi deterministik responsif) dan **Daftar Tabel** dengan pencarian lintas 5 kolom, filter kategori & status baca, serta drag-and-drop berkas `.pdf`.
- **`FormDetailBuku`**: metadata lengkap, pengubah status baca cepat, akses langsung ke catatan terkait buku, validasi berkas hilang + pilih ulang lokasi PDF, serta konfirmasi hapus buku yang menginformasikan catatan tetap aman.
- **`FormPembaca` (Non-Modal WebView2)**:
  - Bilah atas pembaca menyediakan **penanda halaman manual** (`Ebooks.HalamanTerakhir`) dengan navigasi `#page=N` otomatis saat dibuka kembali dan validasi rentang halaman (`1..maks`).
  - Tombol **`Catat halaman / kutipan`** untuk membuat catatan `Referensi` langsung dari halaman yang dibaca tanpa memodifikasi berkas PDF asli.
  - Tombol **`Aplikasi PDF luar`** sebagai jalur pembaca eksternal.

### Statistik Pengetahuan & Knowledge Graph Berarah (`UC_Grafik` + `GrafikHtml`)
- Berjalan **100% offline** di dalam `WebView2` dengan *segmented switcher* (`Statistik` / `Knowledge Graph`).
- **Statistik (`CR-022`)**: filter periode (`Bulan ini`, `Tahun ini`, `Semua waktu`), kartu metrik buku & catatan, distribusi status & kategori, aktivitas membaca 12 bulan, serta kartu **`Pengetahuan & tautan`** (rincian `Ide permanen`, `Referensi bacaan`, `Cepat`, dan `Tautan berarah unik`).
- **Knowledge Graph Berarah**:
  - Menampilkan simpul **Buku**, **Penulis**, **Kategori**, dan **Catatan** (`Ide`, `Referensi`, `Cepat`, termasuk catatan mandiri tanpa buku).
  - Garis **berpanah arah** (`A → B` satu panah; `A ↔ B` dua panah melengkung bila keduanya ditulis eksplisit).
  - Pemilih mode graf: **`Semua relasi`**, **`Jaringan catatan`**, dan **`Relasi pustaka lama`**, dilengkapi pencarian simpul, zoom/pan, *toggle* tautan berarah, mode layar penuh, serta klik simpul untuk langsung membuka catatan atau buku terkait.

### Target Membaca, Pengaturan & Perlindungan Data (`UC_Target`, `UC_Setting`, `UC_About`)
- **Target Tahunan**: pelacakan progres `RingProgress`, saran *reading pace* bulanan, dan daftar buku selesai tahun berjalan.
- **Kelola Kategori**: tambah dan hapus kategori secara atomik (menghapus kategori hanya mengosongkan kolom kategori buku terkait).
- **Penyimpanan Lokal, Backup & Restore (`CR-002`)**:
  - Tombol **`Cadangkan`** membuat salinan konsisten online SQLite (menjelaskan bahwa berkas PDF eksternal tidak termasuk).
  - Tombol **`Pulihkan`** memvalidasi berkas cadangan pada staging (menolak berkas rusak/terpotong/skema tak didukung) dan otomatis membuat cadangan pengaman sebelum mengganti database aktif.

---

## 3. Pintasan Keyboard & Alur Kerja Cepat

| Pintasan | Aksi |
| :--- | :--- |
| `Ctrl + N` | Buka dialog **Catat Cepat** (langsung masuk ke Kotak Masuk) |
| `Ctrl + S` | Simpan permanen catatan aktif & bersihkan draf sementara |
| `Ctrl + K` | Di halaman Catatan: buka pemilih tautan; di halaman lain: fokus pencarian koleksi |
| `[[` | Memicu pemilih tautan catatan di dekat posisi kursor editor |
| `Ctrl + B` / `I` / `U` | Format teks **Tebal**, *Miring*, Garis Bawah di editor catatan |
| `Esc` | Menutup lapisan aktif berurutan: popup tautan → panel `Menu & pintasan` / Inspector → Mode Fokus |

---

## 4. Tampilan & Sistem Desain

Tema **"Warm Paper & Editorial Library"** didefinisikan terpusat pada `Secarik/Theme.cs`, ikon vektor GDI+ pada `Secarik/UiIcons.cs`, dan CSS lokal pada `Secarik/GrafikHtml.cs`:

| Token | Warna HEX | Peran Visual |
| :--- | :--- | :--- |
| `Canvas` | `#F3F1EB` | Latar halaman utama (kertas hangat lembut) |
| `Surface` | `#FFFEFA` | Permukaan header, kartu, editor, dialog, dan panel samping |
| `Border` | `#DFE4D9` | Garis tepi halus `1 px` |
| `Primary` / `PrimarySoft` | `#214E3C` / `#DFE9DE` | Hijau perpustakaan utama, navigasi aktif, status *Selesai*, simpul Buku |
| `Accent` / `AccentSoft` | `#B85D3B` / `#F7EBE2` | Terakota — status *Sedang Dibaca*, catatan *Cepat*, simpul Penulis |
| `Slate` / `SlateSoft` | `#526B78` / `#E7EDF0` | Biru batu tulis — status *Referensi*, aksen sekunder |
| `Ink` / `Muted` | `#252C26` / `#68746A` | Teks utama dan teks sekunder |
| `Danger` | `#A03028` | Aksi destruktif (Hapus Buku, Catatan, Kategori, Proyek) |

---

## 5. Arsitektur Sistem

Secarik menerapkan **2-Tier Embedded Desktop Architecture** yang seluruhnya berjalan secara lokal di Windows:

```mermaid
flowchart LR
    subgraph UI["Tier 1: Presentation Layer (.NET 8 WinForms + WebView2)"]
        F1["Form1 (5-Menu Header + Right Drawer + Status Bar)"]
        UC["UserControls (Beranda, Catatan, Koleksi, Proyek, Target, Grafik, Setting, About)"]
        DLG["FormBuku, FormDetailBuku, FormZettelkastenDialogs & FormPembaca"]
        GFX["GrafikHtml (Offline SVG Charts & Directed Force Graph)"]
    end

    subgraph DAL["Tier 2: Local Backend & Services"]
        EVT["AppEvents.DataChanged"]
        DBH["DatabaseHelper + DatabaseHelper.Zettelkasten (Dapper + SQLite ACID)"]
        WVH["WebViewHelper (Shared CoreWebView2Environment)"]
    end

    subgraph STORAGE["Penyimpanan Lokal Windows"]
        SQL["%LocalAppData%/Secarik/perpustakaan.db (+ Backups/)"]
        CACHE["%LocalAppData%/Secarik/WebView2/"]
        PDF["Berkas PDF Lokal (FilePath, tidak dimodifikasi)"]
    end

    F1 --> UC
    UC --> DLG
    UC --> GFX
    UC --> DBH
    DLG --> DBH
    DBH --> EVT
    EVT -.-> F1
    DBH --> SQL
    DLG --> WVH
    UC --> WVH
    WVH --> CACHE
    DLG -.->|"Read / #page=N"| PDF
```

---

## 6. Skema Basis Data (SQLite v2)

Lokasi default database lokal:
```text
%LocalAppData%\Secarik\perpustakaan.db
```
*(Dapat diarahkan ke direktori terpisah menggunakan variabel lingkungan `SECARIK_DATA_DIR` untuk kebutuhan pengujian aman.)*

Saat pertama kali membuka database v1 lama, Secarik membuat cadangan otomatis di `%LocalAppData%\Secarik\Backups\` lalu menjalankan migrasi atomik **v1 → v2** (`SchemaVersion = 2`) dengan `PRAGMA foreign_keys = ON`.

Skema v2 terdiri atas **13 tabel**:
- **Katalog & Pengaturan**: `Ebooks` (dengan kolom `HalamanTerakhir`), `Categories`, `Settings`.
- **Zettelkasten & Relasi**: `Notes` (`EbookId` nullable `ON DELETE SET NULL`, `Jenis`, `FormatIsi`, `IsiFormat`, `IsFavorite`, `TanggalDiubah`), `NoteSources` (multisumber + snapshot metadata buku), `NoteMentions` (pengikatan posisi & `TargetNoteId`), `NoteLinks` (pasangan berarah unik `SourceNoteId → TargetNoteId`), `Tags`, `NoteTags`, `NoteDrafts`.
- **Proyek & Graf & Migrasi**: `Projects`, `ProjectNotes` (urutan `Posisi` per proyek), `Nodes`, `Edges` (kolom `Directed`), `MigrationConflicts`.

---

## 7. Teknologi & Dependensi

| Komponen | Versi | Fungsi |
| :--- | :--- | :--- |
| **.NET SDK / Runtime** | `net8.0-windows` | Runtime aplikasi desktop Windows Forms (`Nullable=enable`, `PerMonitorV2` DPI) |
| **Microsoft.Data.Sqlite** | `10.0.13` | Driver SQLite tertanam + `BackupDatabase` online API |
| **Dapper** | `2.1.89` | Micro-ORM dengan *parameterized queries* |
| **Microsoft.Web.WebView2** | `1.0.4258.31` | Pembaca PDF tersemat (`#page=N`) & renderer Statistik / Knowledge Graph |
| **Newtonsoft.Json** | `13.0.4` | Serialisasi `SecarikDocFormat`, draf editor, & payload grafik |
| **Guna.UI2.WinForms** | `2.0.4.8` | Terdaftar di `.csproj` *(kontrol UI aktual memakai GDI+ kustom di `CustomControls.cs`)* |

---

## 8. Struktur Direktori

```text
SECARIK/
├── AppSecarik.sln                      # File solution Visual Studio
├── README.md                           # Dokumentasi utama proyek
├── docs/                               # Spesifikasi produk, desain V3, arsitektur & checklist tugas
│   ├── PRD.md                          # Kebutuhan produk (PRD 2.1), CR & skenario U-01..U-08
│   ├── UI_DESIGN.md                    # Pedoman antarmuka, responsivitas & aksesibilitas V3
│   ├── ARCHITECTURE.md                 # Peta kode, skema v2, migrasi & pemulihan data
│   ├── ZETTELKASTEN.md                 # Aturan siklus ide, resolusi ID & tabel uji relasi
│   ├── TASKS.md                        # Daftar periksa implementasi & log bukti pelaksanaan
│   └── Secarik-Preview-V3.html         # Acuan visual & interaksi V3
├── Dokumentasi_PDF/                    # 5 dokumen teknis & akademis per lapisan
├── Wireframes/                         # Aset rancangan antarmuka (SVG)
└── Secarik/                            # Source code utama (.NET 8 WinForms)
    ├── Secarik.csproj
    ├── Program.cs                      # Entry point & inisialisasi DB fail-fast
    ├── Models.cs                       # Entitas V3, SecarikDocFormat, NoteLinkHelper, AppEvents
    ├── DatabaseHelper.cs               # Skema v2, migrasi atomik, backup/restore, buku, graf
    ├── DatabaseHelper.Zettelkasten.cs  # CRUD catatan V3, NoteMentions/Links, draf, proyek, ekspor MD
    ├── Theme.cs                        # Token warna V3, tipografi editor, DPI scaling
    ├── UiIcons.cs                      # Ikon vektor garis GDI+ & sampul buku deterministik
    ├── CustomControls.cs               # Kontrol UI kustom GDI+ (RoundedPanel/Button, RingProgress, dll.)
    ├── WebViewHelper.cs                # Shared CoreWebView2Environment
    ├── GrafikHtml.cs                   # Statistik CR-022 & Knowledge Graph berarah offline
    ├── Form1.cs (+ Designer/resx)      # Header 5 menu, drawer Menu & pintasan, shortcut global
    ├── FormBuku.cs (+ resx)            # Dialog Tambah/Ubah Buku (drag-drop PDF)
    ├── FormDetailBuku.cs               # Dialog Detail Buku & BukuActionHelper
    ├── FormZettelkastenDialogs.cs      # PdfPageHelper, Catat Cepat, Catatan Baru, Sumber, Ide Terkait, Proyek
    ├── FormPembaca.cs (+ resx)         # Pembaca PDF non-modal, bookmark halaman, catat kutipan
    ├── UC_Dashbord.cs (+ Designer)     # Beranda & Kotak Masuk
    ├── UC_Catatan.cs (+ Designer)      # Editor Zettelkasten V3, Pratinjau, Fokus, Graf Lokal
    ├── UC_Koleksi.cs (+ Designer)      # Katalog Secarik Ilmu (Grid & Daftar)
    ├── UC_Proyek.cs                    # Proyek & kerangka tulisan + Ekspor Markdown
    ├── UC_Target.cs (+ Designer)       # Target membaca tahunan & reading pace
    ├── UC_Grafik.cs (+ Designer)       # Host WebView2 Statistik & Knowledge Graph berarah
    ├── UC_Setting.cs (+ Designer)      # Kategori, lokasi DB, Cadangkan & Pulihkan
    └── UC_About.cs (+ Designer)        # Informasi aplikasi & panduan fitur
```

---

## 9. Peta Kode Cepat

| Ingin Mencari / Mengubah... | Berkas Tujuan |
| :--- | :--- |
| Migrasi v1→v2, Backup/Restore SQLite, `DeleteBook` non-cascade, `RebuildGraph` | `Secarik/DatabaseHelper.cs` |
| `SaveNoteV3`, `QueryNotes`, draf, proyek, unlinked mentions, & ekspor Markdown | `Secarik/DatabaseHelper.Zettelkasten.cs` |
| Model V3, `SecarikDocFormat` (JSON), & resolusi tautan berbasis ID (`NoteLinkHelper`) | `Secarik/Models.cs` |
| Header 5 menu, drawer `Menu & pintasan`, & pintasan keyboard global | `Secarik/Form1.cs` |
| Editor catatan V3, format teks, Pratinjau, Fokus, pemilih `[[`, & Graf Lokal | `Secarik/UC_Catatan.cs` |
| Dialog Catat Cepat, Sumber/Halaman PDF, Buat Ide Terkait, & Pilih Proyek | `Secarik/FormZettelkastenDialogs.cs` |
| Halaman Proyek & urutan kerangka independen | `Secarik/UC_Proyek.cs` |
| Pembaca PDF WebView2, penanda halaman `#page=N`, & catat kutipan | `Secarik/FormPembaca.cs` |
| Statistik `CR-022` & Knowledge Graph berarah | `Secarik/UC_Grafik.cs`, `Secarik/GrafikHtml.cs` |

---

## 10. Prasyarat, Cara Menjalankan & Pengujian Aman

### Prasyarat
- **Windows 10 / 11**
- **.NET 8.0 SDK** (atau lebih baru dengan target pack `net8.0-windows`)
- **Microsoft Edge WebView2 Runtime**
- *(Opsional)* Visual Studio 2022 dengan workload *.NET desktop development*

### Build & Jalankan via PowerShell

```powershell
# Masuk ke root solusi
Set-Location "E:\CODINGAN\Kuliah'\SECARIK"

# Restore dan build Debug & Release
dotnet restore .\AppSecarik.sln
dotnet build .\AppSecarik.sln -c Debug --no-restore
dotnet build .\AppSecarik.sln -c Release --no-restore

# Jalankan aplikasi pada data utama Anda
dotnet run --project .\Secarik\Secarik.csproj
```

### Menjalankan pada Database Uji Terisolasi (Tanpa Menyentuh Data Pribadi)

```powershell
Set-Location "E:\CODINGAN\Kuliah'\SECARIK"
$env:SECARIK_DATA_DIR = Join-Path $env:TEMP "Secarik_Uji_V3"
New-Item -ItemType Directory -Force -Path $env:SECARIK_DATA_DIR | Out-Null
dotnet run --project .\Secarik\Secarik.csproj
```

---

## 11. Dokumentasi Produk & Teknis

- **Spesifikasi V3 (`docs/`)**:
  - [docs/PRD.md](docs/PRD.md) — Kebutuhan produk V3, prioritas, CR/FR, dan skenario uji `U-01`–`U-08`.
  - [docs/UI_DESIGN.md](docs/UI_DESIGN.md) & [docs/Secarik-Preview-V3.html](docs/Secarik-Preview-V3.html) — Pedoman visual, tata letak, dan interaksi.
  - [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) — Skema v2, migrasi aman, dan strategi pemulihan.
  - [docs/ZETTELKASTEN.md](docs/ZETTELKASTEN.md) — Siklus catatan, aturan tautan berbasis ID, dan tabel kebenaran relasi.
  - [docs/TASKS.md](docs/TASKS.md) — Checklist tahapan kerja & log hasil pengujian aktual.
- **Dokumentasi PDF (`Dokumentasi_PDF/`)** & **Wireframes SVG (`Wireframes/`)**: Arsip laporan akademis per lapisan dan papan wireframe UI.

---

## 12. Ringkasan Kinerja (Benchmark Sintetis)

Diukur pada dataset sintetis terisolasi **1.000 buku + 2.000 catatan + 2.000 tautan berarah** (`3.086` simpul & `4.934` garis graf) di Windows `10.0.26200` (`x64`, 16 core logis, RAM 32 GB, `.NET 8.0.34`, build `Debug`):

| Operasi | Median Waktu |
| :--- | ---: |
| Pencarian teks penuh lintas 2.000 catatan (`QueryNotes`) | `19,3 ms` |
| Pencarian + filter kombinasi (`teks + jenis Ide + #tag`) | `13,2 ms` |
| Pemuatan data Beranda (`GetRingkasan` + 8 buku + 8 catatan terbaru) | `15,9 ms` |
| `RebuildGraph` + `GetGraph` global (`3.086` simpul, `4.934` garis) | `109,5 ms` |
| `GetLocalNoteGraph` (1 catatan + tetangga langsung) | `14,4 ms` |
