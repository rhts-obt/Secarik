using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using Dapper;

namespace AppPerpustakaan
{
    public class DatabaseHelper
    {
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

        public static string DbPath => Path.Combine(DbFolder, "perpustakaan.db");

        private static string connectionString => $"Data Source={DbPath}";

        /// <summary>Membuka koneksi SQLite dengan foreign key aktif (agar ON DELETE CASCADE berfungsi).</summary>
        public static SqliteConnection OpenConnection()
        {
            var conn = new SqliteConnection(connectionString);
            conn.Open();
            conn.Execute("PRAGMA foreign_keys = ON;");
            return conn;
        }

        private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        public static void InitializeDatabase()
        {
            Directory.CreateDirectory(DbFolder);

            using (IDbConnection db = OpenConnection())
            {
                // 1. Tabel Ebooks (metadata buku + path PDF)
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

                // 2. Tabel Notes (Catatan terikat ke ID buku)
                string createNotes = @"
                    CREATE TABLE IF NOT EXISTS Notes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EbookId INTEGER NOT NULL,
                        JudulCatatan TEXT NOT NULL DEFAULT '',
                        IsiCatatan TEXT,
                        TanggalDibuat TEXT NOT NULL,
                        FOREIGN KEY (EbookId) REFERENCES Ebooks(Id) ON DELETE CASCADE
                    );";

                // 3. Tabel Categories (daftar kategori buku, dikelola di Pengaturan)
                string createCategories = @"
                    CREATE TABLE IF NOT EXISTS Categories (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        NamaKategori TEXT NOT NULL UNIQUE COLLATE NOCASE
                    );";

                // 4. Tabel Settings (pasangan nama-nilai, mis. target membaca per tahun)
                string createSettings = @"
                    CREATE TABLE IF NOT EXISTS Settings (
                        Nama TEXT PRIMARY KEY,
                        Nilai TEXT
                    );";

                // 5. Tabel Nodes (Titik Visual Grafik)
                string createNodes = @"
                    CREATE TABLE IF NOT EXISTS Nodes (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Label TEXT NOT NULL,
                        Tipe TEXT NOT NULL DEFAULT 'buku'
                    );";

                // 6. Tabel Edges (Garis Relasi Grafik)
                string createEdges = @"
                    CREATE TABLE IF NOT EXISTS Edges (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SourceNodeId INTEGER NOT NULL,
                        TargetNodeId INTEGER NOT NULL,
                        FOREIGN KEY (SourceNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE,
                        FOREIGN KEY (TargetNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE
                    );";

                // Eksekusi pembuatan tabel
                db.Execute(createEbooks);
                db.Execute(createNotes);
                db.Execute(createCategories);
                db.Execute(createSettings);
                db.Execute(createNodes);
                db.Execute(createEdges);

                // Kategori bawaan jika masih kosong
                if (db.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories") == 0)
                {
                    foreach (var nama in new[] { "Umum", "Fiksi", "Sains & Teknologi", "Sejarah", "Pendidikan", "Bisnis & Manajemen", "Filsafat" })
                        db.Execute("INSERT OR IGNORE INTO Categories (NamaKategori) VALUES (@nama)", new { nama });
                }
            }
        }

        // ===================== EBOOKS =====================

        public static List<Ebook> GetBooks(string? cari = null, string? kategori = null, string? status = null, int? limit = null)
        {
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

        public static Ebook? GetBook(int id)
        {
            using var db = OpenConnection();
            return db.QueryFirstOrDefault<Ebook>("SELECT * FROM Ebooks WHERE Id = @id", new { id });
        }

        public static List<BookItem> GetBookItems()
        {
            using var db = OpenConnection();
            return db.Query<BookItem>("SELECT Id, Judul, Kategori FROM Ebooks ORDER BY Judul COLLATE NOCASE").ToList();
        }

        public static int AddBook(Ebook b)
        {
            b.TanggalDitambahkan = Now();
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

        public static void DeleteBook(int id)
        {
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM Ebooks WHERE Id = @id", new { id });
            }
            AppEvents.RaiseDataChanged();
        }

        // ===================== NOTES =====================

        public static List<Note> GetNotes()
        {
            using var db = OpenConnection();
            return db.Query<Note>(@"
                SELECT n.Id, n.EbookId, e.Judul AS JudulBuku, e.Kategori AS Kategori, n.JudulCatatan, n.IsiCatatan, n.TanggalDibuat
                FROM Notes n INNER JOIN Ebooks e ON e.Id = n.EbookId
                ORDER BY n.Id DESC").ToList();
        }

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

        public static void UpdateNote(Note n)
        {
            using (var db = OpenConnection())
            {
                db.Execute(@"UPDATE Notes SET EbookId = @EbookId, JudulCatatan = @JudulCatatan, IsiCatatan = @IsiCatatan
                             WHERE Id = @Id", new { n.EbookId, n.JudulCatatan, n.IsiCatatan, n.Id });
            }
            AppEvents.RaiseDataChanged();
        }

        public static void DeleteNote(int id)
        {
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM Notes WHERE Id = @id", new { id });
            }
            AppEvents.RaiseDataChanged();
        }

        // ===================== CATEGORIES =====================

        public static List<Category> GetCategories()
        {
            using var db = OpenConnection();
            return db.Query<Category>(@"
                SELECT c.Id, c.NamaKategori,
                       (SELECT COUNT(*) FROM Ebooks e WHERE e.Kategori = c.NamaKategori COLLATE NOCASE) AS Jumlah
                FROM Categories c ORDER BY c.NamaKategori COLLATE NOCASE").ToList();
        }

        /// <summary>Menambah kategori. Mengembalikan false jika nama sudah ada.</summary>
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

        /// <summary>Menghapus kategori; buku yang memakainya menjadi tanpa kategori.</summary>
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

        // ===================== TARGET MEMBACA =====================

        public static int GetTarget(int year)
        {
            using var db = OpenConnection();
            string? v = db.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = @n", new { n = $"TargetBuku_{year}" });
            return int.TryParse(v, out var x) ? x : 0;
        }

        public static void SetTarget(int year, int value)
        {
            using (var db = OpenConnection())
            {
                db.Execute("INSERT OR REPLACE INTO Settings (Nama, Nilai) VALUES (@n, @v)",
                    new { n = $"TargetBuku_{year}", v = value.ToString() });
            }
            AppEvents.RaiseDataChanged();
        }

        public static int CountFinishedInYear(int year)
        {
            using var db = OpenConnection();
            return db.ExecuteScalar<int>(@"SELECT COUNT(*) FROM Ebooks WHERE StatusBaca = 'Selesai'
                AND substr(COALESCE(TanggalSelesai, TanggalDitambahkan), 1, 4) = @y", new { y = year.ToString() });
        }

        public static List<Ebook> GetFinishedBooks(int year)
        {
            using var db = OpenConnection();
            return db.Query<Ebook>(@"SELECT * FROM Ebooks WHERE StatusBaca = 'Selesai'
                AND substr(COALESCE(TanggalSelesai, TanggalDitambahkan), 1, 4) = @y
                ORDER BY COALESCE(TanggalSelesai, TanggalDitambahkan) DESC", new { y = year.ToString() }).ToList();
        }

        // ===================== RINGKASAN & STATISTIK =====================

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

            s.PerKategori = books
                .GroupBy(b => string.IsNullOrWhiteSpace(b.Kategori) ? "Tanpa Kategori" : b.Kategori)
                .Select(g => new LabelCount { Label = g.Key, Jumlah = g.Count() })
                .OrderByDescending(x => x.Jumlah).ToList();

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

        // ===================== KNOWLEDGE GRAPH =====================

        /// <summary>Membangun ulang tabel Nodes/Edges dari relasi Buku, Penulis, Kategori, dan Catatan.</summary>
        public static void RebuildGraph()
        {
            using var db = OpenConnection();
            using var tx = db.BeginTransaction();

            db.Execute("DELETE FROM Edges", transaction: tx);
            db.Execute("DELETE FROM Nodes", transaction: tx);

            var books = db.Query<Ebook>("SELECT * FROM Ebooks", transaction: tx).ToList();
            var notes = db.Query<Note>("SELECT Id, EbookId, JudulCatatan, IsiCatatan, TanggalDibuat FROM Notes", transaction: tx).ToList();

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

            foreach (var b in books)
            {
                int bookNode = GetNode("b" + b.Id, b.Judul, "buku");

                foreach (var penulis in b.Penulis.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    Link(bookNode, GetNode("p" + penulis.ToLowerInvariant(), penulis, "penulis"));

                if (!string.IsNullOrWhiteSpace(b.Kategori))
                    Link(bookNode, GetNode("k" + b.Kategori.ToLowerInvariant(), b.Kategori, "kategori"));
            }

            foreach (var n in notes)
            {
                if (!map.TryGetValue("b" + n.EbookId, out var bookNode)) continue;
                string label = string.IsNullOrWhiteSpace(n.JudulCatatan) ? "Catatan" : n.JudulCatatan;
                Link(bookNode, GetNode("n" + n.Id, label, "catatan"));
            }

            tx.Commit();
        }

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
