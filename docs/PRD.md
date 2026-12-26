# SECARIK — Kumpulan Ilmu & Catatan Riset

**PRD 2.1 · Draf implementasi untuk desain V3 · 26 Desember 2026**

Secarik adalah aplikasi desktop untuk membaca PDF, menulis gagasan, dan menemukan kembali hubungan antargagasan. **Prioritas desain adalah ruang menulis.** Pengguna dapat membuat catatan meski koleksinya masih kosong.

## Cara menggunakan paket ini

Mulai dari [TASKS.md](TASKS.md) untuk urutan kerja dan prompt Antigravity. Baca [UI_DESIGN.md](UI_DESIGN.md) bersama [preview V3](Secarik-Preview-V3.html). Gunakan [ZETTELKASTEN.md](ZETTELKASTEN.md) untuk aturan tautan dan [ARCHITECTURE.md](ARCHITECTURE.md) untuk pemetaan kode serta migrasi.

| Saat ada perbedaan | Keputusan untuk implementasi |
|---|---|
| Navigasi di PRD lama dan HTML | Gunakan **Beranda → Catatan → Koleksi → Target → Statistik** sesuai revisi pengguna. Pertahankan akses fungsi lama lewat menu tambahan. |
| Data sesi HTML dan aplikasi Windows | HTML memberi acuan visual. Aplikasi menyimpan data sebenarnya di SQLite. Angka, tanggal, profil, dan isi contoh tidak dijadikan data produksi. |
| Fitur prototipe yang belum tersedia di Windows | Ikuti tahap pengiriman di bagian 7. Pertahankan fungsi yang sudah ada di cabang proyek aktual. |
| Perilaku lama dan perlindungan data | Prioritaskan CR-009 dan CR-010. Jangan menghapus catatan bersama buku. Perubahan tersebut membutuhkan migrasi teruji. |

### Tambahan kebutuhan antarmuka

| ID | Kebutuhan | Kriteria penerimaan |
|---|---|---|
| UI-01 | Navigasi V3 | Lima menu utama mengikuti urutan di atas, tujuan dan indikator aktif benar. Proyek, Graf, Favorit, Kotak Masuk, Pengaturan dan Tentang tetap dapat ditemukan. |
| UI-02 | Editor sebagai pusat halaman | Daftar memakai sekitar seperempat ruang pada desktop. Mode Fokus menjaga draf, pilihan teks, posisi gulir, dan riwayat pembatalan. |
| UI-03 | Pratinjau dan format | Pengguna dapat melihat hasil tanpa menyunting, membuka tautan, lalu melanjutkan mengetik. Format dasar dan tautan tetap utuh setelah simpan dan buka ulang. |
| UI-04 | Panel relasi | Tombol Kaitkan catatan dan pemicu `[[` menuju pemilih yang sama. Korelasi terdeteksi dan Backlinks menampilkan jumlah pasangan unik serta bisa dilipat. |
| UI-05 | Pintasan dan penanda | Favorit berlaku per catatan. Pintasan Favorit, daftar tag, dan Kotak Masuk membuka hasil sesuai data nyata. |

| Atribut | Rincian |
|---|---|
| Cakupan | Perpustakaan PDF pribadi, aktivitas membaca, dan pencatatan dengan metode Zettelkasten |
| Dasar | PRD 1.0 hasil audit 15 Desember 2026 dan ringkasan metode dalam `ztl.md` |
| Platform | Windows, C# / .NET 8, WinForms, SQLite + Dapper, WebView2 dan aset lokal |
| Versi aplikasi | v1.4 sesuai label About dalam audit lama. Versi rilis berikutnya belum ditentukan. |
| Status | Semua perubahan merupakan usulan. Dokumen ini tidak menyatakan bahwa implementasi atau pengujian sudah selesai. |

## 1. Keputusan produk yang diusulkan

**Pengguna tetap bisa membuka PDF dan menyimpan catatan seperti biasa.** Ketika menemukan gagasan yang ingin dipakai kembali, pengguna dapat membuat catatan mandiri, menautkannya ke beberapa sumber, lalu membukanya kembali dari catatan lain.

