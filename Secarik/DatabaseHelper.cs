// ============================================================================
// FILE        : DatabaseHelper.cs
// PERAN       : Lapisan akses data (DAL) SQLite menggunakan Micro-ORM Dapper.
//               Menangani pembuatan skema 6 tabel, seluruh operasi CRUD,
//               statistik bacaan, target tahunan, dan pembangunan Knowledge Graph.
// LOKASI DB   : %LocalAppData%\Secarik\perpustakaan.db
// DAFTAR ISI  :
//   1. Konfigurasi Path, Koneksi & Inisialisasi Skema (6 Tabel + Seed Kategori)
//   2. Operasi EBOOKS         : GetBooks, GetBook, GetBookItems, AddBook,
//                               UpdateBook, UpdateBookStatus, DeleteBook
//   3. Operasi NOTES          : GetNotes, AddNote, UpdateNote, DeleteNote
//   4. Operasi CATEGORIES     : GetCategories, AddCategory, DeleteCategory
//   5. Operasi TARGET MEMBACA : GetTarget, SetTarget, CountFinishedInYear, GetFinishedBooks
//   6. RINGKASAN & STATISTIK  : GetRingkasan, GetStatistik
//   7. KNOWLEDGE GRAPH        : RebuildGraph (Transaksi ACID), GetGraph
// TERKAIT     : Models.cs, Program.cs, Form1.cs, FormBuku.cs, seluruh UC_*.cs
// ============================================================================

using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using Dapper;

namespace AppPerpustakaan
{
    /// <summary>
    /// Kelas statis pengelola seluruh operasi database lokal SQLite.
    /// Setiap metode mutasi (Insert/Update/Delete) otomatis memicu AppEvents.RaiseDataChanged().
    /// </summary>
    public class DatabaseHelper
    {
        // ==================== 1. PATH, KONEKSI & INISIALISASI SKEMA ====================

        /// <summary>
        /// Folder penyimpanan data aplikasi di %LocalAppData%\Secarik.
        /// Otomatis memindahkan data dari folder lama "PustakaKu" jika ditemukan (backward-compatible).
        /// </summary>
        public static string DbFolder
        {
            get
            {
                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Secarik");
                string folderLama = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PustakaKu");
                if (!Directory.Exists(folder) && Directory.Exists(folderLama))
                {
                    try { Directory.Move(folderLama, folder); } catch { }
                }
                return folder;
            }
        }

        /// <summary>Path lengkap menuju file database SQLite (perpustakaan.db).</summary>
        public static string DbPath => Path.Combine(DbFolder, "perpustakaan.db");

        private static string connectionString => $"Data Source={DbPath}";

        /// <summary>
        /// Membuka koneksi SQLite baru dengan PRAGMA foreign_keys = ON.
        /// Wajib diaktifkan di tiap koneksi karena SQLite mematikan FK secara default,
        /// agar ON DELETE CASCADE pada Notes dan Edges benar-benar berjalan.
        /// </summary>
        public static SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(connectionString);
            conn.Open();
            conn.Execute("PRAGMA foreign_keys = ON;");
            return conn;
        }

        /// <summary>Mengembalikan waktu saat ini dalam format ISO-8601 agar dapat diurutkan secara alfabetis.</summary>
        private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        /// <summary>
        /// Membuat folder penyimpanan, 6 tabel utama (secara idempotent dengan IF NOT EXISTS),
        /// serta mengisi 7 kategori bawaan bila tabel Categories masih kosong.
        /// Dipanggil sekali saat startup di Program.cs.
        /// </summary>
        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(DbFolder);

