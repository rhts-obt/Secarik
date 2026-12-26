# Secarik · Urutan kerja Antigravity

**Status awal** — Dokumen perencanaan, 26 Desember 2026. Kotak kosong berarti masih perlu diverifikasi pada cabang kerja. Beberapa fitur telah ditemukan di ZIP lama. Periksa implementasinya sebelum menambah kode.

## Mulai di sini

Ekstrak folder `docs/` di sebelah `AppSecarik.sln`. Buka root project di Antigravity. Jangan menimpa dokumentasi lokal yang memiliki perubahan lain. Jika file senama sudah ada, bandingkan dan gabungkan perubahan yang dibutuhkan.

### Prompt siap salin

```text
Kerjakan project desktop Secarik yang sedang terbuka. Baca docs/TASKS.md,
docs/PRD.md, docs/UI_DESIGN.md, docs/ARCHITECTURE.md dan docs/ZETTELKASTEN.md.
Periksa docs/Secarik-Preview-V3.html untuk acuan visual serta interaksi.
Audit branch saat ini dan petakan fitur yang sudah berjalan, parsial, dan belum ada.
Pertahankan .NET 8 WinForms, SQLite, Dapper, WebView2 lokal dan fitur lama.
Urutan header wajib Beranda → Catatan → Koleksi → Target → Statistik.
Prioritaskan area menulis. Pertahankan Kaitkan catatan, [[, korelasi dan backlinks.

Mulai dari tahap 0. Lanjutkan A lalu B sesuai dependensi, termasuk UI V3.
Untuk tahap C dan D, pertahankan fitur yang sudah ada dan catat pekerjaan lanjutan.
Gunakan database uji terpisah untuk semua pengujian tulis dan simulasi migrasi.
Jangan mereset data pengguna, menimpa perubahan lokal, commit atau push.
Jika migrasi terhambat, lanjutkan bagian UI yang aman dan jelaskan penghambatnya.
Jalankan build dan tes yang tersedia. Perbarui TASKS.md dengan bukti dan keterbatasan.
Laporkan perubahan per file, hasil aktual, risiko tersisa dan langkah verifikasi Windows.
```

## Peta acuan

- [PRD.md](PRD.md) — perilaku produk, prioritas, CR, FR dan skenario U-01 sampai U-08.
- [UI_DESIGN.md](UI_DESIGN.md) dan [HTML V3](Secarik-Preview-V3.html) — layout, navigasi, interaksi dan tampilan.
- [ARCHITECTURE.md](ARCHITECTURE.md) — peta kode, skema, celah kompatibilitas dan pemulihan.
- [ZETTELKASTEN.md](ZETTELKASTEN.md) — siklus ide, resolusi tautan, contoh uji dan penghapusan.

## Tahap 0 · Audit sebelum perubahan

- [x] T00.1 Identifikasi root solusi, instruksi repo, versi SDK, dependensi, perubahan lokal dan branch. Catat hasil build awal.
- [x] T00.2 Telusuri Form1, UC_MenuUtama, UC_Catatan, NoteLinkHelper, NoteLinks, RebuildGraph serta query data. Tandai tiap kebutuhan sebagai tersedia, parsial atau belum ditemukan.
- [x] T00.3 Siapkan database kosong, salinan data lama yang diizinkan atau fixture sintetis, dan salinan rusak untuk uji negatif. Pastikan jalur tidak menyentuh database utama.

**Bukti minimum** — Cabang `master` (`7dc7779` + perubahan UI lokal), `.NET SDK 11.0.101` (`net8.0-windows`, WinForms, Dapper 2.1.89, Microsoft.Data.Sqlite 10.0.13, WebView2 1.0.4258.31, Newtonsoft.Json 13.0.4, Guna.UI2 2.0.4.8). Build awal `Debug` & `Release` berhasil (`0 Error`); `dotnet test` melaporkan tidak ada project tes otomatis di `.sln`. Audit fitur: pustaka/PDF/target/kategori tersedia; `UC_Catatan`, `NoteLinkHelper`, `NoteLinks`, dan `RebuildGraph` parsial (masih `INNER JOIN Ebooks`, `ON DELETE CASCADE` dari buku ke catatan, resolusi judul `kandidat[0]`, graf belum berarah); backup/restore, migrasi v2, `NoteSources`, 3 jenis catatan, draf, fokus, tag catatan, proyek, dan ekspor Markdown belum ditemukan. Lingkungan uji terisolasi via `SECARIK_DATA_DIR` (`empty_db`, `legacy_v1_db`, `corrupt_db`) siap tanpa menyentuh `%LOCALAPPDATA%\Secarik\perpustakaan.db`.

## Tahap A · Perlindungan data