Perubahan utama ada pada kepemilikan catatan. Selama ini setiap catatan melekat pada satu buku. Dalam rancangan baru, catatan memiliki identitas sendiri. Buku menjadi salah satu sumber yang dapat dirujuk. Menghapus buku dari koleksi tidak ikut menghapus catatannya.

### Siapa yang dibantu?

| Pengguna sasaran | Kebutuhan | Hasil yang diharapkan |
|---|---|---|
| Pembaca koleksi pribadi | Melanjutkan kebiasaan membaca tanpa mempelajari metode baru | Buka buku, catat, ubah status, dan lihat target melalui jalur lama |
| Mahasiswa | Menghubungkan konsep dari dua mata kuliah | Temukan keterkaitan ide dan telusuri kembali halaman asalnya |
| Penulis atau peneliti | Menyusun bahan tulisan dari beberapa sumber | Gunakan ulang catatan dalam beberapa kerangka tanpa menggandakan teks |

### Batas pengembangan

- **Rilis awal** mencakup perlindungan data, catatan mandiri, referensi buku dan halaman secara manual, tautan dua arah melalui tautan balik, pencarian, serta hubungan antarcatatan pada graf.
- **Tahap berikutnya** mencakup pengambilan kutipan dari PDF, graf lokal, proyek dan ekspor. Rincian ada di bagian 7.
- AI, sinkronisasi cloud, akun, kolaborasi, OCR, EPUB, pemindahan platform, dan pengelolaan tugas tim berada di luar cakupan dokumen ini.

## 2. Pengalaman pengguna

### Contoh dari membaca hingga menemukan ide

1. Mahasiswa membuka buku Sistem Operasi dan menyimpan catatan **FCFS** dengan nomor halaman PDF 42.
2. Dari catatan itu ia memilih **Buat ide terkait**, memberi judul **Urutan kedatangan menentukan urutan layanan**, lalu menjelaskan konsep tersebut dengan bahasanya sendiri. Catatan FCFS tetap utuh.
3. Ia mengetik `[[Queue` dan memilih catatan dari buku Struktur Data. Ia menulis alasan hubungan tersebut, misalnya “FCFS melayani proses yang datang lebih dulu, seperti operasi keluar pada Queue.”
4. Saat membuka **Queue**, ia melihat ide tadi di **Ditautkan dari**. Ia bisa kembali ke FCFS dan membuka sumbernya.
5. Pada tahap proyek, ia memasukkan ide yang sama ke kerangka makalah dan bahan presentasi. Perubahan isi cukup dilakukan sekali.

### Penempatan fitur

Gunakan header horizontal sesuai UI-01. Hilangkan duplikasi tab utama saat pengguna berpindah halaman. Gunakan bahasa Indonesia serta tema Warm Paper & British Library. Pengguna tidak perlu mengaktifkan mode khusus.

| Lokasi | Perilaku yang diusulkan |
|---|---|
| Beranda | Pertahankan ringkasan dan target. Tambahkan tindakan Catat Cepat dan jumlah catatan yang belum diproses. |
| Koleksi Buku | Pertahankan pencarian, filter, metadata, dan akses Baca. Sediakan akses ke catatan buku terpilih. |
| Catatan Membaca | Tampilkan Semua, Kotak Masuk, Referensi, dan Ide sebagai filter. Buka dari buku untuk mengisi sumber otomatis. Buka dari menu untuk menulis tanpa buku. |
| Editor | Utamakan judul dan isi. Tombol Tautkan dan pintasan `[[` membuka pemilih yang sama. Sumber, Tautan Keluar dan Ditautkan dari dapat diciutkan. |
| Mode Fokus | Sembunyikan daftar dan panel tambahan. Saat keluar, pertahankan teks, posisi kursor, dan catatan aktif. |
| Target Membaca | Pertahankan hitungan buku selesai. Aktivitas menulis tidak menambah progres membaca. |
| Grafik Statistik | Pertahankan Statistik dan Knowledge Graph. Sediakan filter untuk kembali ke tampilan relasi pustaka lama. |
| Pengaturan | Pertahankan kategori dan akses folder basis data. Tambahkan Cadangkan dan Pulihkan. |

### Jenis dan siklus catatan

