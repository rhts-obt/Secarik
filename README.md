# Secarik — Kumpulan Ilmu & Catatan Riset

> Aplikasi desktop Windows (*100% offline*) untuk mengelola perpustakaan e-book PDF pribadi, menulis catatan riset terhubung ke buku, melacak target membaca tahunan, serta memvisualisasikan statistik dan **Knowledge Graph** interaktif.

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-1E4D3B?style=flat-square)
![Framework](https://img.shields.io/badge/.NET-8.0%20WinForms-1E4D3B?style=flat-square)
![Database](https://img.shields.io/badge/Database-SQLite%20%2B%20Dapper-B85D3B?style=flat-square)
![WebView2](https://img.shields.io/badge/Embedded-Edge%20WebView2-5F7A8A?style=flat-square)
![Version](https://img.shields.io/badge/Version-v1.4-23201D?style=flat-square)

---

## Daftar Isi

1. [Tentang Aplikasi](#1-tentang-aplikasi)
2. [Fitur Utama](#2-fitur-utama)
3. [Tampilan & Sistem Desain](#3-tampilan--sistem-desain)
4. [Arsitektur Sistem](#4-arsitektur-sistem)
5. [Skema Basis Data (SQLite)](#5-skema-basis-data-sqlite)
6. [Teknologi & Dependensi](#6-teknologi--dependensi)
7. [Struktur Direktori](#7-struktur-direktori)
8. [Peta Kode Cepat](#8-peta-kode-cepat)
9. [Prasyarat & Cara Menjalankan](#9-prasyarat--cara-menjalankan)
10. [Dokumentasi Teknis & Wireframes](#10-dokumentasi-teknis--wireframes)
11. [Catatan Teknis & Pengembangan Lanjutan](#11-catatan-teknis--pengembangan-lanjutan)

---

## 1. Tentang Aplikasi

**Secarik** dirancang untuk membantu mahasiswa, peneliti, dan pembaca aktif mengorganisasi koleksi buku digital berformat PDF secara lokal tanpa ketergantungan koneksi internet maupun server eksternal. Seluruh metadata katalog, catatan kutipan, target membaca, hingga graf keterhubungan pengetahuan disimpan dalam satu berkas basis data lokal **SQLite** di direktori pengguna Windows.

Aplikasi ini menggunakan arsitektur **Single-Shell Desktop Hybrid** dengan navigasi **header tunggal** (tanpa sidebar maupun tab bertumpuk) yang menggabungkan antarmuka native **.NET 8.0 Windows Forms** (kontrol GDI+ kustom, ikon vektor garis, dan sampul tipografi deterministik) serta **Microsoft Edge WebView2** tersemat untuk pembaca PDF dan visualisasi grafik *offline*.

---

## 2. Fitur Utama

### Beranda / Dashboard (`UC_Dashbord`)
- Menampilkan **kartu Hero bacaan aktif** (buku terakhir berstatus `Sedang Dibaca`) untuk langsung melanjutkan membaca, serta **kartu cincin Target Tahunan** (`RingProgress`).
- Menampilkan **4 kartu metrik ringkasan**: Total Buku (beserta *tooltip* rincian belum dibaca & referensi), Sedang Dibaca, Buku Selesai, dan Catatan.
- Menampilkan daftar **8 buku terbaru** (klik membuka `FormDetailBuku`, klik dua kali membuka `FormPembaca`, dilengkapi pintasan **Semua buku →**) serta **catatan terbaru** (klik langsung membuka catatan terkait di halaman Catatan, dilengkapi pintasan **+ Tulis**).

### Koleksi Buku, Detail Buku & Pembaca PDF (`UC_Koleksi`, `FormBuku`, `FormDetailBuku`, `FormPembaca`)
- **Dua Mode Tampilan Terpadu (Grid & Daftar)**:
  - **Mode Grid Kartu**: 4 kolom responsif (otomatis turun ke 3 atau 2 kolom saat jendela dipersempit) dengan sampul buku tipografi deterministik, elipsis + *tooltip* judul panjang, lencana status, dan tombol baca cepat.
  - **Mode Daftar Tabel**: thumbnail sampul, judul & penulis, kategori, lencana status, dan 3 ikon aksi vektor (`Baca`, `Ubah`, `Menu lainnya`).
  - Kedua tampilan berbagi sumber data, pencarian, filter, dan seleksi buku yang sama.
- **Dialog Detail Buku (`FormDetailBuku`)**:
  - Menampilkan sampul berukuran besar, judul utuh multi-baris (tanpa terpotong), penulis, tahun, penerbit, ISBN, tag, status berkas PDF, sinopsis lengkap, pengubah **Status baca** cepat, serta tombol **Hapus**, **Ubah**, dan **Baca**.
- **Tambah & Ubah Buku (`FormBuku`)**:
  - Mendukung tarik-lepas (*drag & drop*) berkas `.pdf` maupun dialog jelajah file lokal.
  - Otomatis mengisi judul buku dari nama file (mengubah `_` menjadi spasi) apabila kotak judul masih kosong.
  - Tata letak 2 kolom responsif dengan area gulir (*scrollable*) dan *sticky footer* agar tombol **Simpan** & **Batal** tetap terjangkau pada layar laptop beresolusi rendah.
- **Pencarian & Filter Real-Time**:
  - Pencarian instan lintas 5 kolom sekaligus (`Judul`, `Penulis`, `Tags`, `ISBN`, `Penerbit`) — juga dapat dipanggil dari tombol **Cari** di header atas (`Ctrl+K`).
  - Filter berdasarkan **Kategori** dan **Status Baca** (`Belum Dibaca`, `Sedang Dibaca`, `Selesai`, `Referensi`).
- **Pembaca PDF Tersemat (`FormPembaca`)**:
  - Membuka jendela pembaca PDF **non-modal** tanpa toolbar ganda (bisa dibuka berdampingan dengan jendela utama sambil menulis catatan).
  - Status buku `Belum Dibaca` otomatis naik menjadi `Sedang Dibaca` saat pertama kali dibuka, disertai validasi keberadaan file dan *fallback* ke pembaca PDF bawaan Windows.

### Catatan Membaca & Korelasi Antar-Catatan (`UC_Catatan`)
- Tata letak **2 Kolom**: daftar kartu catatan + filter kategori di sisi kiri (memilih kategori juga menyaring pilihan buku), serta panel **Sunting catatan** dan **Pratinjau baca-saja** di sisi kanan dengan pelindung perubahan belum disimpan (*dirty-state guard*).
- **Korelasi Lintas Catatan (`[[Judul Catatan]]`)**:
  - Tombol **`Kaitkan catatan [[`** maupun pengetikan `[[` secara langsung memunculkan popup pencarian & autocomplete catatan lain (mendukung disambiguasi otomatis `[[Judul Catatan | Judul Buku]]` bila terdapat judul kembar).
  - Panel **Korelasi terdeteksi** menampilkan pil vektor kustom (`CorrelationChip`) secara *real-time* di bawah editor.
  - Mode **Pratinjau** menyorot setiap tautan inline yang dapat diklik untuk langsung melompat ke catatan tujuan, lengkap dengan tombol **`Kembali`** serta panel 2 arah **`Mengacu ke`** (*Outgoing*) dan **`Dirujuk oleh / Backlinks`** (*Incoming*).
  - Mengubah judul catatan otomatis memperbarui referensi `[[JudulLama]]` pada catatan lain yang merujuknya.

### Target Membaca Tahunan (`UC_Target` & Beranda)
- Menentukan target jumlah buku selesai per tahun (rentang valid `1–1000` dengan *numeric stepper*, tersimpan di tabel `Settings`).
- Indikator cincin (`RingProgress`) dan bar horizontal (`SlimProgress`) membatasi visual pada rentang `0–100%` ketika target terlampaui tanpa mengubah angka aktual, serta tersinkron otomatis ke kartu Target di Beranda via `AppEvents.DataChanged`.
- Menghitung saran **laju baca bulanan (*reading pace*)** berdasarkan sisa buku dan sisa bulan berjalan, dilengkapi daftar buku yang selesai tahun ini.

### Statistik Koleksi & Knowledge Graph Interaktif (`UC_Grafik` + `GrafikHtml`)
- Berjalan **100% offline** di dalam `WebView2` dengan *segmented switcher* terpadu (`Statistik` / `Knowledge Graph`).
- **Mode Statistik**:
  - Filter periode di kanan atas: `Bulan ini`, `Tahun ini`, dan `Semua waktu`.
  - 4 kartu metrik berikon SVG, grafik batang horizontal *Status bacaan* & *Buku per kategori*, serta diagram batang SVG *Aktivitas per bulan* (12 bulan: buku ditambahkan vs. selesai, menangani nilai nol secara akurat).
- **Mode Knowledge Graph**:
  - Kanvas interaktif 2D dengan simulasi fisika **Force-Directed** (gaya tolak-menolak Coulomb, pegas Hooke, gravitasi pusat, dan *simulated annealing*).
  - Memetakan 4 tipe simpul berikon vektor putih dengan lingkaran *halo*: **Buku** (`#214E3C`), **Penulis** (`#A95135`), **Kategori** (`#A67C2E`), dan **Catatan** (`#526B78`).
  - Menampilkan **garis putus-putus hijau** untuk korelasi langsung **Catatan ↔ Catatan** dari tabel `NoteLinks`, lengkap dengan *toggle* **`Korelasi catatan`** serta tombol **Perbesar / Kembalikan** tampilan graf di dalam jendela aplikasi.

### Pengaturan & Tentang Aplikasi (`UC_Setting`, `UC_About`)
- **Kelola Kategori**: daftar kategori berikon folder dengan jumlah buku dan tombol **Hapus** di tiap baris (menghapus kategori hanya mengosongkan kolom `Kategori` buku terkait tanpa menghapus bukunya).
- **Penyimpanan Lokal**: menampilkan lokasi aktual berkas `perpustakaan.db` dan tombol **Buka folder** untuk membukanya di Windows File Explorer.
- **Kartu Identitas & Tentang**: menampilkan informasi `secarik. v1.4`, tumpukan teknologi, serta tautan ke halaman panduan fitur (`UC_About`).

---

## 3. Tampilan & Sistem Desain

Seluruh antarmuka mengusung tema **"Warm Paper & Editorial Library"** yang didefinisikan terpusat pada `Secarik/Theme.cs`, dilukis menggunakan ikon vektor GDI+ pada `Secarik/UiIcons.cs`, dan diselaraskan ke CSS pada `Secarik/GrafikHtml.cs`:

| Token | Warna HEX | Peran Visual |
| :--- | :--- | :--- |
| `Canvas` | `#F3F1EB` | Latar halaman utama (kertas hangat lembut) |
| `Surface` | `#FFFEFA` | Permukaan header, kartu, dialog, tabel, dan kotak input |
| `SurfaceMuted` | `#F5F4EE` | Kartu item sekunder & sorotan baris halus |
| `Border` | `#E3E5DC` | Garis tepi halus `1px` |
| `Primary` / `PrimarySoft` | `#214E3C` / `#E5EEE5` | Hijau perpustakaan utama, pil navigasi aktif, status *Selesai* |
| `Accent` / `AccentSoft` | `#A95135` / `#F7EBE2` | Terakota — status *Sedang Dibaca*, target tercapai, simpul Penulis |
| `Slate` / `SlateSoft` | `#526B78` / `#E7EDF0` | Biru batu tulis — status *Referensi*, kartu & simpul Catatan |
| `Ink` / `Muted` | `#252C26` / `#68746A` | Teks utama dan teks sekunder / *Belum Dibaca* |
| `Danger` | `#A94438` | Aksi destruktif (Hapus Buku, Catatan, Kategori) |

**Tipografi, Ikon Vektor & Kontrol Kustom (`CustomControls.cs`, `UiIcons.cs`)**:
- Tipografi menggunakan `Georgia` (brand `secarik.`, judul halaman editorial, dan angka metrik) serta `Segoe UI` / `Segoe UI Semibold` (teks UI, tombol, tabel, dan badge).
- Seluruh ikon digambar menggunakan jalur vektor GDI+ lokal (`UiIcons.Draw`) tanpa font ikon eksternal maupun ketergantungan emoji, dilengkapi generator sampul buku tipografi deterministik (`BookCoverRenderer`).
- Kontrol UI kustom dengan *double-buffering* dan *High-DPI scaling* (`Theme.S`): `RoundedPanel`, `RoundedButton`, `NavButton`, `TabButton`, `InputBox`, `InputCombo`, `StatCard`, `SlimProgress`, dan `RingProgress`.

---

## 4. Arsitektur Sistem

Secarik menerapkan **2-Tier Embedded Desktop Architecture** yang berjalan sepenuhnya di dalam satu proses desktop lokal:

```mermaid
flowchart LR
    subgraph UI["Tier 1: Presentation Layer (WinForms + WebView2)"]
        F1["Form1 (Single-Header + Status Bar)"]
        UC["UserControls (Beranda, Koleksi, Catatan, Target, Grafik, Setting, About)"]
        DLG["FormBuku, FormDetailBuku (Modal) & FormPembaca (Non-Modal WebView2)"]
        GFX["GrafikHtml (Offline HTML/SVG/Canvas 2D)"]
    end

    subgraph DAL["Tier 2: Local Backend & Services"]
        EVT["AppEvents.DataChanged (Observer Bus)"]
        DBH["DatabaseHelper + Dapper"]
        WVH["WebViewHelper (Shared Environment)"]
    end

    subgraph STORAGE["Penyimpanan Lokal Windows"]
        SQL["%LocalAppData%/Secarik/perpustakaan.db"]
        CACHE["%LocalAppData%/Secarik/WebView2/"]
        PDF["Berkas PDF Lokal (FilePath)"]
    end

    F1 --> UC
    UC --> DLG
    UC --> GFX
    UC --> DBH
    DLG --> DBH
    DBH --> EVT
    EVT -.->|"RefreshSidebar()"| F1
    DBH --> SQL
    DLG --> WVH
    UC --> WVH
    WVH --> CACHE
    DLG -.->|"Read / Navigate"| PDF
```

---

## 5. Skema Basis Data (SQLite)

Berkas database dibuat otomatis saat pertama kali dijalankan di:

```text
%LocalAppData%\Secarik\perpustakaan.db
```

> [!NOTE]
> Jika sebelumnya terdapat folder data lama `%LocalAppData%\PustakaKu`, aplikasi akan memindahkannya secara otomatis ke folder `Secarik` untuk menjaga kompatibilitas data lama.

Setiap koneksi di `DatabaseHelper.OpenConnection()` selalu menjalankan `PRAGMA foreign_keys = ON;`. Skema terdiri atas **7 tabel**:

```mermaid
erDiagram
    Ebooks ||--o{ Notes : "ON DELETE CASCADE"
    Notes ||--o{ NoteLinks : "SourceNoteId / TargetNoteId"
    Categories ||..o{ Ebooks : "relasi teks Kategori"
    Nodes ||--o{ Edges : "SourceNodeId / TargetNodeId"

    Ebooks {
        int Id PK
        text Judul
        text Penulis
        int TahunTerbit
        text Penerbit
        text ISBN
        text Kategori
        text StatusBaca
        text Tags
        text Sinopsis
        text FilePath
        text TanggalDitambahkan
        text TanggalSelesai
    }

    Notes {
        int Id PK
        int EbookId FK
        text JudulCatatan
        text IsiCatatan
        text TanggalDibuat
    }

    NoteLinks {
        int SourceNoteId PK,FK
        int TargetNoteId PK,FK
    }

    Categories {
        int Id PK
        text NamaKategori UK
    }

    Settings {
        text Nama PK
        text Nilai
    }

    Nodes {
        int Id PK
        text Label
        text Tipe
    }

    Edges {
        int Id PK
        int SourceNodeId FK
        int TargetNodeId FK
    }
```

- **7 Kategori Bawaan** otomatis diisi saat tabel `Categories` kosong: `Umum`, `Fiksi`, `Sains & Teknologi`, `Sejarah`, `Pendidikan`, `Bisnis & Manajemen`, dan `Filsafat`.
- **Integritas `TanggalSelesai`**: dikelola otomatis lewat SQL `CASE WHEN @StatusBaca = 'Selesai' THEN COALESCE(TanggalSelesai, @Sekarang) ELSE NULL END`.
- **Sinkronisasi `NoteLinks` & Transaksi ACID**: penyimpanan/pengubahan catatan (`AddNote`, `UpdateNote`) dan pembangunan ulang graf (`RebuildGraph`) dibungkus transaksi SQLite agar relasi korelasi antar-catatan maupun tabel `Nodes`/`Edges` selalu atomik dan konsisten.

---

## 6. Teknologi & Dependensi

| Komponen | Versi | Fungsi |
| :--- | :--- | :--- |
| **.NET SDK / Runtime** | `net8.0-windows` | Runtime aplikasi desktop Windows Forms (`Nullable=enable`) |
| **Microsoft.Data.Sqlite** | `10.0.13` | Driver database relasional tertanam SQLite |
| **Dapper** | `2.1.89` | Micro-ORM ringan dengan *parameterized queries* anti-SQL Injection |
| **Microsoft.Web.WebView2** | `1.0.4258.31` | Pembaca PDF tersemat & renderer halaman Statistik / Knowledge Graph |
| **Newtonsoft.Json** | `13.0.4` | Serialisasi DTO C# (`PascalCase`) ke JSON JavaScript (`camelCase`) |
| **Guna.UI2.WinForms** | `2.0.4.8` | Terdaftar di `.csproj` *(UI aktual memakai kontrol GDI+ di `CustomControls.cs`)* |

---

## 7. Struktur Direktori

```text
SECARIK/
├── AppSecarik.sln                      # File solution Visual Studio
├── README.md                           # Dokumentasi utama proyek
├── Dokumentasi_PDF/                    # 5 dokumen teknis & akademis per lapisan
│   ├── 01_Secarik_Bagian1_Design.pdf
│   ├── 02_Secarik_Bagian2_Frontend.pdf
│   ├── 03_Secarik_Bagian3_Backend.pdf
│   ├── 04_Secarik_Bagian4_Logic.pdf
│   └── 05_Secarik_Bagian5_SQL_dan_Data.pdf
├── Wireframes/                         # 48 aset rancangan antarmuka (SVG)
│   ├── Wireframe_*.svg                 # 7 diagram master, user flow, & papan Figma
│   ├── Screens_Individual/             # 24 layar individual berbasis skenario (S1–S11)
│   └── Start_To_End_Code_Accurate/     # 17 layar kronologis sesuai kode aktual (01–17)
└── Secarik/                            # Source code utama (.NET 8 WinForms)
    ├── Secarik.csproj                  # Konfigurasi proyek & paket NuGet
    ├── Program.cs                      # Entry point & inisialisasi DB fail-fast
    ├── Models.cs                       # Model POCO/DTO, NoteLinkHelper ([[...]]), & AppEvents
    ├── DatabaseHelper.cs               # DAL SQLite (7 tabel) + Dapper + NoteLinks + RebuildGraph
    ├── Theme.cs                        # Token warna, font, DPI scaling, pil status, helper grid/tanggal
    ├── UiIcons.cs                      # Pelukis ikon vektor garis GDI+ & sampul buku deterministik
    ├── CustomControls.cs               # 9 kontrol UI kustom berbasis GDI+ (termasuk RingProgress)
    ├── WebViewHelper.cs                # Shared CoreWebView2Environment
    ├── GrafikHtml.cs                   # Generator HTML/SVG/Canvas offline + korelasi graf
    ├── Form1.cs (+ Designer/resx)      # Jendela utama Single-Header, pencarian global & status bar
    ├── FormBuku.cs (+ resx)            # Dialog modal Tambah/Ubah Buku (2 kolom responsif)
    ├── FormDetailBuku.cs               # Dialog modal Detail Buku + layanan aksi BukuActionHelper
    ├── FormPembaca.cs (+ resx)         # Jendela non-modal pembaca PDF WebView2
    ├── UC_Dashbord.cs (+ Designer)     # Beranda (Hero bacaan aktif, cincin target, 4 metrik, buku & catatan terbaru)
    ├── UC_MenuUtama.cs (+ Designer)    # Kontainer kompatibilitas tab legacy
    ├── UC_Koleksi.cs (+ Designer)      # Katalog buku (mode Grid kartu & Daftar tabel), cari/filter
    ├── UC_Catatan.cs (+ Designer)      # Catatan 2 kolom, [[...]] links, backlinks, & mode pratinjau
    ├── UC_Target.cs (+ Designer)       # Target baca tahunan (RingProgress) & reading pace
    ├── UC_Grafik.cs (+ Designer)       # Host WebView2 Statistik & Knowledge Graph (dengan mode perbesar)
    ├── UC_Setting.cs (+ Designer)      # Pengaturan kategori, lokasi database & kartu info aplikasi
    └── UC_About.cs (+ Designer)        # Informasi aplikasi v1.4 & panduan 4 pilar fitur
```

---

## 8. Peta Kode Cepat

Seluruh 18 berkas `.cs` utama telah dilengkapi header **Daftar Isi** dan pembatas bagian agar mudah ditelusuri:

| Ingin Mencari / Mengubah... | Berkas Tujuan |
| :--- | :--- |
| Startup aplikasi & penanganan error DB awal | `Secarik/Program.cs` |
| Struktur tabel SQLite, query CRUD, statistik, & `RebuildGraph` | `Secarik/DatabaseHelper.cs` |
| Struktur kelas data, parser `[[Judul Catatan]]` (`NoteLinkHelper`), & `AppEvents` | `Secarik/Models.cs` |
| Palet warna, font, ukuran DPI, pil status, dan gaya `DataGridView` | `Secarik/Theme.cs` |
| Ikon garis vektor GDI+ & sampul buku tipografi deterministik | `Secarik/UiIcons.cs` |
| Bentuk tombol, kartu, input, dropdown, atau cincin/progress bar | `Secarik/CustomControls.cs` |
| Navigasi header tunggal, penjaga perubahan catatan, & status bar bawah | `Secarik/Form1.cs` |
| Dialog Detail Buku & layanan bersama Baca/Ubah/Hapus | `Secarik/FormDetailBuku.cs` |
| Form unggah PDF, drag-drop, & validasi metadata buku | `Secarik/FormBuku.cs` |
| Pembaca PDF WebView2 & fallback aplikasi PDF OS | `Secarik/FormPembaca.cs`, `Secarik/WebViewHelper.cs` |
| Logika halaman Beranda, Koleksi, Catatan, Target, Pengaturan | `Secarik/UC_Dashbord.cs`, `UC_Koleksi.cs`, `UC_Catatan.cs`, `UC_Target.cs`, `UC_Setting.cs` |
| Visualisasi grafik batang SVG & fisika Knowledge Graph | `Secarik/UC_Grafik.cs`, `Secarik/GrafikHtml.cs` |

---

## 9. Prasyarat & Cara Menjalankan

### Prasyarat
- **Sistem Operasi**: Windows 10 atau Windows 11
- **.NET 8.0 SDK** (untuk kompilasi dari source code)
- **Microsoft Edge WebView2 Runtime** (umumnya sudah terpasang bawaan di Windows 10/11 modern; diperlukan untuk Tab Statistik & Knowledge Graph serta pembaca PDF internal)
- *(Opsional)* **Visual Studio 2022** dengan workload *.NET desktop development*

### Menjalankan via CLI (.NET CLI)

```powershell
# 1. Masuk ke folder proyek
cd "E:\CODINGAN\Kuliah'\SECARIK"

# 2. Pulihkan paket NuGet
dotnet restore Secarik\Secarik.csproj

# 3. Kompilasi proyek
dotnet build Secarik\Secarik.csproj

# 4. Jalankan aplikasi
dotnet run --project Secarik\Secarik.csproj
```

### Menjalankan via Visual Studio
1. Buka berkas `AppSecarik.sln` menggunakan Visual Studio 2022.
2. Pastikan proyek startup disetel ke **Secarik**.
3. Tekan **F5** (Debug) atau **Ctrl + F5** (Start Without Debugging).

---

## 10. Dokumentasi Teknis & Wireframes

Folder proyek dilengkapi dokumentasi mendalam yang dapat dijadikan rujukan belajar maupun laporan akademis:

- **Dokumentasi PDF (`Dokumentasi_PDF/`)**:
  1. `01_Secarik_Bagian1_Design.pdf` — Sistem visual, kontrol GDI+, layout, dan struktur wireframes.
  2. `02_Secarik_Bagian2_Frontend.pdf` — Siklus hidup WinForms, `DataGridView` *unbound*, *event handling*, dan integrasi WebView2 hybrid.
  3. `03_Secarik_Bagian3_Backend.pdf` — Arsitektur 2-tier lokal, POCO/DTO, Observer `AppEvents`, dan DAL Dapper.
  4. `04_Secarik_Bagian4_Logic.pdf` — Validasi katalog, *state machine* status baca, rumus target/*reading pace*, dan algoritma fisika graf.
  5. `05_Secarik_Bagian5_SQL_dan_Data.pdf` — Skema 6 tabel SQLite, ERD, query relasional, transaksi ACID, dan evaluasi skema.
- **Wireframes SVG (`Wireframes/`)**:
  - 7 diagram master & papan alur pengguna (termasuk papan siap impor ke Figma).
  - 24 layar skenario individual (`Screens_Individual/`) dan 17 layar kronologis sesuai kode aktual (`Start_To_End_Code_Accurate/`).

---

## 11. Catatan Teknis & Pengembangan Lanjutan

- **Penyimpanan PDF Berbasis Path**: Database menyimpan alamat berkas lokal (`FilePath`), bukan isi biner (BLOB), agar ukuran `perpustakaan.db` tetap kecil. Jika file PDF dipindahkan atau dihapus di Windows Explorer, aplikasi mendeteksinya lewat `File.Exists` dan menyarankan pemilihan ulang file lewat tombol **Ubah**.
- **Ruang Optimasi Masa Depan**:
  - Menghapus referensi paket `Guna.UI2.WinForms` dari `Secarik.csproj` karena tidak digunakan oleh UI aktual.
  - Menambahkan indeks sekunder SQLite (`Notes(EbookId)` dan `Ebooks(StatusBaca)`) serta mekanisme *dirty flag* pada `RebuildGraph()` untuk koleksi berskala ribuan buku.
  - Menambahkan fitur ekspor/impor cadangan database (`perpustakaan.db`) dan *rename* kategori secara atomik dalam transaksi.
