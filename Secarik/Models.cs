// ============================================================================
// FILE        : Models.cs
// PERAN       : Definisi seluruh model data (POCO / DTO) dan Event Bus global.
// DAFTAR ISI  :
//   1. Entitas Database   : Ebook, Note, Category
//   2. Proyeksi Ringan    : BookItem, StatusCount
//   3. DTO Analitik       : RingkasanData, LabelCount, BulanCount, StatistikData
//   4. DTO Knowledge Graph: GraphNode, GraphEdge, GraphData
//   5. Event Bus Observer : AppEvents (sinkronisasi otomatis antar modul)
// TERKAIT     : DatabaseHelper.cs, GrafikHtml.cs, Form1.cs, seluruh UC_*.cs
// ============================================================================

namespace AppPerpustakaan
{
    // ==================== 1. ENTITAS INTI DATABASE ====================

    /// <summary>Representasi satu baris data buku PDF pada tabel Ebooks.</summary>
    public class Ebook
    {
        public int Id { get; set; }
        public string Judul { get; set; } = "";
        public string Penulis { get; set; } = "";
        public int? TahunTerbit { get; set; }
        public string Penerbit { get; set; } = "";
        public string ISBN { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string StatusBaca { get; set; } = "Belum Dibaca";
        public string Tags { get; set; } = "";
        public string Sinopsis { get; set; } = "";
        /// <summary>Path lokal menuju file PDF di komputer pengguna (bukan disimpan sebagai BLOB).</summary>
        public string FilePath { get; set; } = "";
        /// <summary>Waktu buku ditambahkan dalam format ISO-8601 (yyyy-MM-dd HH:mm:ss).</summary>
        public string TanggalDitambahkan { get; set; } = "";
        /// <summary>Waktu buku selesai dibaca; otomatis diisi saat StatusBaca = "Selesai", NULL jika bukan.</summary>
        public string? TanggalSelesai { get; set; }
    }

    /// <summary>Representasi satu baris catatan bacaan pada tabel Notes (beserta hasil JOIN judul &amp; kategori buku).</summary>
    public class Note
    {
        public int Id { get; set; }
        /// <summary>Foreign Key ke Ebooks.Id (ON DELETE CASCADE).</summary>
        public int EbookId { get; set; }
        /// <summary>Hasil proyeksi JOIN dari Ebooks.Judul untuk tampilan tabel catatan.</summary>
        public string JudulBuku { get; set; } = "";
        /// <summary>Hasil proyeksi JOIN dari Ebooks.Kategori untuk filter &amp; tampilan detail.</summary>
        public string Kategori { get; set; } = "";
        public string JudulCatatan { get; set; } = "";
        public string IsiCatatan { get; set; } = "";
        public string TanggalDibuat { get; set; } = "";
    }

    /// <summary>Representasi satu kategori buku pada tabel Categories beserta jumlah buku yang memakainya.</summary>
    public class Category
    {
        public int Id { get; set; }
        public string NamaKategori { get; set; } = "";
        /// <summary>Hasil agregasi subquery jumlah buku dengan kategori ini.</summary>
        public int Jumlah { get; set; }

        /// <summary>Format tampilan item ketika objek Category dimasukkan langsung ke ListBox di UC_Setting.</summary>
        public override string ToString() => $"{NamaKategori}   ·   {Jumlah} buku";
    }

    // ==================== 2. DTO PROYEKSI RINGAN ====================

    /// <summary>Item ringan (tanpa kolom berat seperti Sinopsis) untuk ComboBox pilihan buku di UC_Catatan.</summary>
    public class BookItem
    {
        public int Id { get; set; }
        public string Judul { get; set; } = "";
        public string Kategori { get; set; } = "";

        /// <summary>Teks yang ditampilkan langsung oleh ComboBox saat objek BookItem dipilih.</summary>
        public override string ToString() => Judul;
    }

    /// <summary>Penampung hasil query GROUP BY StatusBaca untuk menghitung ringkasan koleksi.</summary>
    public class StatusCount
    {
        public string Status { get; set; } = "";
        public int Jumlah { get; set; }
    }

    // ==================== 3. DTO ANALITIK & STATISTIK ====================

    /// <summary>Data ringkasan angka untuk kartu metrik di Dashboard (UC_Dashbord) dan status Sidebar (Form1).</summary>
    public class RingkasanData
    {
        public int Total { get; set; }
        public int Belum { get; set; }
        public int Sedang { get; set; }
        public int Selesai { get; set; }
        public int Referensi { get; set; }
        public int Catatan { get; set; }
    }

    /// <summary>Pasangan label dan jumlah untuk grafik batang distribusi per kategori.</summary>
    public class LabelCount
    {
        public string Label { get; set; } = "";
        public int Jumlah { get; set; }
    }

    /// <summary>Agregasi aktivitas buku ditambahkan vs. selesai dalam satu bulan (format key: yyyy-MM).</summary>
    public class BulanCount
    {
        public string Bulan { get; set; } = "";
        public int Ditambah { get; set; }
        public int Selesai { get; set; }
    }

    /// <summary>Paket lengkap data statistik sesuai periode yang dikirim ke GrafikHtml (WebView2).</summary>
    public class StatistikData
    {
        public int Total { get; set; }
        public int Belum { get; set; }
        public int Sedang { get; set; }
        public int Selesai { get; set; }
        public int Referensi { get; set; }
        public int Catatan { get; set; }
        public List<LabelCount> PerKategori { get; set; } = new();
        public List<BulanCount> PerBulan { get; set; } = new();
    }

    // ==================== 4. DTO KNOWLEDGE GRAPH ====================

    /// <summary>Satu simpul (node) pada Knowledge Graph dengan tipe: buku, penulis, kategori, atau catatan.</summary>
    public class GraphNode
    {
        public int Id { get; set; }
        public string Label { get; set; } = "";
        public string Tipe { get; set; } = "buku";
    }

    /// <summary>Satu garis penghubung (edge) antar simpul; nama properti S (Source) &amp; T (Target) disingkat agar JSON ringan.</summary>
    public class GraphEdge
    {
        public int S { get; set; }
        public int T { get; set; }
    }

    /// <summary>Kumpulan simpul dan relasi Knowledge Graph yang diserialisasi ke Canvas JS di GrafikHtml.</summary>
    public class GraphData
    {
        public List<GraphNode> Nodes { get; set; } = new();
        public List<GraphEdge> Edges { get; set; } = new();
    }

    // ==================== 5. EVENT BUS OBSERVER GLOBAL ====================

    /// <summary>
    /// Penghubung antar modul (pola Observer): dipicu oleh DatabaseHelper setiap kali data berubah,
    /// sehingga komponen seperti Sidebar di Form1 otomatis menyegarkan progres target &amp; jumlah buku.
    /// </summary>
    public static class AppEvents
    {
        public static event Action? DataChanged;

        /// <summary>Memancarkan notifikasi perubahan data ke seluruh subscriber aktif.</summary>
        public static void RaiseDataChanged() => DataChanged?.Invoke();
    }
}