| Bentuk | Syarat simpan | Tindakan berikutnya |
|---|---|---|
| Cepat | Isi bermakna, judul opsional. Gunakan baris pertama sebagai judul tampilan jika kosong. | Tinjau di Kotak Masuk, ubah menjadi Referensi atau Ide, atau hapus dengan konfirmasi. |
| Referensi | Judul, isi, dan sedikitnya satu buku saat dibuat. Halaman dan kutipan opsional. | Buka sumber, tambah sumber, atau buat ide terkait. |
| Ide permanen | Judul dan isi. Sumber serta tautan opsional. | Tulis satu gagasan dengan bahasa sendiri dan hubungkan dengan catatan lain. |
| Proyek | Nama proyek dan urutan rujukan. Kerangka boleh kosong. | Tambahkan catatan atau draf khusus proyek. Arsipkan saat selesai. |

Satu ide per catatan adalah panduan menulis. Aplikasi tidak membatasi panjang teks. Kotak Masuk tidak menghapus catatan secara otomatis. Konversi mempertahankan ID, sedangkan **Buat ide terkait** menghasilkan ID baru dan hubungan ke catatan asal. Proyek berfungsi sebagai wadah agar satu catatan bisa dipakai di banyak tempat.

## 3. Kompatibilitas dengan SECARIK sebelumnya

Lampiran A memuat 14 kebutuhan asli beserta acuan kode. Perilaku asli tetap menjadi acuan pengujian kecuali pada bagian yang secara eksplisit diubah di bawah ini.

| ID lama | Dampak pada versi usulan |
|---|---|
| FR-001, FR-010 | Hitung setiap catatan tersimpan satu kali, termasuk yang tanpa buku. Banyak sumber tidak menggandakan hitungan. Draf yang belum disimpan tidak dihitung. Pertahankan aturan periode lama sampai CR-001 diputuskan. |
| FR-002–006, FR-009, FR-012–014 | Pertahankan fungsi lama, termasuk empat status bacaan, pembaca eksternal, target, kategori dan semua tujuan navigasi. Posisi menu mengikuti UI-01. Perubahan struktur penyimpanan mengikuti CR-009. |
| FR-007 | **Ganti penghapusan berantai.** Konfirmasi hanya menghapus entri buku dan relasi aktifnya. Pertahankan PDF fisik, catatan dan riwayat sumber. |
| FR-008 | Pertahankan alur memilih kategori dan buku. Tambahkan jalur tanpa buku serta pengecualian judul untuk Catatan Cepat. |
| FR-011 | Pertahankan relasi pustaka dan interaksi lama. Tambahkan relasi antarcatatan dan dukung catatan tanpa buku. |

## 4. Kebutuhan baru dan kriteria penerimaan

Semua CR berikut berstatus **usulan**. P0 melindungi data, P1 mendukung alur inti, P2 memperluas pemakaian. Tahap pengiriman ditentukan di bagian 7.