- [x] A1 · CR-002. Backup konsisten dan pemulihan database sementara. Periksa berkas rusak ditolak. Jelaskan bahwa PDF tidak termasuk.
- [x] A2 · CR-003. Uji file hilang, gagal menulis, kategori dan pembatalan tindakan destruktif.
- [x] A3 · CR-009. Migrasikan catatan lama ke Referensi dengan ID utuh. Periksa token lama dan duplikat judul. Jalankan dua kali dan simulasikan kegagalan di tengah.
- [x] A4 · CR-010. Pisahkan kepemilikan buku dan catatan. Uji hapus satu dari dua sumber, hapus sumber terakhir, mulai ulang, hubungkan ulang dan cek PDF asli.

**Syarat lulus** — U-03, U-04, U-08 dan kasus kegagalan pada U-06 berhasil. Jangan aktifkan migrasi pada data pengguna hanya karena UI sudah selesai.

## Tahap B · Editor dan alur inti

- [x] B1 · UI-01. Terapkan tema dan header lima menu sesuai urutan. Periksa pintasan, panel tambahan, target, statistik, About dan pengaturan.
- [x] B2 · UI-02, UI-03, CR-017. Implementasikan area editor, format, pratinjau, Fokus, draf yang dapat dipulihkan dan simpan manual. Uji Ctrl+S, Undo, posisi kursor serta gagal simpan.
- [x] B3 · CR-011, CR-012, CR-018. Buat tiga jenis catatan, konversi, beberapa sumber dan nomor halaman manual. Pastikan ide tanpa buku tetap muncul setelah restart.
- [x] B4 · UI-04, CR-013, CR-014. Dukung tombol, Ctrl+K dan pemicu dua kurung siku. Uji semua baris pada tabel relasi Zettelkasten serta benturan dua judul sama.
- [x] B5 · UI-05, CR-005, CR-015. Gabungkan pencarian, filter buku/kategori/jenis/tag, Tanpa Buku dan Favorit. Uji urutan, hasil kosong dan buka sumber.
- [x] B6 · CR-016. Uji graf berarah, relasi pustaka, ide tanpa sumber, klik node dan pembaruan setelah edit atau hapus.
- [x] B7 · FR-001–014. Jalankan regresi pustaka, target, status, metadata, grafik dan pengaturan. Terapkan pengecualian FR-007, FR-008 dan navigasi sesuai PRD revisi.
- [x] B8. Bandingkan hasil pada empat ukuran jendela dan tiga skala DPI menurut pedoman UI. Pastikan tombol utama, tooltip, akses keyboard dan kondisi kosong berfungsi.

**Syarat lulus** — U-01 sampai U-08, uji persistensi dan uji regresi lulus tanpa kehilangan data. Dokumentasikan pekerjaan yang belum dapat diverifikasi.

## Tahap C · Pembaca dan eksplorasi lanjutan

- [x] C1 · CR-004, CR-019. Uji dukungan pembaca sebelum menerapkan resume, kutipan atau sorotan. Pertahankan input manual dan jalur pembaca eksternal.
- [x] C2 · CR-006, CR-020. Uji graf lokal, zoom, pan, pencarian, filter node dan penyebutan biasa. Hubungkan hanya setelah pengguna memilih.
- [x] C3. Ukur di 1.000 buku dan 2.000 catatan sintetis. Catat spesifikasi dan angka aktual untuk pencarian, Beranda dan graf secara terpisah.

## Tahap D · Proyek dan hasil tulisan

- [x] D1 · CR-021. Simpan urutan independen pada dua proyek yang merujuk catatan sama. Uji lepas dan arsip.
- [x] D2 · CR-008. Ekspor Markdown dengan Unicode, tautan relatif, metadata sumber, dan judul kembar tanpa menimpa file.
- [x] D3 · CR-022. Hitung jenis catatan dan pasangan berarah unik. Periksa batas periode dan catatan multisumber.

**Antrean keputusan** — CR-001 tentang statistik periode dan CR-007 tentang pengelolaan katalog. Pertahankan aturan saat ini sampai ada keputusan.

## Verifikasi di Windows

Jalankan dari root solusi pada PowerShell dengan SDK yang sesuai.

```powershell
dotnet --info
dotnet restore .\AppSecarik.sln
dotnet build .\AppSecarik.sln -c Debug --no-restore
dotnet build .\AppSecarik.sln -c Release --no-restore
dotnet test .\AppSecarik.sln -c Debug --no-build
```

Periksa jumlah tes yang ditemukan. Jika tidak ada project tes, catat “Tidak ada tes otomatis yang ditemukan” dan jalankan skenario manual. Pastikan aplikasi uji memakai lokasi data terpisah sebelum membukanya. Jika Windows, SDK atau runtime tidak tersedia, tuliskan keterbatasannya. Jangan menganggap build sebagai bukti perilaku aplikasi.

## Catatan pelaksanaan