            using (IDbConnection db = OpenConnection())
            {
                // 1. Tabel Ebooks: metadata katalog buku + lokasi path file PDF
                string createEbooks = @"
                    CREATE TABLE IF NOT EXISTS Ebooks (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Judul TEXT NOT NULL,
                        Penulis TEXT NOT NULL DEFAULT '',
                        TahunTerbit INTEGER,
                        Penerbit TEXT NOT NULL DEFAULT '',
                        ISBN TEXT NOT NULL DEFAULT '',
                        Kategori TEXT NOT NULL DEFAULT '',
                        StatusBaca TEXT NOT NULL DEFAULT 'Belum Dibaca',
                        Tags TEXT NOT NULL DEFAULT '',
                        Sinopsis TEXT NOT NULL DEFAULT '',
                        FilePath TEXT NOT NULL,
                        TanggalDitambahkan TEXT NOT NULL,
                        TanggalSelesai TEXT
                    );";

                // 2. Tabel Notes: catatan bacaan yang terikat ke Ebooks.Id (hapus buku = hapus catatan)
                string createNotes = @"
                    CREATE TABLE IF NOT EXISTS Notes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EbookId INTEGER NOT NULL,
                        JudulCatatan TEXT NOT NULL DEFAULT '',
                        IsiCatatan TEXT,
                        TanggalDibuat TEXT NOT NULL,
                        FOREIGN KEY (EbookId) REFERENCES Ebooks(Id) ON DELETE CASCADE
                    );";

                // 3. Tabel Categories: daftar kategori referensi (unik tanpa membedakan huruf besar/kecil)
                string createCategories = @"
                    CREATE TABLE IF NOT EXISTS Categories (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        NamaKategori TEXT NOT NULL UNIQUE COLLATE NOCASE
                    );";

                // 4. Tabel Settings: key-value store untuk konfigurasi persisten (mis. TargetBuku_2026)
                string createSettings = @"
                    CREATE TABLE IF NOT EXISTS Settings (
                        Nama TEXT PRIMARY KEY,
                        Nilai TEXT
                    );";