| ID | Prioritas | Kebutuhan | Kriteria penerimaan |
|---|---|---|---|
| CR-009 | P0 | Migrasi catatan lama dengan aman | Setiap catatan lama menjadi Referensi dengan judul, isi, tanggal dan buku yang sama. Migrasi kedua tidak menggandakan data. Kegagalan membatalkan seluruh perubahan. |
| CR-010 | P0 | Pisahkan penghapusan buku dari penghapusan catatan | Dialog menyebut jumlah catatan terdampak. Batal tidak mengubah data. Setelah konfirmasi dan mulai ulang, sumber bertanda “Di luar koleksi”, catatan dan sumber lain tetap tersedia. |
| CR-011 | P1 | Catatan Cepat dan Kotak Masuk | Pengguna dapat menyimpan isi tanpa judul atau buku. Isi berupa spasi ditolak. Konversi yang berhasil mengeluarkan catatan dari Kotak Masuk tanpa mengganti ID. |
| CR-012 | P1 | Ide mandiri dan beberapa referensi | Ide bisa dibuat saat koleksi kosong. Satu catatan dapat merujuk dua buku atau dua halaman berbeda dari buku yang sama. Melepas satu rujukan tidak mengubah rujukan lain. |
| CR-013 | P1 | Tautan internal dari tombol atau `[[` | Pencarian menampilkan judul, cuplikan dan sumber untuk membedakan judul sama. Pilih target lama atau buat ide baru. Membatalkan pemilih mempertahankan teks semula. |
| CR-014 | P1 | Tautan balik otomatis | Jika A menautkan B dua kali, B menampilkan A sekali. Menghapus satu kemunculan mempertahankan hubungan. Menghapus yang terakhir menghilangkannya. Mengganti judul B tidak memutus tautan. |
| CR-015 | P1 | Tag dan penelusuran catatan | Gabungkan pencarian judul atau isi dengan filter jenis, buku, kategori dan tag. Filter Tanpa Buku menemukan ide mandiri. Mengosongkan filter mengembalikan daftar lengkap. |
| CR-016 | P1 | Graf pengetahuan terhubung | A ke B menghasilkan satu panah meskipun disebut berulang. Tautan balik tidak menambah panah kedua. Relasi lama tetap tampil dan membuka node catatan menuju isi yang tepat. |
| CR-017 | P1 | Draf otomatis dan Mode Fokus | Draf dapat dipulihkan setelah aplikasi ditutup mendadak. Batalkan Edit mengembalikan versi tersimpan setelah konfirmasi. Kegagalan simpan mempertahankan teks dan menyediakan Coba Lagi. |
| CR-018 | P1 | Rujukan PDF | Terima nomor halaman PDF mulai dari 1. Tolak nomor di luar batas jika jumlah halaman diketahui. Jika navigasi tepat tidak tersedia, tampilkan nomor halaman dan buka buku dengan pembaca yang tersedia. |
| CR-019 | P2 | Sorotan dan kutipan | Bila pembaca mendukung seleksi, simpan teks terpilih, buku dan halaman tanpa menulis ke PDF. Bila seleksi tidak tersedia, sediakan input manual. |
| CR-020 | P2 | Graf lokal dan penyebutan tanpa tautan | Tampilkan tetangga langsung masuk dan keluar. Penyebutan judul dalam teks biasa hanya menjadi tautan setelah pengguna memilih target. |
| CR-021 | P2 | Proyek dan kerangka tulisan | Satu ide dapat ditempatkan di dua proyek. Urutan disimpan per proyek. Melepas atau mengarsipkan proyek mempertahankan seluruh catatan asli. |
| CR-022 | P2 | Statistik pengetahuan | Tampilkan jumlah ide, referensi dan pasangan tautan berarah unik. Bedakan total seluruh waktu dari catatan baru pada periode terpilih. |

## 5. Aturan data dan pemulihan

- **Identitas.** Gunakan ID tetap untuk buku dan catatan. Judul dapat sama atau berubah. Simpan target tautan berdasarkan ID. Teks biasa yang menyerupai judul tidak membuat hubungan otomatis.
- **Sumber.** Setiap rujukan menyimpan identitas buku, salinan judul dan penulis, serta halaman dan kutipan bila tersedia. Bedakan buku yang dikeluarkan dari koleksi dengan PDF yang lokasinya berubah. Sediakan tindakan Hubungkan Ulang dengan pemilihan buku secara eksplisit.
- **Penghapusan terakhir.** Referensi yang kehilangan sumber aktif tetap dapat dibuka dan diedit. Tawarkan penyambungan ulang atau konversi menjadi Ide. Jangan mengaitkannya otomatis ke buku lain yang judulnya sama.
- **Hapus catatan.** Tampilkan jumlah tautan masuk dan proyek terdampak sebelum konfirmasi. Pertahankan teks sebutan pada catatan lain sebagai teks biasa. Hapus relasi aktif dan keanggotaan proyek terkait dalam satu transaksi.
- **Konsistensi.** Simpan perubahan isi dan relasi dalam satu transaksi. Hitung tautan balik dari relasi tersimpan. Graf bisa dibangun ulang dari data utama. Catatan tanpa hubungan tetap sah.
- **Pencadangan.** Cadangkan basis data sebelum migrasi. Sertakan metadata, target, catatan, draf, sumber, tag, tautan dan proyek yang tersedia. Jelaskan bahwa isi PDF eksternal tidak tercakup. Validasi hasil pemulihan di basis data sementara sebelum mengganti data aktif.
- **Pemutakhiran.** Periksa versi skema saat mulai. Cocokkan jumlah dan isi catatan, sumber, buku, kategori serta target sebelum dan sesudah migrasi. Jika gagal, pertahankan salinan lama dan tampilkan cara pemulihan. Hindari membuka skema baru dengan aplikasi lama.