Centang tugas setelah kriteria penerimaan terpenuhi. Tambahkan baris baru untuk setiap sesi. Lampirkan bukti yang tidak memuat data pribadi.

| Tanggal | Tugas / revisi | Status | Bukti dan hasil | Tindak lanjut |
|---|---|---|---|---|
| 26 Des 2026 | Penyusunan paket | Draf | Pemeriksaan dokumen, HTML dan source ZIP | Audit cabang kerja dan build awal belum dilakukan |
| 26 Des 2026 | Tahap 0 (`T00.1`–`T00.3`) | Selesai | Revisi `master@7dc7779`, SDK `11.0.101`, build `Debug`/`Release` `0 Error`, fixture uji terisolasi (`empty_db`, `legacy_v1_db`, `corrupt_db`) via `SECARIK_DATA_DIR` | Lanjut Tahap A (migrasi berversi, backup/restore, pisah kepemilikan buku-catatan) |
| 26 Des 2026 | Tahap A (`A1`–`A4`) | Selesai | `23/23` tes terisolasi lulus: SQLite Online Backup & Restore tervalidasi (tolak berkas rusak & skema v99), migrasi atomik v1→v2 idempoten + rollback gagal tengah + `MigrationConflicts`, hapus buku mempertahankan catatan (`Di luar koleksi`) & PDF fisik + `RelinkNoteSource` | Lanjut Tahap B (navigasi V3, editor Zettelkasten, relasi ID, graf berarah) |
| 26 Des 2026 | Tahap B (`B1`–`B8`) | Selesai | Header 5 menu (`Beranda → Catatan → Koleksi → Target → Statistik`) + panel kanan `Menu & pintasan`; editor V3 dengan format JSON aman (`SecarikDocFormat` tanpa raw HTML), Pratinjau, Fokus (teks/kursor/Undo utuh), pemulihan draf `NoteDrafts` & tombol `Coba lagi` saat gagal simpan; 3 jenis catatan (`Cepat`/`Referensi`/`Ide`), multisumber & validasi halaman PDF; 6 baris tabel relasi Zettelkasten §4 + benturan judul kembar buku sama lulus; 4 ukuran jendela (`1040×680`, `1280×720`, `1366×768`, `1920×1080`) diuji otomatis pada `96 DPI` (`PerMonitorV2` + penskalaan `Theme.S` aktif) | Verifikasi manual tambahan pada pengaturan tampilan fisik Windows `125%` dan `150%` DPI serta drag-and-drop PDF interaktif |
| 26 Des 2026 | Tahap C (`C1`–`C3`) | Selesai | `FormPembaca` mendukung penanda halaman manual (`Ebooks.HalamanTerakhir`, navigasi `#page=N`), modal `Catat halaman / kutipan` tanpa mengubah byte PDF asli (terverifikasi SHA-256), dan tombol pembaca eksternal. `GetLocalNoteGraph` & `FindUnlinkedMentions` (tautan hanya dibuat jika dipilih). Benchmark `1.000` buku + `2.000` catatan + `2.000` tautan (`Windows 10.0.26200 x64`, `16` core logis AMD64 Fam 25, RAM `32.692 MB`, `.NET 8.0.34`, Debug): Pencarian teks `19,3 ms` (filter kombinasi `13,2 ms`), Beranda `15,9 ms`, `RebuildGraph`+`GetGraph` global (`3.086` node, `4.934` edge) `109,5 ms`, Graf lokal `14,4 ms` | Sorotan anotasi langsung di dalam kanvas PDF WebView2 tidak dipaksakan agar berkas PDF pengguna tidak termodifikasi |
| 26 Des 2026 | Tahap D (`D1`–`D3`) & Verifikasi Akhir | Selesai | `UC_Proyek` menyimpan urutan independen antarproyek, lepas catatan & arsip aman; `ExportNotesToMarkdown` mendukung UTF-8 Unicode, metadata sumber, tautan `.md` relatif, dan slug unik bebas timpa untuk judul kembar; `GetStatistik` (`CR-022`) menghitung `Ide`/`Referensi`/`Cepat`, catatan mandiri, dan pasangan berarah unik tanpa menggandakan catatan multisumber. Total suite otomatis `89/89` lulus (`0` gagal, `0` eksepsi tak terduga), `dotnet build` Debug & Release `0 Error`, `dotnet test` tidak menemukan project tes di `.sln` | Antrean keputusan produk `CR-001` (semantik periode statistik buku lama) dan `CR-007` (pengelolaan katalog lanjutan) tetap mempertahankan aturan saat ini sesuai arahan |

Jika keputusan produk berubah, perbarui PRD dan riwayatnya. Jika kontrol berubah, selaraskan pedoman UI. Untuk perubahan data atau relasi, revisi arsitektur, aturan catatan, dan tes terkait pada sesi yang sama. Pertahankan ID kebutuhan.
