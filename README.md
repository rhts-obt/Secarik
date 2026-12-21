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

Aplikasi ini menggunakan arsitektur **Single-Shell Desktop Hybrid** yang menggabungkan antarmuka native **.NET 8.0 Windows Forms** (dengan 8 kontrol GDI+ buatan sendiri) dan **Microsoft Edge WebView2** tersemat untuk pembaca PDF serta visualisasi grafik *offline*.

---

## 2. Fitur Utama

### Beranda / Dashboard (`UC_Dashbord`)
- Menampilkan **4 kartu metrik ringkasan**: Total Buku (beserta rincian belum dibaca & referensi), Sedang Dibaca, Selesai (terhubung dengan progres target tahun berjalan), dan Jumlah Catatan.
- Menampilkan tabel **8 buku terbaru** yang ditambahkan ke perpustakaan.
- Tombol pintas **Tambah Buku** langsung dari beranda.

### Koleksi Buku & Pembaca PDF (`UC_Koleksi`, `FormBuku`, `FormPembaca`)
- **Tambah & Ubah Buku (`FormBuku`)**:
  - Mendukung tarik-lepas (*drag & drop*) berkas `.pdf` maupun dialog jelajah file lokal.
  - Otomatis mengisi judul buku dari nama file (mengubah `_` menjadi spasi) apabila kotak judul masih kosong.
  - Metadata katalog lengkap: Judul, Penulis (mendukung banyak penulis dipisah koma `,` atau titik koma `;`), Tahun Terbit (`1000` s.d. tahun depan), Penerbit, ISBN, Kategori, Status Baca, Label/Tag Topik, dan Sinopsis.
- **Pencarian & Filter Real-Time**:
  - Pencarian instan lintas 5 kolom sekaligus (`Judul`, `Penulis`, `Tags`, `ISBN`, `Penerbit`).
  - Filter berdasarkan **Kategori** dan **Status Baca** (`Belum Dibaca`, `Sedang Dibaca`, `Selesai`, `Referensi`).
- **Ubah Status Cepat & Hapus**:
  - Menu *pop-up* (`ContextMenuStrip`) untuk mengganti status baca dengan sekali klik.
  - Pintasan keyboard `Delete` pada baris tabel (menghapus buku otomatis menghapus catatan terkait via `ON DELETE CASCADE` setelah konfirmasi).
- **Pembaca PDF Tersemat (`FormPembaca`)**:
  - Klik dua kali baris buku atau klik tombol **Baca** untuk membuka jendela pembaca PDF **non-modal** (bisa dibuka berdampingan dengan jendela utama sambil menulis catatan).
  - Status buku `Belum Dibaca` otomatis naik menjadi `Sedang Dibaca` saat pertama kali dibuka.
  - Dilengkapi *fallback* otomatis ke pembaca PDF bawaan Windows apabila WebView2 Runtime tidak tersedia.

### Catatan Membaca Terintegrasi (`UC_Catatan`)
- Tata letak **Split-View Master–Detail**: formulir tulis/sunting catatan di sisi kiri, tabel daftar catatan di kanan atas, dan panel pratinjau baca *read-only* di kanan bawah.
- **Filter Berjenjang**: memilih kategori otomatis menyaring daftar buku pada dropdown pilihan buku.
- Mendukung mode **Tambah**, **Ubah** (klik dua kali baris catatan atau tombol Ubah), serta **Hapus** (`Delete` / `Backspace`).

### Target Membaca Tahunan (`UC_Target` & Sidebar `Form1`)
- Menentukan target jumlah buku selesai per tahun (rentang valid `1–1000`, tersimpan di tabel `Settings`).
- Progres di halaman Target dan kartu **Target di Sidebar** diperbarui otomatis secara *real-time* (via `AppEvents.DataChanged`) setiap kali buku ditandai `Selesai`.
- Menghitung saran **laju baca bulanan (*reading pace*)** berdasarkan sisa buku dan sisa bulan berjalan, dilengkapi tabel daftar buku yang selesai tahun ini.

### Statistik Koleksi & Knowledge Graph Interaktif (`UC_Grafik` + `GrafikHtml`)
- Berjalan **100% offline** di dalam `WebView2` tanpa CDN maupun server lokal.
- **Tab Statistik**:
  - Filter periode: `Bulan Ini`, `Tahun Ini`, dan `Semua Waktu`.
  - Kartu ringkasan, grafik batang horizontal *Status Bacaan* & *Buku per Kategori*, serta diagram batang SVG *Aktivitas per Bulan* (12 bulan terakhir: buku ditambahkan vs. selesai).
- **Tab Knowledge Graph**:
  - Kanvas interaktif 2D dengan simulasi fisika **Force-Directed** (gaya tolak-menolak Coulomb, pegas Hooke, gravitasi pusat, dan *simulated annealing*).
  - Memetakan 4 tipe simpul beserta warnanya: **Buku** (`#1E4D3B`), **Penulis** (`#B85D3B`), **Kategori** (`#B58B2A`), dan **Catatan** (`#5F7A8A`).
  - Buku dengan penulis atau kategori yang sama otomatis terhubung dalam satu klaster; mendukung *hover* sorotan relasi + *tooltip* serta *drag* simpul.

### Pengaturan & Tentang Aplikasi (`UC_Setting`, `UC_About`)
- **Kelola Kategori**: tambah kategori baru (validasi unik *case-insensitive*) dan hapus kategori (menghapus kategori hanya mereset kolom `Kategori` buku terkait menjadi kosong tanpa menghapus bukunya).
- **Akses Database Lokal**: menampilkan lokasi penuh berkas `perpustakaan.db` dan tombol pintas untuk membukanya langsung di Windows File Explorer.
- **Tentang Aplikasi**: ringkasan versi (`v1.4`) dan panduan singkat 4 pilar fitur utama.