## 6. Kualitas dan ukuran keberhasilan

| Aspek | Target pengujian yang diusulkan |
|---|---|
| Keutuhan data | Seluruh data lama yang diuji cocok setelah migrasi dan pemulihan. Tidak ada catatan hilang saat buku dihapus. |
| Kemudahan | Dalam uji tugas dengan lima pengguna sasaran, sedikitnya empat berhasil menyimpan ide tanpa buku, menautkan ide, dan kembali ke sumber tanpa panduan. |
| Respons | Pada 1.000 buku dan 2.000 catatan, target awal pencarian ≤500 ms dan Beranda ≤2 detik. Catat spesifikasi perangkat dan ukur graf secara terpisah. |
| Privasi | Alur inti berjalan tanpa akun, internet atau CDN. Isi catatan dan lokasi pribadi tidak masuk log. Tampilkan teks pengguna secara aman dalam HTML lokal. |
| Aksesibilitas | Pengguna dapat memilih tautan dengan keyboard dan menutup pemilih dengan Esc. Status memiliki label teks. Uji ukuran minimum 1040×680 dan DPI 100%, 125%, 150%. |

Angka di atas adalah sasaran evaluasi. Belum ada hasil pengukuran atau uji pengguna. Pengujian dapat dilakukan secara lokal tanpa telemetri.

## 7. Urutan pengembangan

| Tahap | Cakupan | Syarat untuk melanjutkan |
|---|---|---|
| A · Perlindungan data | CR-002, CR-003, CR-009, CR-010 | Pemulihan cadangan dan migrasi salinan lama berhasil. Menghapus buku tidak menghapus catatan. |
| B · Rilis awal Zettelkasten | CR-005, CR-011–018 | Alur membaca, mencatat, menautkan, menelusuri graf dan kembali ke sumber berhasil secara offline. |
| C · Membaca dan eksplorasi | CR-004, CR-006, CR-019, CR-020 | Uji kemampuan pembaca PDF, jalur manual dan kinerja graf sebelum mengaktifkan fitur terkait. |
| D · Menyusun tulisan | CR-008, CR-021, CR-022 | Ekspor Markdown mempertahankan teks, sumber dan tautan relatif antarberkas. Judul sama tidak menimpa berkas. |
| Antrean terpisah | CR-001, CR-007 | Tinjau definisi statistik periode serta kebutuhan pengelolaan kategori dan duplikat. |

**Batas keputusan teknis.** Rilis awal tidak bergantung pada pengambilan seleksi atau posisi halaman WebView2 secara otomatis. Pengguna dapat memasukkan halaman sendiri. Uji kemampuan pembaca internal sebelum menjanjikan navigasi halaman presisi, sorotan, atau pemulihan posisi baca.

## 8. Skenario uji sebelum rilis

| Uji | Langkah | Hasil yang harus diamati |
|---|---|---|
| U-01 · Instalasi baru | Putuskan internet, buka aplikasi dengan koleksi kosong, simpan ide dan buka kembali. | Ide tersedia, tanpa buku atau akun. |
| U-02 · Alur lama | Impor PDF, cari, baca, buat catatan dari buku, tandai selesai, lihat target dan statistik. | Metadata, catatan dan hitungan konsisten dengan Lampiran A serta perubahan bagian 3. |
| U-03 · Migrasi | Cadangkan basis data lama, migrasikan dua kali, lalu coba lagi pada salinan lain dengan simulasi kegagalan penulisan. | Tidak ada duplikasi. Kegagalan tidak menyisakan data setengah termigrasi. Cadangan dapat dipulihkan. |
| U-04 · Hapus buku | Tautkan satu ide ke buku A dan B. Batalkan penghapusan A, ulangi dan konfirmasi. Hapus B terakhir. | Pembatalan tidak mengubah apa pun. Rujukan B bertahan setelah A dihapus. Ide dan riwayat kedua sumber tetap ada setelah B dihapus. |
| U-05 · Identitas | Buat dua catatan berjudul sama. Tautkan yang kedua, ubah judul, lalu hapus target. | Tautan tetap menuju ID kedua sampai dihapus. Teks penyebutan bertahan dan tidak berpindah ke ID pertama. |
| U-06 · Gangguan | Simulasikan PDF hilang, WebView2 gagal dan basis data tidak dapat ditulis secara terpisah. | Tersedia tindakan memilih ulang lokasi, pembaca eksternal atau coba simpan lagi sesuai gangguan. Teks tidak hilang. |
| U-07 · Graf | Buat A ke B dan B ke A, tambah ide tanpa sumber, bangun ulang graf, lalu pilih tampilan pustaka. | Dua arah tampil benar, tidak ada relasi palsu, dan tampilan pustaka lama tetap dapat diakses. |
| U-08 · Pemulihan | Pulihkan cadangan berisi tag dan tautan. Ulangi dengan berkas rusak. | Data valid pulih beserta relasinya. Berkas rusak ditolak tanpa menimpa data aktif. |

