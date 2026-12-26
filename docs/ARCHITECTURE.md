# Secarik · Arsitektur dan perlindungan data

**Ruang lingkup** — Panduan untuk project Windows yang sudah ada. [PRD](PRD.md) menetapkan perilaku produk. [ZETTELKASTEN](ZETTELKASTEN.md) menjelaskan aturan identitas dan tautan. [TASKS](TASKS.md) menetapkan cara verifikasi.

## 1. Peta kode yang diperiksa

Temuan berikut berasal dari arsip Secarik-master.zip di percakapan. Cocokkan ulang dengan cabang kerja Antigravity sebelum menyunting. Versi HTML dan tampilan Windows dapat berbeda.

| Area | File atau simbol | Hal yang harus diperiksa sebelum perubahan |
|---|---|---|
| Solusi | AppSecarik.sln, Secarik/Secarik.csproj | Target net8.0-windows, WinForms, namespace AppPerpustakaan. Pertahankan dependensi Dapper, SQLite, Guna UI2, WebView2 dan Newtonsoft.Json yang digunakan project. |
| Navigasi | Form1, UC_MenuUtama, UC_Dashbord | Ejaan Dashbord mengikuti kode. Cek penggantian dan Dispose UserControl serta event AppEvents.DataChanged sebelum membuat header baru. |
| Tema | Theme.cs, CustomControls.cs, GrafikHtml.cs | Gunakan token bersama, RoundedPanel, NavButton dan komponen lokal. Sinkronkan warna CSS pada grafik. |
| Buku | UC_Koleksi, FormBuku, FormPembaca, WebViewHelper | Pertahankan dialog metadata, drag-and-drop, pengelolaan status, jendela pembaca nonmodal dan fallback. |
| Editor | UC_Catatan.cs dan Designer, Models.cs | Ada pemilih tautan, chip korelasi dan NoteLinkHelper. Pertahankan jalur baca catatan lama. |
| Data | DatabaseHelper.cs | Inisialisasi, query dan transaksi. Basis data default di `%LOCALAPPDATA%/Secarik/perpustakaan.db`. Jangan pakai database pribadi untuk tes. |
| Analitik | UC_Target, UC_Grafik, GrafikHtml | Statistik dan graf berbeda cakupan waktu. Jaga filter lama. |
| Pengaturan | UC_Setting, UC_About | Pertahankan kelola kategori, lokasi data, dan informasi aplikasi. |

## 2. Empat risiko yang perlu diselesaikan

1. **Kepemilikan catatan.** Dalam ZIP, Notes.EbookId terhubung dengan ON DELETE CASCADE. Mengubah dialog konfirmasi saja masih memungkinkan penghapusan catatan oleh SQLite. Migrasikan kepemilikan sebelum mengaktifkan perilaku hapus buku baru.
2. **Catatan mandiri tidak terlihat.** GetNotes memakai INNER JOIN ke Ebooks. RebuildGraph melewati catatan yang tidak memiliki node buku. Ubah query daftar, ringkasan, filter dan graf agar dimulai dari catatan. Gunakan sumber sebagai relasi opsional. Hindari penggandaan baris ketika ada banyak sumber.
3. **Identitas tautan.** NoteLinkHelper.ResolveTarget dapat mengambil kandidat pertama. SyncNoteLinksInternal menghapus lalu membentuk ulang semua pasangan dari teks. Setelah migrasi, jadikan referensi berbasis ID sebagai acuan. Jangan sampai inisialisasi atau pembangunan graf menimpa hasil pemilihan pengguna.
4. **Arah graf.** Kode lama mengurutkan pasangan node untuk menghindari garis bolak-balik. Simpan dan tampilkan dua arah bila masing-masing ditulis secara eksplisit. Backlink merupakan hasil baca relasi, tanpa menciptakan arah tambahan.

## 3. Rancangan target, belum diterapkan

Alur penyimpanan yang disarankan adalah kontrol WinForms → validasi catatan → transaksi SQLite → commit → notifikasi perubahan → pembaruan tampilan. Pisahkan kode presentasi, aturan domain dan query dengan mengikuti pola project. Nama struktur di bawah dapat disesuaikan setelah audit.

