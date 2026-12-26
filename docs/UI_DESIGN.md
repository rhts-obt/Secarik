# Secarik · Pedoman UI V3

**Acuan visual** — [Secarik-Preview-V3.html](Secarik-Preview-V3.html) · [Kebutuhan produk](PRD.md) · [Daftar uji](TASKS.md)

Buka HTML secara lokal untuk melihat proporsi dan perilaku. Gunakan komponen WinForms yang dapat difokuskan, diubah ukurannya, dan dioperasikan dengan keyboard. Teks contoh dalam HTML dapat berubah. Jangan jadikan gambar atau tangkapan layar sebagai kontrol.

## 1. Navigasi

Urutan header desktop wajib **Beranda → Catatan → Koleksi → Target → Statistik**. Teks pendek di header boleh mengarah ke kelas dengan nama berbeda.

| Label | Tujuan | Tindakan utama |
|---|---|---|
| Beranda | UC_Dashbord | Tambah buku, catat cepat, kembali ke bacaan atau catatan |
| Catatan | UC_Catatan | Menulis, menautkan, mencari dan melihat pratinjau |
| Koleksi | UC_Koleksi | Cari buku, buka PDF, kelola metadata dan catatan buku |
| Target | UC_Target | Ubah sasaran tahunan dan cek daftar selesai |
| Statistik | UC_Grafik | Periode aktivitas, statistik catatan dan akses graf |

Logo di kiri membuka Beranda. Menu tambahan di kanan memuat Proyek, Graf Pengetahuan, Catat Cepat, Kotak Masuk, Favorit, tag, Pengaturan dan Tentang. Beri penanda aktif pada satu tujuan. Header tetap terlihat ketika editor digulir. Jika ruang sempit, ringkas label sekunder lebih dulu. Tampilkan tujuan yang disembunyikan lewat menu yang dapat dijangkau keyboard. Jangan menampilkan avatar contoh sebagai akun sungguhan.

## 2. Susunan halaman Catatan

Contoh pembagian untuk lebar klien 1280 px pada 96 DPI. Dengan margin 32 px per sisi dan jarak 20 px, tersisa 1196 px untuk dua panel. Alokasikan sekitar 299 px bagi daftar dan 897 px bagi editor. Sesuaikan saat DPI berubah.

```text
secarik.    Beranda   [Catatan]   Koleksi   Target   Statistik     Menu   Pengaturan
┌───────────────────────┐  ┌────────────────────────────────────────────────────────┐
│ Catatan       + Baru  │  │ Buku sumber   Kaitkan [[   Pratinjau   Fokus  ⋯ Simpan │
│ Cari catatan atau tag │  ├────────────────────────────────────────────────────────┤
│ Kategori · Jenis      │  │ Jenis · Tanggal                                        │
│ Jumlah · Urutan       │  │ Judul catatan                                          │
│                       │  │ Tag · Format teks                                      │
│ Catatan aktif         │  │                                                        │
│ Catatan lain          │  │ Isi catatan                                            │
│                       │  │                                                        │
│                       │  ├────────────────────────────────────────────────────────┤
│                       │  │ Korelasi terdeteksi (2)   Backlinks (1)           Lipat │
│                       │  │ Queue   ·   Penjadwalan                                 │
└───────────────────────┘  └────────────────────────────────────────────────────────┘
```

- **Daftar.** Tampilkan judul, jenis, waktu, cuplikan singkat, jumlah tautan keluar unik dan favorit. Klik hasil membuka ID yang dipilih. Gulir daftar dan tulisan secara mandiri. Jika filter kosong, tampilkan tindakan Hapus filter.
- **Bilah aksi.** Sebelah kiri menampilkan sumber utama dan jumlah tambahan, atau Pilih sumber. Sebelah kanan memuat Kaitkan catatan, Pratinjau, Fokus, Favorit, Panel keterkaitan, menu lainnya dan Simpan. Pada ruang sempit, pindahkan aksi sekunder ke menu. Utamakan Simpan dan Kaitkan.
- **Area menulis.** Hindari pengulangan judul halaman dan label formulir yang memakan ruang. Judul bisa langsung diketik. Enter memindahkan fokus ke isi. Pertahankan tabulasi masuk akal dan nama aksesibel pada kontrol tanpa label.
- **Format.** Heading, tebal, miring, garis bawah, coret, daftar, penomoran dan kutipan. Perintah mempertahankan seleksi terakhir dalam editor aktif. Pastikan teks lama dapat dibuka tanpa berubah.
- **Relasi.** Satu panel bawah dengan tab Korelasi terdeteksi dan Backlinks. Pilih label tujuan untuk berpindah catatan. Batasi tinggi panel dan beri gulir ketika penuh. Saat dilipat, jumlah masih terlihat. Panel samping graf lokal dan sumber hanya muncul atas permintaan.
- **Footer.** Tampilkan jumlah kata, status tulis dan Ctrl+S. Bedakan “Draf tersimpan” dari “Tersimpan”. Jika gagal, tampilkan “Belum tersimpan” dan “Coba lagi” tanpa membersihkan teks.