**Syarat rilis** meliputi build dan tes Windows dengan bukti, uji regresi seluruh FR yang relevan, penerimaan CR tahap terkait, tidak ada masalah integritas data terbuka, serta panduan dan catatan perubahan yang sesuai hasil nyata.

## 9. Keputusan yang masih terbuka

| Keputusan | Rekomendasi untuk ditinjau |
|---|---|
| Bagaimana pengguna mengenali fitur baru? | Nama header sudah ditetapkan menjadi **Catatan**. Uji apakah pengguna menemukan tombol Baru dan Catat Cepat. |
| Bagaimana menangani penghapusan buku? | Pertahankan seluruh catatan beserta metadata sumber. Sediakan penghapusan catatan melalui tindakan terpisah. |
| Apakah cadangan menyertakan PDF? | Gunakan cadangan basis data saja pada tahap awal. Tampilkan batas ini sebelum pencadangan dan pemulihan. |
| Bagaimana menghitung aktivitas membaca? | Pertahankan aturan lama dahulu. Tinjau terpisah kebutuhan riwayat selesai dan statistik berdasarkan tanggal aktivitas. |
| Apa format ekspor pertama? | Utamakan Markdown untuk catatan dan kerangka. Tinjau CSV untuk metadata setelahnya. |

## Lampiran A. Acuan fungsi lama

**Catatan pemeriksaan kode.** Tabel berikut berasal dari audit 1.0. ZIP Secarik yang diperiksa sudah memuat `NoteLinkHelper`, tabel `NoteLinks`, chip korelasi, dan relasi antarcatatan. Lihat [peta kode](ARCHITECTURE.md) sebelum mengerjakan FR-011 dan CR-013–016. Konfirmasi file yang ada pada cabang kerja sebelum mengandalkan nama file dalam tabel historis.

Tabel ini merekam kondisi sebelum perubahan menurut audit PRD 1.0. **CODE** berarti ditemukan pada kode saat audit lama. Bukti pengujian aplikasi tetap diperlukan. Gunakan aturan bagian 3 saat menguji perilaku baru, terutama FR-007 dan FR-008.