| Entitas | Invarian |
|---|---|
| Notes | ID stabil, jenis, judul, isi, tanggal buat dan ubah, penanda favorit. Catatan dapat berdiri sendiri. Simpan format isi secara eksplisit untuk membedakan teks lama dan konten berformat. |
| NoteSources | ID rujukan, NoteId, EbookId aktif yang boleh kosong, identitas dan salinan metadata sumber, halaman serta kutipan opsional. Saat buku dihapus, kosongkan rujukan aktif dan pertahankan riwayat. |
| Penyebutan tautan | Setiap kemunculan menyimpan identitas tujuan dan label. Bisa berupa token terstruktur atau data pendamping yang mengikuti perubahan teks. Jangan hanya menyimpan posisi karakter tanpa memperbaruinya ketika teks disunting. |
| NoteLinks | Pasangan unik (SourceNoteId, TargetNoteId). Sediakan indeks arah balik. Hubungan diperbarui bersama isi catatan, termasuk ketika tautan terakhir dihapus. |
| Tags dan NoteTags | Normalisasi untuk pemeriksaan duplikat, pertahankan ejaan tampilan. Kategori buku tetap terpisah dari tag catatan. |
| Draf | Punya kunci draf sendiri untuk catatan baru, referensi catatan jika ada, waktu, dan versi dasar. Pulihkan tanpa menimpa versi tersimpan. |
| Projects dan ProjectNotes | Keanggotaan memakai ID catatan dan posisi per proyek. Arsip atau penghapusan proyek tidak menghapus catatan. |
| Nodes dan Edges | Data turunan yang dapat dibangun ulang dari pustaka, catatan dan relasi. ID node untuk visualisasi tidak dipakai sebagai identitas catatan. |

Gunakan parameter pada query nilai pengguna. Escape teks di WebView2 dan izinkan hanya format konten lokal yang didukung. Hindari menjalankan markup aktif dari input pengguna. Pertahankan versi teks lama yang bisa dipulihkan hingga pembacaan dan penulisan format baru teruji. Jangan menyalin innerHTML prototipe langsung ke database produksi.

## 4. Urutan migrasi dan pemulihan

1. Arahkan test harness ke folder sementara. Verifikasi lokasi sebelum menjalankan operasi tulis. Inventarisasi skema, versi, trigger, indeks, dan perilaku kunci asing. Catat jumlah dan ID buku, catatan, kategori, target, tautan serta sumber.
2. Gunakan mekanisme backup SQLite yang konsisten untuk database aktif. Hindari sekadar menyalin berkas utama ketika masih ada transaksi WAL. Uji pemulihan di lokasi terpisah. PDF eksternal tidak ikut tercadangkan.
3. Terapkan migrasi berversi dalam transaksi. Jika perlu, bangun pengganti tabel yang aman dan salin data secara eksplisit. Pertahankan ID lama dan seluruh tabel yang merujuknya. Jangan menghapus tabel induk selama relasi lama masih dapat memicu cascade. Hentikan proses jika pemetaan belum aman.
4. Ubah setiap catatan lama menjadi Referensi. Pertahankan isi, judul, tanggal, dan metadata buku. Catat konflik sumber atau tautan ambigu untuk ditinjau. Jangan memilih judul pertama secara otomatis. Jalankan migrasi sebelum sinkronisasi lama dapat menimpa tautan.
5. Cocokkan ID, jumlah, teks dan sumber. Jalankan pemeriksaan integritas dan kunci asing. Jika ada selisih yang tidak dijelaskan, rollback dan simpan cadangan. Jika cocok, perbarui versi skema dan commit. Ulangi startup untuk menguji idempotensi.
6. Uji kegagalan di tengah migrasi dan pemulihan salinan rusak. Untuk pemulihan aktual, validasi di lokasi sementara, cadangkan versi aktif, minta konfirmasi pengguna, tutup koneksi lalu ganti secara aman. Tolak skema lebih baru yang tidak dimengerti aplikasi.

## 5. Batas tanggung jawab UI

- Sebelum mengganti halaman, panggil pemeriksaan draf aktif. Tunda pelepasan kontrol sampai pengguna memutuskan atau penyimpanan berhasil.
- Mode Fokus memakai editor yang sama. Hindari memuat ulang teks saat sekadar menyembunyikan panel. Perbarui daftar dan hitungan sesudah commit tanpa mengubah kursor.
- Pasang dan lepaskan event handler secara berpasangan. Buang resource GDI+ milik kontrol. Ikuti pola Theme.IsDesignMode dan Theme.S pada kode yang ditemukan.
- Tampilkan WebView2 lokal untuk pembaca dan graf. Siapkan jalur manual untuk halaman PDF. Uji perilaku WebView2 pada Windows sebelum menjanjikan pemulihan posisi.
- Tombol Cadangkan dan Pulihkan harus menjelaskan isi cadangan. Pesan gagal harus menyebut tindakan pemulihan tanpa mencetak isi catatan atau jalur pribadi ke log.

Lihat [langkah build dan pengujian](TASKS.md#verifikasi-di-windows). Setiap perubahan skema perlu catatan migrasi, bukti rollback dan bukti restore.