                // 5. Tabel Nodes: tabel turunan simpul Knowledge Graph (buku/penulis/kategori/catatan)
                string createNodes = @"
                    CREATE TABLE IF NOT EXISTS Nodes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Label TEXT NOT NULL,
                        Tipe TEXT NOT NULL DEFAULT 'buku'
                    );";

                // 6. Tabel Edges: garis relasi antar simpul Knowledge Graph
                string createEdges = @"
                    CREATE TABLE IF NOT EXISTS Edges (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SourceNodeId INTEGER NOT NULL,
                        TargetNodeId INTEGER NOT NULL,
                        FOREIGN KEY (SourceNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE,
                        FOREIGN KEY (TargetNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE
                    );";

                // Eksekusi pembuatan seluruh tabel
                db.Execute(createEbooks);
                db.Execute(createNotes);
                db.Execute(createCategories);
                db.Execute(createSettings);
                db.Execute(createNodes);
                db.Execute(createEdges);

                // Seeding kategori bawaan hanya saat tabel Categories masih kosong
                if (db.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories") == 0)
                {
                    foreach (var nama in new[] { "Umum", "Fiksi", "Sains & Teknologi", "Sejarah", "Pendidikan", "Bisnis & Manajemen", "Filsafat" })
                        db.Execute("INSERT OR IGNORE INTO Categories (NamaKategori) VALUES (@nama)", new { nama });
                }
            }
        }

        // ==================== 2. OPERASI EBOOKS (CRUD & PENCARIAN) ====================

        /// <summary>
        /// Mengambil daftar buku dengan filter opsional (kata kunci 5 kolom, kategori, status) dan batas jumlah.
        /// Menggunakan parameter Dapper untuk mencegah SQL Injection.
        /// Dipakai oleh UC_Dashbord (limit 8), UC_Koleksi, dan GetStatistik.
        /// </summary>
        public static List<Ebook> GetBooks(string? cari = null, string? kategori = null, string? status = null, int? limit = null)
        {
            // Pola WHERE 1=1 memudahkan penambahan klausa AND secara dinamis
            var sql = new StringBuilder("SELECT * FROM Ebooks WHERE 1=1");
            var p = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(cari))
            {
                sql.Append(" AND (Judul LIKE @cari OR Penulis LIKE @cari OR Tags LIKE @cari OR ISBN LIKE @cari OR Penerbit LIKE @cari)");
                p.Add("cari", "%" + cari.Trim() + "%");
            }
            if (!string.IsNullOrWhiteSpace(kategori))
            {
                sql.Append(" AND Kategori = @kategori COLLATE NOCASE");
                p.Add("kategori", kategori);
            }
            if (!string.IsNullOrWhiteSpace(status))
            {
                sql.Append(" AND StatusBaca = @status");
                p.Add("status", status);
            }
            sql.Append(" ORDER BY Id DESC");
            if (limit.HasValue) sql.Append(" LIMIT ").Append(limit.Value);

            using var db = OpenConnection();
            return db.Query<Ebook>(sql.ToString(), p).ToList();
        }

        /// <summary>Mengambil satu data buku lengkap berdasarkan Id (dipakai saat edit atau membuka PDF).</summary>
        public static Ebook? GetBook(int id)
        {
            using var db = OpenConnection();
            return db.QueryFirstOrDefault<Ebook>("SELECT * FROM Ebooks WHERE Id = @id", new { id });
        }

        /// <summary>Mengambil proyeksi ringan (Id, Judul, Kategori) terurut abjad untuk dropdown pilihan buku di UC_Catatan.</summary>
        public static List<BookItem> GetBookItems()
        {
            using var db = OpenConnection();
            return db.Query<BookItem>("SELECT Id, Judul, Kategori FROM Ebooks ORDER BY Judul COLLATE NOCASE").ToList();
        }

        /// <summary>
        /// Menambahkan buku baru ke tabel Ebooks, mengembalikan Id autoincrement yang baru dibuat,
        /// lalu memicu AppEvents.DataChanged. Dipanggil dari FormBuku.
        /// </summary>
        public static int AddBook(Ebook b)
        {
            b.TanggalDitambahkan = Now();
            // Jika langsung ditandai "Selesai", isi TanggalSelesai sesuai waktu ditambahkan
            b.TanggalSelesai = b.StatusBaca == "Selesai" ? b.TanggalDitambahkan : null;
            const string sql = @"
                INSERT INTO Ebooks (Judul, Penulis, TahunTerbit, Penerbit, ISBN, Kategori, StatusBaca, Tags, Sinopsis, FilePath, TanggalDitambahkan, TanggalSelesai)
                VALUES (@Judul, @Penulis, @TahunTerbit, @Penerbit, @ISBN, @Kategori, @StatusBaca, @Tags, @Sinopsis, @FilePath, @TanggalDitambahkan, @TanggalSelesai);
                SELECT last_insert_rowid();";
            int id;
            using (var db = OpenConnection())
            {
                id = db.ExecuteScalar<int>(sql, b);
            }
            b.Id = id;
            AppEvents.RaiseDataChanged();
            return id;
        }

        /// <summary>
        /// Memperbarui seluruh metadata buku.
        /// Menjaga integritas TanggalSelesai dengan COALESCE: tetap mempertahankan tanggal lama bila status masih "Selesai",
        /// mengisi tanggal sekarang jika baru menjadi "Selesai", atau mereset ke NULL jika status lain.
        /// </summary>
        public static void UpdateBook(Ebook b)
        {
            const string sql = @"
                UPDATE Ebooks SET
                    Judul = @Judul, Penulis = @Penulis, TahunTerbit = @TahunTerbit, Penerbit = @Penerbit,
                    ISBN = @ISBN, Kategori = @Kategori, StatusBaca = @StatusBaca, Tags = @Tags,
                    Sinopsis = @Sinopsis, FilePath = @FilePath,
                    TanggalSelesai = CASE WHEN @StatusBaca = 'Selesai' THEN COALESCE(TanggalSelesai, @Sekarang) ELSE NULL END
                WHERE Id = @Id;";
            using (var db = OpenConnection())
            {
                db.Execute(sql, new
                {
                    b.Judul, b.Penulis, b.TahunTerbit, b.Penerbit, b.ISBN, b.Kategori, b.StatusBaca,
                    b.Tags, b.Sinopsis, b.FilePath, b.Id, Sekarang = Now()
                });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>
        /// Memperbarui status baca buku secara cepat (via menu klik kanan/Ubah Status atau otomatis saat PDF dibuka).
        /// Memelihara TanggalSelesai dengan logika CASE WHEN + COALESCE yang sama seperti UpdateBook.
        /// </summary>
        public static void UpdateBookStatus(int id, string status)
        {
            using (var db = OpenConnection())
            {
                db.Execute(@"UPDATE Ebooks SET StatusBaca = @status,
                                TanggalSelesai = CASE WHEN @status = 'Selesai' THEN COALESCE(TanggalSelesai, @sekarang) ELSE NULL END
                             WHERE Id = @id", new { id, status, sekarang = Now() });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menghapus buku berdasarkan Id; seluruh catatan terkait di tabel Notes otomatis terhapus (ON DELETE CASCADE).</summary>
        public static void DeleteBook(int id)
        {
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM Ebooks WHERE Id = @id", new { id });
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 3. OPERASI NOTES (CATATAN MEMBACA) ====================

        /// <summary>Mengambil seluruh catatan terbaru dilengkapi JudulBuku &amp; Kategori lewat INNER JOIN ke Ebooks.</summary>
        public static List<Note> GetNotes()
        {
            using var db = OpenConnection();
            return db.Query<Note>(@"
                SELECT n.Id, n.EbookId, e.Judul AS JudulBuku, e.Kategori AS Kategori, n.JudulCatatan, n.IsiCatatan, n.TanggalDibuat
                FROM Notes n INNER JOIN Ebooks e ON e.Id = n.EbookId
                ORDER BY n.Id DESC").ToList();
        }

        /// <summary>Menyimpan catatan baru yang terikat pada satu buku (EbookId).</summary>
        public static void AddNote(Note n)
        {
            using (var db = OpenConnection())
            {
                db.Execute(@"INSERT INTO Notes (EbookId, JudulCatatan, IsiCatatan, TanggalDibuat)
                             VALUES (@EbookId, @JudulCatatan, @IsiCatatan, @tanggal)",
                    new { n.EbookId, n.JudulCatatan, n.IsiCatatan, tanggal = Now() });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Memperbarui buku terkait, judul, dan isi catatan yang sudah ada.</summary>
        public static void UpdateNote(Note n)
        {
            using (var db = OpenConnection())
            {
                db.Execute(@"UPDATE Notes SET EbookId = @EbookId, JudulCatatan = @JudulCatatan, IsiCatatan = @IsiCatatan
                             WHERE Id = @Id", new { n.EbookId, n.JudulCatatan, n.IsiCatatan, n.Id });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menghapus satu catatan berdasarkan Id.</summary>
        public static void DeleteNote(int id)
        {
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM Notes WHERE Id = @id", new { id });
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 4. OPERASI CATEGORIES (KELOLA KATEGORI) ====================

        /// <summary>Mengambil seluruh kategori terurut abjad beserta jumlah buku pada masing-masing kategori.</summary>
        public static List<Category> GetCategories()
        {
            using var db = OpenConnection();
            return db.Query<Category>(@"
                SELECT c.Id, c.NamaKategori,
                       (SELECT COUNT(*) FROM Ebooks e WHERE e.Kategori = c.NamaKategori COLLATE NOCASE) AS Jumlah
                FROM Categories c ORDER BY c.NamaKategori COLLATE NOCASE").ToList();
        }

        /// <summary>Menambah kategori baru; mengembalikan false jika nama sudah ada (INSERT OR IGNORE).</summary>
        public static bool AddCategory(string nama)
        {
            int rows;
            using (var db = OpenConnection())
            {
                rows = db.Execute("INSERT OR IGNORE INTO Categories (NamaKategori) VALUES (@nama)", new { nama = nama.Trim() });
            }
            if (rows > 0) AppEvents.RaiseDataChanged();
            return rows > 0;
        }

        /// <summary>Menghapus kategori tanpa menghapus bukunya; kolom Kategori pada buku terkait direset menjadi kosong.</summary>
        public static void DeleteCategory(int id)
        {
            using (var db = OpenConnection())
            {
                string? nama = db.ExecuteScalar<string?>("SELECT NamaKategori FROM Categories WHERE Id = @id", new { id });
                if (nama != null)
                    db.Execute("UPDATE Ebooks SET Kategori = '' WHERE Kategori = @nama COLLATE NOCASE", new { nama });
                db.Execute("DELETE FROM Categories WHERE Id = @id", new { id });
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 5. OPERASI TARGET MEMBACA TAHUNAN ====================

        /// <summary>Membaca target jumlah buku untuk tahun tertentu dari tabel Settings (0 jika belum diatur).</summary>
        public static int GetTarget(int year)
        {
            using var db = OpenConnection();
            string? v = db.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = @n", new { n = $"TargetBuku_{year}" });
            return int.TryParse(v, out var x) ? x : 0;
        }

        /// <summary>Menyimpan atau memperbarui target baca tahunan menggunakan pola Upsert (INSERT OR REPLACE).</summary>
        public static void SetTarget(int year, int value)
        {
            using (var db = OpenConnection())
            {
                db.Execute("INSERT OR REPLACE INTO Settings (Nama, Nilai) VALUES (@n, @v)",
                    new { n = $"TargetBuku_{year}", v = value.ToString() });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menghitung jumlah buku berstatus "Selesai" pada tahun tertentu (ekstraksi 4 digit tahun ISO-8601).</summary>
        public static int CountFinishedInYear(int year)
        {
            using var db = OpenConnection();
            return db.ExecuteScalar<int>(@"SELECT COUNT(*) FROM Ebooks WHERE StatusBaca = 'Selesai'
                AND substr(COALESCE(TanggalSelesai, TanggalDitambahkan), 1, 4) = @y", new { y = year.ToString() });
        }

        /// <summary>Mengambil daftar buku yang selesai dibaca pada tahun tertentu, diurutkan dari yang terbaru selesai.</summary>
        public static List<Ebook> GetFinishedBooks(int year)
        {
            using var db = OpenConnection();
            return db.Query<Ebook>(@"SELECT * FROM Ebooks WHERE StatusBaca = 'Selesai'
                AND substr(COALESCE(TanggalSelesai, TanggalDitambahkan), 1, 4) = @y
                ORDER BY COALESCE(TanggalSelesai, TanggalDitambahkan) DESC", new { y = year.ToString() }).ToList();
        }

        // ==================== 6. RINGKASAN DASHBOARD & STATISTIK PERIODE ====================

        /// <summary>Menghitung ringkasan jumlah buku per status baca dan total catatan dalam sekali agregasi GROUP BY.</summary>
        public static RingkasanData GetRingkasan()
        {
            var r = new RingkasanData();
            using var db = OpenConnection();
            foreach (var row in db.Query<StatusCount>("SELECT StatusBaca AS Status, COUNT(*) AS Jumlah FROM Ebooks GROUP BY StatusBaca"))
            {
                r.Total += row.Jumlah;
                switch (row.Status)
                {
                    case "Belum Dibaca": r.Belum = row.Jumlah; break;
                    case "Sedang Dibaca": r.Sedang = row.Jumlah; break;
                    case "Selesai": r.Selesai = row.Jumlah; break;
                    case "Referensi": r.Referensi = row.Jumlah; break;
                }
            }
            r.Catatan = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes");
            return r;
        }

        /// <summary>
        /// Menyusun data statistik koleksi untuk halaman Grafik (UC_Grafik):
        /// filter opsional mulai tanggal tertentu, distribusi status, buku per kategori, serta tren 12 bulan terakhir.
        /// </summary>
        public static StatistikData GetStatistik(DateTime? dari)
        {
            var books = GetBooks();
            var notes = GetNotes();
            if (dari.HasValue)
            {
                books = books.Where(b => (Theme.ParseDate(b.TanggalDitambahkan) ?? DateTime.MinValue) >= dari.Value).ToList();
                notes = notes.Where(n => (Theme.ParseDate(n.TanggalDibuat) ?? DateTime.MinValue) >= dari.Value).ToList();
            }

            var s = new StatistikData
            {
                Total = books.Count,
                Belum = books.Count(b => b.StatusBaca == "Belum Dibaca"),
                Sedang = books.Count(b => b.StatusBaca == "Sedang Dibaca"),
                Selesai = books.Count(b => b.StatusBaca == "Selesai"),
                Referensi = books.Count(b => b.StatusBaca == "Referensi"),
                Catatan = notes.Count
            };

            // Agregasi jumlah buku per kategori (diurutkan terbanyak di atas)
            s.PerKategori = books
                .GroupBy(b => string.IsNullOrWhiteSpace(b.Kategori) ? "Tanpa Kategori" : b.Kategori)
                .Select(g => new LabelCount { Label = g.Key, Jumlah = g.Count() })
                .OrderByDescending(x => x.Jumlah).ToList();

            // Agregasi tren aktivitas bulanan memakai SortedDictionary berkunci "yyyy-MM" agar terurut kronologis
            var bulan = new SortedDictionary<string, BulanCount>();
            BulanCount Get(string key)
            {
                if (!bulan.TryGetValue(key, out var bc)) bulan[key] = bc = new BulanCount { Bulan = key };
                return bc;
            }
            foreach (var b in books)
            {
                var d = Theme.ParseDate(b.TanggalDitambahkan);
                if (d.HasValue) Get(d.Value.ToString("yyyy-MM")).Ditambah++;
                if (b.StatusBaca == "Selesai")
                {
                    var f = Theme.ParseDate(b.TanggalSelesai ?? b.TanggalDitambahkan);
                    if (f.HasValue) Get(f.Value.ToString("yyyy-MM")).Selesai++;
                }
            }
            s.PerBulan = bulan.Values.TakeLast(12).ToList();
            return s;
        }

        // ==================== 7. KNOWLEDGE GRAPH (TRANSFORMASI RELASIONAL KE GRAF) ====================

        /// <summary>
        /// Membangun ulang tabel Nodes dan Edges dalam satu transaksi ACID
        /// berdasarkan relasi Buku ↔ Penulis (multi-penulis dipisah koma/titik koma), Buku ↔ Kategori, dan Buku ↔ Catatan.
        /// Dipanggil oleh UC_Grafik sebelum merender halaman HTML.
        /// </summary>
        public static void RebuildGraph()
        {
            using var db = OpenConnection();
            using var tx = db.BeginTransaction();

            // Bersihkan graf lama sebelum generasi ulang
            db.Execute("DELETE FROM Edges", transaction: tx);
            db.Execute("DELETE FROM Nodes", transaction: tx);

            var books = db.Query<Ebook>("SELECT * FROM Ebooks", transaction: tx).ToList();
            var notes = db.Query<Note>("SELECT Id, EbookId, JudulCatatan, IsiCatatan, TanggalDibuat FROM Notes", transaction: tx).ToList();

            // Cache deduplikasi simpul O(1) dengan prefiks namespace ("b", "p", "k", "n")
            var map = new Dictionary<string, int>();

            int GetNode(string key, string label, string tipe)
            {
                if (map.TryGetValue(key, out var existing)) return existing;
                int id = db.ExecuteScalar<int>(
                    "INSERT INTO Nodes (Label, Tipe) VALUES (@label, @tipe); SELECT last_insert_rowid();",
                    new { label, tipe }, tx);
                map[key] = id;
                return id;
            }

            void Link(int a, int b) =>
                db.Execute("INSERT INTO Edges (SourceNodeId, TargetNodeId) VALUES (@a, @b)", new { a, b }, tx);

            // Hubungkan tiap buku ke simpul penulis & kategorinya (penulis/kategori sama otomatis berbagi simpul)
            foreach (var b in books)
            {
                int bookNode = GetNode("b" + b.Id, b.Judul, "buku");

                foreach (var penulis in b.Penulis.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    Link(bookNode, GetNode("p" + penulis.ToLowerInvariant(), penulis, "penulis"));

                if (!string.IsNullOrWhiteSpace(b.Kategori))
                    Link(bookNode, GetNode("k" + b.Kategori.ToLowerInvariant(), b.Kategori, "kategori"));
            }

            // Hubungkan tiap catatan ke simpul buku sumbernya
            foreach (var n in notes)
            {
                if (!map.TryGetValue("b" + n.EbookId, out var bookNode)) continue;
                string label = string.IsNullOrWhiteSpace(n.JudulCatatan) ? "Catatan" : n.JudulCatatan;
                Link(bookNode, GetNode("n" + n.Id, label, "catatan"));
            }

            // Commit seluruh penulisan sekaligus (atomik & jauh lebih cepat di SQLite)
            tx.Commit();
        }

        /// <summary>Membaca seluruh simpul (Nodes) dan relasi (Edges) untuk divisualisasikan di GrafikHtml.</summary>
        public static GraphData GetGraph()
        {
            using var db = OpenConnection();
            return new GraphData
            {
                Nodes = db.Query<GraphNode>("SELECT Id, Label, Tipe FROM Nodes").ToList(),
                Edges = db.Query<GraphEdge>("SELECT SourceNodeId AS S, TargetNodeId AS T FROM Edges").ToList()
            };
        }
    }
}