| ID | Kebutuhan dan aturan baseline | Kriteria penerimaan | Bukti source | Status |
|---|---|---|---|---|
| FR-001 | Beranda menampilkan total, sedang dibaca, selesai, catatan, daftar hingga 8 buku terbaru, dan target sidebar. | Pada DB kosong muncul empty state. setelah tambah buku data dan ringkasan cocok dengan DB. | UC_Dashbord.cs, Form1.cs | CODE |
| FR-002 | Tambah satu PDF via browse/drag & drop (file pertama). judul otomatis dari nama file jika kosong. metadata manual. Judul, penulis, path wajib. tahun opsional 1000 sampai tahun sekarang +1. | PDF valid tersimpan. ekstensi salah / input wajib kosong ditolak. data tetap ada setelah restart. | FormBuku.cs, AppLogic.cs, DatabaseHelper.cs | CODE |
| FR-003 | Simpan/edit judul, penulis, tahun, penerbit, ISBN, kategori, status, tags, sinopsis, path. Kategori boleh kosong. | Edit tidak membuat record baru. metadata tampil kembali. path dapat diganti. | Models.cs, FormBuku.cs, DatabaseHelper.cs | CODE |
| FR-004 | Pencarian judul, penulis, tags, ISBN, penerbit serta filter kategori/status. urutan ID terbaru dahulu. | Kombinasi filter benar. jumlah hasil sesuai. kosong tidak crash. | UC_Koleksi.cs, DatabaseHelper.cs | CODE |
| FR-005 | Buka PDF dari koleksi dengan WebView2. jika inisialisasi/navigasi melempar exception, coba pembaca bawaan Windows. jika file hilang tampilkan pesan dan arahkan ke Ubah. | PDF lokal dapat dibaca pada Windows. skenario file hilang dan kegagalan WebView2 ditangani. | UC_Koleksi.cs, FormPembaca.cs, WebViewHelper.cs | CODE |
| FR-006 | Empat status bacaan. Buka buku Belum Dibaca mengubahnya ke Sedang Dibaca sebelum reader terbuka. Masuk Selesai menetapkan tanggal selesai. keluar Selesai menghapus tanggal. tetap Selesai mempertahankan tanggal. | Transisi dan tanggal sesuai aturan. progres sidebar/target konsisten. | Theme.cs, UC_Koleksi.cs, DatabaseHelper.cs | CODE |
| FR-007 | Hapus buku dengan konfirmasi. catatan terkait ikut terhapus (cascade). PDF fisik tidak dihapus oleh operasi ini. | Batal tidak mengubah DB. konfirmasi menghapus buku dan catatan terkait saja, file PDF tetap ada. | UC_Koleksi.cs, DatabaseHelper.cs | CODE |
| FR-008 | Buat, lihat, edit, batalkan edit, hapus catatan yang terkait ID buku. kategori menyaring dropdown buku. Judul dan isi wajib. | Catatan tampil dengan buku sumber. input kosong ditolak. perubahan persisten. hapus dikonfirmasi. | UC_Catatan.cs, AppLogic.cs, DatabaseHelper.cs | CODE |
| FR-009 | Target tahunan 1–1000 buku. menghitung buku berstatus Selesai dengan tahun tanggal selesai (fallback tanggal ditambahkan). persen dibatasi 100%. menampilkan sisa, estimasi per bulan, dan daftar selesai. | Target persisten. target tercapai dan belum ditetapkan ditampilkan dengan benar. penghitungan sesuai tahun. | UC_Target.cs, AppLogic.cs, DatabaseHelper.cs | CODE |
| FR-010 | Statistik periode Bulan Ini, Tahun Ini, Semua Waktu. ringkasan status, kategori (maks 8 ditampilkan), grafik aktivitas (maks 12 bucket bulan yang berisi aktivitas). Baseline filter buku menurut TanggalDitambahkan dan catatan menurut TanggalDibuat. | Hasil sesuai definisi saat ini. kondisi kosong tampil aman. perbedaan aktivitas selesai vs cohort dicatat untuk keputusan CR-001. | UC_Grafik.cs, GrafikHtml.cs, DatabaseHelper.cs | CODE |
| FR-011 | Knowledge Graph otomatis dari Buku–Penulis, Buku–Kategori, Buku–Catatan. penulis dipisahkan koma/titik koma dan dideduplikasi tanpa membedakan kapital. Hover menyorot relasi dan menampilkan tooltip. node dapat diseret. Graph mencakup semua data, bukan periode statistik. | Relasi benar, tidak ada orphan setelah rebuild, graph kosong aman, hover dan drag bekerja. | UC_Grafik.cs, GrafikHtml.cs, DatabaseHelper.cs | CODE |
| FR-012 | Tambah/hapus kategori. nama tidak kosong dan unik tanpa membedakan kapital. kategori yang dihapus membuat buku terkait tanpa kategori. | Duplikat ditolak. penghapusan dikonfirmasi, buku tetap tersimpan. kategori tampil pada modul relevan. | UC_Setting.cs, AppLogic.cs, DatabaseHelper.cs | CODE |
| FR-013 | DB lokal di `%LOCALAPPDATA%/Secarik/perpustakaan.db`. inisialisasi tabel/kategori bawaan. migrasi folder lama PustakaKu bila kondisi terpenuhi. buka folder DB dari Pengaturan. | Startup DB baru dan existing berjalan. migrasi diuji di salinan. kegagalan DB dilaporkan. | Program.cs, DatabaseHelper.cs, UC_Setting.cs | CODE |
| FR-014 | Navigasi Beranda, Menu Utama (4 tab), Pengaturan, About. status koneksi DB dan progres target di sidebar. | Navigasi dapat diakses, halaman lama dibebaskan, data diperbarui sesuai perubahan/visibilitas. | Form1.cs, UC_MenuUtama.cs, UC_About.Designer.cs | CODE |