---

## 3. Tampilan & Sistem Desain

Seluruh antarmuka mengusung tema **"Warm Paper & British Library"** yang didefinisikan terpusat pada `Secarik/Theme.cs` dan direplikasi ke CSS pada `Secarik/GrafikHtml.cs` agar tampilan native WinForms dan WebView2 menyatu mulus:

| Token | Warna HEX | Peran Visual |
| :--- | :--- | :--- |
| `Canvas` | `#FBF9F5` | Latar halaman utama (kertas krem hangat) & kanvas graf |
| `Sidebar` | `#F2EFE9` | Latar navigasi samping, header tabel, dropzone PDF |
| `Surface` | `#FFFFFF` | Kartu, kotak input, baris ganjil tabel |
| `Primary` | `#1E4D3B` | British Library Green — warna merek, tombol utama, status *Selesai* |
| `Accent` | `#B85D3B` | Terracotta — status *Sedang Dibaca*, target 100%, simpul Penulis |
| `Ink` / `Muted` | `#23201D` / `#6E675F` | Teks utama (espresso) dan teks sekunder / *Belum Dibaca* |
| `Danger` | `#A03028` | Aksi destruktif (Hapus Buku, Catatan, Kategori) |
| `Slate` | `#5F7A8A` | Status *Referensi*, kartu catatan, simpul Catatan |

**Tipografi & Kontrol Kustom (`CustomControls.cs`)**:
- Tipografi menggunakan `Georgia` (judul editorial & metrik), `Segoe UI` (teks UI & tabel), dan `Consolas` (angka rata kolom).
- Seluruh kontrol UI dibangun mandiri berbasis GDI+ dengan *double-buffering* dan *High-DPI scaling* (`Theme.S`): `RoundedPanel`, `RoundedButton`, `NavButton`, `TabButton`, `InputBox`, `InputCombo`, `StatCard`, dan `SlimProgress`.

---

## 4. Arsitektur Sistem

Secarik menerapkan **2-Tier Embedded Desktop Architecture** yang berjalan sepenuhnya di dalam satu proses desktop lokal:

```mermaid
flowchart LR
    subgraph UI["Tier 1: Presentation Layer (WinForms + WebView2)"]
        F1["Form1 (Single-Shell + Sidebar)"]
        UC["UserControls (Dashboard, MenuUtama 4 Tab, Setting, About)"]
        DLG["FormBuku (Modal) & FormPembaca (Non-Modal WebView2)"]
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

Setiap koneksi di `DatabaseHelper.OpenConnection()` selalu menjalankan `PRAGMA foreign_keys = ON;`. Skema terdiri atas **6 tabel**:

```mermaid
erDiagram
    Ebooks ||--o{ Notes : "ON DELETE CASCADE"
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
- **Transaksi ACID**: pembangunan ulang tabel turunan `Nodes` dan `Edges` (`RebuildGraph`) dibungkus dalam satu transaksi SQLite agar atomik dan cepat.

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
    ├── Models.cs                       # 11 model POCO/DTO & event bus AppEvents
    ├── DatabaseHelper.cs               # DAL SQLite + Dapper + RebuildGraph
    ├── Theme.cs                        # Token warna, font, DPI scaling, helper grid/tanggal
    ├── CustomControls.cs               # 8 kontrol UI kustom berbasis GDI+
    ├── WebViewHelper.cs                # Shared CoreWebView2Environment
    ├── GrafikHtml.cs                   # Generator HTML/SVG/Canvas offline + fisika graf
    ├── Form1.cs (+ Designer/resx)      # Jendela utama Single-Shell & sidebar
    ├── FormBuku.cs (+ resx)            # Dialog modal Tambah/Ubah Buku (layout terprogram)
    ├── FormPembaca.cs (+ resx)         # Jendela non-modal pembaca PDF WebView2
    ├── UC_Dashbord.cs (+ Designer)     # Beranda (4 StatCard + 8 buku terbaru)
    ├── UC_MenuUtama.cs (+ Designer)    # Kontainer 4 tab dengan TabButton kustom
    ├── UC_Koleksi.cs (+ Designer)      # Tab 1: Katalog buku, cari/filter, baca PDF
    ├── UC_Catatan.cs (+ Designer)      # Tab 2: Catatan split-view Master–Detail
    ├── UC_Target.cs (+ Designer)       # Tab 3: Target baca tahunan & reading pace
    ├── UC_Grafik.cs (+ Designer)       # Tab 4: Host WebView2 Statistik & Knowledge Graph
    ├── UC_Setting.cs (+ Designer)      # Pengaturan kategori & folder database
    └── UC_About.cs (+ Designer)        # Informasi aplikasi v1.4 & 4 pilar fitur
```

---

## 8. Peta Kode Cepat

Seluruh 18 berkas `.cs` utama telah dilengkapi header **Daftar Isi** dan pembatas bagian agar mudah ditelusuri:

| Ingin Mencari / Mengubah... | Berkas Tujuan |
| :--- | :--- |
| Startup aplikasi & penanganan error DB awal | `Secarik/Program.cs` |
| Struktur tabel SQLite, query CRUD, statistik, & `RebuildGraph` | `Secarik/DatabaseHelper.cs` |
| Struktur kelas data & sinkronisasi antar halaman (`AppEvents`) | `Secarik/Models.cs` |
| Palet warna, font, ukuran DPI, dan gaya `DataGridView` | `Secarik/Theme.cs` |
| Bentuk tombol, kartu, input, dropdown, atau progress bar | `Secarik/CustomControls.cs` |
| Navigasi sidebar & kartu target kiri | `Secarik/Form1.cs` |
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