## 3. Keadaan dan interaksi

| Keadaan | Perilaku |
|---|---|
| Koleksi kosong | Catatan Cepat dan Ide tetap dapat dibuat. Saat memilih Referensi, tawarkan Tambah buku atau kembali memilih jenis. |
| Daftar kosong | “Belum ada catatan. Pilih Baru untuk mulai menulis.” Jika pencarian kosong, jangan menghapus catatan aktif. |
| Mengetik `[[` | Buka pemilih dekat kursor bila cukup ruang. Tampilkan judul, sumber dan cuplikan. Esc mengembalikan teks serta kursor. |
| Mode Fokus | Sembunyikan daftar dan panel tambahan. Pusatkan kolom teks maksimal sekitar 880 px. Pertahankan akses tautan dan simpan. Esc menutup lapisan teratas dahulu. |
| Pratinjau | Judul dan isi hanya-baca. Tautan tetap dapat dibuka. Kembali ke Sunting memulihkan seleksi dan posisi gulir. |
| PDF hilang | Bedakan file berpindah dari buku di luar koleksi. Beri tindakan Pilih ulang file atau Hubungkan ulang sesuai kasus. |
| Keluar saat ada perubahan | Tawarkan Simpan, Buang, Batal. Simpan gagal atau Batal mempertahankan isi dan halaman aktif. |

## 4. Token visual

| Peran | Nilai |
|---|---|
| Latar, permukaan, garis | `#F3F1EB` · `#FFFEFA` · `#DFE4D9` |
| Utama, hover, sorotan, item terpilih | `#214E3C` · `#32644D` · `#E5EEE5` · `#DFE9DE` |
| Teks utama dan sekunder | `#252C26` · `#68746A` |
| Aksen dan bahaya | `#B85D3B` · `#A03028` |
| Tipografi Windows | Georgia untuk logo dan judul 22–28 pt, Segoe UI 10–11 pt untuk kontrol dan 12–14 pt untuk tulisan, Consolas untuk kode |
| Ukuran logis awal | Header 72 px, jarak panel 16–22 px, radius panel 18 px, tombol 10 px, ikon 18 px |

Gunakan label teks bersama warna. Bedakan tautan dengan garis bawah atau sorotan. Tombol ikon memiliki AccessibleName, tooltip, dan fokus terlihat. Untuk label panjang, gunakan elipsis hanya pada ringkasan dan berikan akses judul lengkap.

## 5. Pintasan

| Tombol | Aksi |
|---|---|
| Ctrl+S | Simpan catatan aktif |
| Ctrl+N | Catat Cepat |
| Ctrl+K atau `[[` | Buka pemilih kaitan |
| ↑ / ↓, Enter, Esc | Navigasi, pilih, batalkan |
| Ctrl+B / I / U | Tebal, miring, garis bawah di editor |
| Ctrl+Z / Y | Urungkan dan ulangi |
| Delete / Backspace | Edit teks saat kursor berada di input. Penghapusan catatan hanya dari konteks daftar dengan konfirmasi. |

Uji jendela minimum 1040 × 680 serta 1280 × 720, 1366 × 768, dan 1920 × 1080. Pada DPI tinggi, sediakan tata letak ringkas dan gulir lokal jika luas efektif menyusut. Uji teks panjang, keyboard tanpa mouse, dan semua menu ketika panel terbuka.