## Lampiran B. Usulan dari PRD 1.0

Tabel mempertahankan ID dan cakupan awal. Bagian 7 menunjukkan urutan yang diusulkan untuk versi ini.

| ID | Prioritas usulan | Kebutuhan / masalah | Kriteria penerimaan usulan |
|---|---|---|---|
| CR-001 | P1 | Tegaskan makna Statistik periode. Saat ini buku lama yang baru selesai dalam periode bisa tidak dihitung pada grafik karena filter tanggal tambah. | Pemilik memilih cohort atau aktivitas. jika aktivitas, buku lama selesai bulan ini dihitung berdasarkan tanggal selesai dan bulan kosong diperlakukan konsisten. tes regresi. |
| CR-002 | P0 | Backup dan restore koleksi/metadata/catatan/target yang aman. path PDF bukan isi PDF. | Backup konsisten saat DB aktif. restore tervalidasi pada DB sementara. konfirmasi dan cadangan sebelum overwrite. dokumentasikan PDF eksternal dan uji pemulihan. |
| CR-003 | P0 | Ketahanan validasi PDF, path, kegagalan DB dan operasi destruktif. Validasi Simpan tidak memeriksa keberadaan/format ulang. beberapa handler hapus/status tidak menangkap exception. | Kebijakan relink vs edit metadata untuk path hilang disetujui. input invalid tertangani. status tidak berubah tanpa keberhasilan buka jika disetujui. kegagalan DB tidak menutup aplikasi. hapus kategori atomik. |
| CR-004 | P1 | Tambah resume membaca / bookmark halaman (belum ada persistensi halaman pada model). | Setelah desain teknis WebView2 disetujui, posisi terakhir tersimpan per buku dan dipulihkan setelah restart, dengan fallback jika PDF berubah. |
| CR-005 | P1 | Pencarian catatan, filter daftar catatan, akses buku sumber dari catatan. | Cari judul/isi, filter buku/kategori, kosong aman, buka sumber yang tepat. |
| CR-006 | P2 | Peningkatan navigasi Knowledge Graph (search, pan/zoom, filter tipe node, buka sumber) dan skalabilitas. | Interaksi sesuai rancangan. benchmark sebelum/sesudah pada dataset sintetis. relasi tetap valid. |
| CR-007 | P2 | Kelola katalog lebih nyaman: rename kategori, filter Tanpa Kategori, opsi deteksi duplikat PDF. | Rename menjaga relasi buku secara atomik, filter bekerja, duplikat diperingatkan tanpa menghapus data. |
| CR-008 | P2 | Ekspor catatan dan metadata (format dipilih pemilik, mis. Markdown/CSV). | Isi sesuai DB, Unicode dan karakter khusus aman, file PDF tidak disertakan tanpa persetujuan. |

## Riwayat dokumen

| Versi PRD | Tanggal | Perubahan |
|---|---|---|
| 1.0 | 15 Desember 2026 | Audit awal, FR-001–014 dan CR-001–008. |
| 2.0 | 26 Desember 2026 | Draf integrasi Zettelkasten, CR-009–022, kompatibilitas data dan skenario pengujian. |
| 2.1 | 26 Desember 2026 | Selaraskan header dan editor dengan preview V3. Pertahankan ID lama dan tambahkan UI-01–05. |

Pertahankan ID saat merevisi kebutuhan. Catat keputusan pemilik produk, alasan, dampak dan bukti uji sebelum mengubah status. Versi PRD terpisah dari versi aplikasi.
