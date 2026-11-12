namespace AppPerpustakaan
{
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
        public string FilePath { get; set; } = "";
        public string TanggalDitambahkan { get; set; } = "";
        public string? TanggalSelesai { get; set; }
    }

    public class Note
    {
        public int Id { get; set; }
        public int EbookId { get; set; }
        public string JudulBuku { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string JudulCatatan { get; set; } = "";
        public string IsiCatatan { get; set; } = "";
        public string TanggalDibuat { get; set; } = "";
    }

    public class Category
    {
        public int Id { get; set; }
        public string NamaKategori { get; set; } = "";
        public int Jumlah { get; set; }

        public override string ToString() => $"{NamaKategori}   ·   {Jumlah} buku";
    }

    /// <summary>Item sederhana untuk ComboBox pilihan buku.</summary>
    public class BookItem
    {
        public int Id { get; set; }
        public string Judul { get; set; } = "";
        public string Kategori { get; set; } = "";

        public override string ToString() => Judul;
    }

    public class StatusCount
    {
        public string Status { get; set; } = "";
        public int Jumlah { get; set; }
    }

    public class RingkasanData
    {
        public int Total { get; set; }
        public int Belum { get; set; }
        public int Sedang { get; set; }
        public int Selesai { get; set; }
        public int Referensi { get; set; }
        public int Catatan { get; set; }
    }

    public class LabelCount
    {
        public string Label { get; set; } = "";
        public int Jumlah { get; set; }
    }

    public class BulanCount
    {
        public string Bulan { get; set; } = "";
        public int Ditambah { get; set; }
        public int Selesai { get; set; }
    }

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

    public class GraphNode
    {
        public int Id { get; set; }
        public string Label { get; set; } = "";
        public string Tipe { get; set; } = "buku";
    }

    public class GraphEdge
    {
        public int S { get; set; }
        public int T { get; set; }
    }

    public class GraphData
    {
        public List<GraphNode> Nodes { get; set; } = new();
        public List<GraphEdge> Edges { get; set; } = new();
    }

    /// <summary>Penghubung antar modul: dipicu setiap kali data di database berubah.</summary>
    public static class AppEvents
    {
        public static event Action? DataChanged;

        public static void RaiseDataChanged() => DataChanged?.Invoke();
    }
}
