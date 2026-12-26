# Secarik · Menulis dan menautkan catatan

Tujuan utamanya agar pembaca dapat mengembangkan gagasan sendiri lalu menemukan kembali alasan dan sumbernya. Pengguna tetap bisa mencatat dari PDF tanpa mempelajari istilah metode ini.

## 1. Alur yang harus terasa sederhana

| Tahap | Tindakan | Hasil |
|---|---|---|
| Tangkap | Ctrl+N, tulis “Mengapa FCFS mirip antrean?” lalu simpan | Catatan Cepat masuk Kotak Masuk meski belum memiliki judul atau buku. |
| Baca | Buka buku Sistem Operasi, pilih Catat, masukkan halaman PDF 42 | Referensi menyimpan asal bacaan. Nomor halaman contoh dapat diubah secara manual. |
| Kembangkan | Dari referensi pilih Buat ide terkait, beri judul dan jelaskan dengan kalimat sendiri | Ide baru memperoleh ID sendiri. Referensi awal tetap utuh. |
| Hubungkan | Dalam ide, ketik `[[Que`, pilih Queue dari Struktur Data, lalu jelaskan hubungannya | Queue muncul di Korelasi terdeteksi. Catatan Queue menampilkan ide tersebut di Backlinks. |
| Pakai kembali | Tambahkan ide yang sama ke proyek makalah dan presentasi | Kedua proyek merujuk catatan yang sama. Masing-masing menyimpan urutan sendiri. |

Contoh kalimat penghubung yang membantu pembaca mengingat maksudnya adalah “FCFS melayani proses menurut urutan kedatangan, seperti pengambilan elemen pada `[[Queue]]`.” Judul yang sekadar muncul dalam teks tidak otomatis menjadi tautan.

## 2. Jenis catatan dan validasi

| Jenis | Syarat simpan | Siklus |
|---|---|---|
| Cepat | Isi bermakna. Judul dan buku opsional. | Gunakan baris pertama sebagai label jika judul kosong. Tetap di Kotak Masuk hingga dikonversi atau dihapus. |
| Referensi | Judul, isi, setidaknya satu buku saat dibuat. | Izinkan sumber tambahan dan halaman berbeda dari buku sama. Referensi lama yang kehilangan sumber tetap dapat diedit. |
| Ide permanen | Judul dan isi. Buku serta tautan opsional. | Satu gagasan per catatan adalah anjuran. Tidak ada batas panjang yang dipaksakan metode. |

**Konversi** mempertahankan ID, isi, tanggal pembuatan, tag, tautan dan sumber. Jika jenis tujuan membutuhkan data tambahan, kumpulkan dahulu. Batal mengembalikan keadaan semula. **Duplikat** memperoleh ID baru. **Buat ide terkait** membuat catatan baru dan satu hubungan eksplisit. Dari pemilih pada A, pembuatan B memasukkan A → B. Jangan menambahkan B → A hanya demi menampilkan backlink. Jika B belum lengkap, simpan sebagai draf hingga memenuhi validasi.

## 3. Aturan tautan

- Dukung bentuk lama `[[Judul Catatan]]` dan `[[Judul Catatan | Judul Buku]]`. Teks dalam editor dapat memakai label ringkas. Identitas tujuan tetap memakai ID.
- Kaitkan catatan, Ctrl+K, dan `[[` memanggil pemilih yang sama. Simpan rentang teks pemicu dan posisi kursor. Ketikan berikutnya menyaring hasil. Tampilkan judul, buku dan cuplikan, serta pengenal tambahan bila masih sama.
- ↑ dan ↓ memilih hasil, Enter menyisipkan satu tautan, Esc membatalkan. Ganti hanya rentang pemicu. Jika pemilih dibatalkan, kembalikan teks dan seleksi tanpa menyisipkan tautan.
- Saat judul sama atau target tidak ditemukan, minta pemilihan eksplisit. Tampilkan status “Belum terhubung” sampai tujuan pasti. Jangan hitung token yang belum terhubung sebagai korelasi aktif.
- Kecualikan catatan aktif dari pemilih mengikuti perilaku lama. Perubahan nama target mempertahankan ID. Perbarui label otomatis, tetapi pertahankan alias yang ditulis pengguna.
- Untuk sumber A, Korelasi terdeteksi adalah himpunan ID tujuan unik. Untuk target B, Backlinks adalah himpunan ID asal unik yang menuju B. Hitungan graf memakai pasangan berarah unik.
- Perbarui indikator editor saat mengetik. Publikasikan perubahan permanen pada daftar, graf, statistik dan backlink setelah transaksi berhasil. Draf tidak menambah angka tersimpan.

## 4. Contoh uji relasi

Lakukan berurutan dengan dua catatan baru A dan B. Angka hanya mencakup pasangan di contoh.

| Tindakan setelah simpan | Keluar A | Backlinks B | Jumlah arah graf |
|---|---:|---:|---:|
| Belum ada hubungan | 0 | 0 | 0 |
| A menyebut B dua kali | 1 | 1 | 1 |
| Hapus satu penyebutan | 1 | 1 | 1 |
| Ganti judul B | 1 | 1 | 1 |
| Tambah tautan eksplisit B ke A | 1 | 1 | 2 |
| Hapus penyebutan terakhir B di A | 0 | 0 | 1 |

Uji tambahan dengan B dan C berjudul sama, bahkan dari buku sama. Pilih C, tutup aplikasi, buka lagi, lalu ganti judul C. Klik tautan harus tetap membuka C. Setelah C dihapus, pertahankan teks penyebutan. Jangan alihkan ke B.

## 5. Sumber, proyek, dan kehilangan data

- Halaman PDF dimulai dari 1. Jika jumlah halaman diketahui, tolak nomor yang terlalu besar. Izinkan nomor kosong. Saat posisi presisi tidak tersedia, tampilkan nomor dan buka pembaca biasa.
- Menghapus buku dari katalog mempertahankan catatan, PDF fisik, halaman, kutipan, dan salinan metadata. Tandai sumber “Di luar koleksi”. Pengguna memilih ulang sumber secara eksplisit.
- Menghapus catatan memerlukan konfirmasi yang merinci tautan masuk dan proyek terdampak. Ubah penyebutan masuk menjadi teks biasa. Hapus hubungan aktif dan keanggotaan terkait dalam transaksi yang sama.
- Proyek adalah wadah rujukan. Melepas catatan dari kerangka dan mengarsipkan proyek tidak menghapus catatan. Ekspor Markdown memakai nama berkas unik serta tautan relatif.
- Graf lokal menampilkan catatan aktif dan tetangga masuk/keluar langsung. Graf global menyertakan catatan mandiri. Sediakan pilihan tampilan pustaka lama.

Lihat [PRD](PRD.md) untuk urutan rilis, [arsitektur](ARCHITECTURE.md) untuk migrasi, dan [UI](UI_DESIGN.md) untuk tampilan editor.
