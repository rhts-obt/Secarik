// ============================================================================
// FILE        : DatabaseHelper.cs
// PERAN       : Lapisan akses data (DAL) SQLite menggunakan Micro-ORM Dapper:
//               - Konfigurasi path, koneksi, versi skema (CurrentSchemaVersion = 2)
//               - Migrasi berversi atomik v1 -> v2 (CR-009) + pemeriksaan integritas
//               - Pencadangan online SQLite & pemulihan tervalidasi (CR-002)
//               - Operasi Ebooks (termasuk hapus buku tanpa menghapus catatan, CR-010)
//               - Operasi Categories (atomik), Target Membaca, Statistik (CR-022),
//                 dan Knowledge Graph Berarah + Catatan Mandiri (CR-016)
// PASANGAN    : DatabaseHelper.Zettelkasten.cs (partial class untuk Notes V3,
//               NoteSources, NoteMentions, Tags, Drafts, Projects, & Markdown)
// LOKASI DB   : %LocalAppData%\Secarik\perpustakaan.db
// ============================================================================

using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;
using Dapper;

namespace AppPerpustakaan
{
    /// <summary>
    /// Pengelola seluruh operasi database lokal SQLite (partial class bersama DatabaseHelper.Zettelkasten.cs).
    /// </summary>
    public partial class DatabaseHelper
    {
        // ==================== 1. KONSTANTA SKEMA, PATH & KONEKSI ====================

        public const int CurrentSchemaVersion = 2;

        /// <summary>
        /// Hook khusus pengujian otomatis (U-03 / A3) untuk menyimulasikan kegagalan penulisan
        /// di tengah transaksi migrasi; otomatis direset ke false saat terpicu.
        /// </summary>
        public static bool SimulateMigrationFailureOnce { get; set; }

        /// <summary>Hook khusus pengujian otomatis (A2 / U-06) untuk menyimulasikan kegagalan tulis database.</summary>
        public static bool SimulateWriteFailureOnce { get; set; }

        private static void CheckSimulatedWriteFailure()
        {
            if (SimulateWriteFailureOnce)
            {
                SimulateWriteFailureOnce = false;
                throw new IOException("Simulasi kegagalan penulisan basis data (disk terkunci / read-only).");
            }
        }

        public static string DbFolder
        {
            get
            {
                string? customDir = Environment.GetEnvironmentVariable("SECARIK_DATA_DIR");
                if (!string.IsNullOrWhiteSpace(customDir))
                    return customDir;

                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Secarik");
                string folderLama = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PustakaKu");
                if (!Directory.Exists(folder) && Directory.Exists(folderLama))
                {
                    try { Directory.Move(folderLama, folder); } catch { }
                }
                return folder;
            }
        }

        public static string BackupFolder => Path.Combine(DbFolder, "Backups");
        public static string DbPath => Path.Combine(DbFolder, "perpustakaan.db");
        private static string BuildConnectionString(string path, bool pooling = true) =>
            $"Data Source={path};Pooling={(pooling ? "True" : "False")}";

        public static SqliteConnection OpenConnection() => OpenConnectionForPath(DbPath, enableForeignKeys: true, pooling: true);

        private static SqliteConnection OpenConnectionForPath(string dbFilePath, bool enableForeignKeys = true, bool pooling = true)
        {
            var conn = new SqliteConnection(BuildConnectionString(dbFilePath, pooling));
            conn.Open();
            conn.Execute(enableForeignKeys ? "PRAGMA foreign_keys = ON;" : "PRAGMA foreign_keys = OFF;");
            return conn;
        }

        private static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        // ==================== 2. INISIALISASI & MIGRASI SKEMA BERVERSI (v1 -> v2) ====================

        /// <summary>
        /// Menginisialisasi skema v2 pada database baru atau menjalankan migrasi atomik berversi
        /// dari database v1 lama tanpa kehilangan catatan, ID, maupun relasi.
        /// Menolak skema yang lebih baru daripada CurrentSchemaVersion.
        /// </summary>
        public static void InitializeDatabase() => InitializeDatabaseAtPath(DbPath, createBackupBeforeMigrate: true);

        internal static void InitializeDatabaseAtPath(string targetDbPath, bool createBackupBeforeMigrate)
        {
            string dir = Path.GetDirectoryName(targetDbPath) ?? DbFolder;
            Directory.CreateDirectory(dir);

            bool hasSettingsTable;
            bool hasNotesTable;
            int schemaVer = 0;
            bool notesHasCascadeOrMissingV2 = false;

            using (var probe = OpenConnectionForPath(targetDbPath, enableForeignKeys: true, pooling: false))
            {
                hasSettingsTable = TableExists(probe, "Settings");
                hasNotesTable = TableExists(probe, "Notes");
                if (hasSettingsTable)
                {
                    string? rawVer = probe.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = 'SchemaVersion'");
                    if (int.TryParse(rawVer, out int parsedVer))
                        schemaVer = parsedVer;
                }

                if (schemaVer > CurrentSchemaVersion)
                {
                    throw new InvalidOperationException(
                        $"Versi skema basis data (v{schemaVer}) lebih baru daripada versi yang didukung aplikasi Secarik ini (v{CurrentSchemaVersion}). " +
                        "Gunakan versi aplikasi yang lebih baru atau pulihkan cadangan yang kompatibel.");
                }

                if (hasNotesTable)
                {
                    string notesSql = probe.ExecuteScalar<string?>("SELECT sql FROM sqlite_master WHERE type='table' AND name='Notes'") ?? "";
                    bool hasJenisCol = ColumnExists(probe, "Notes", "Jenis");
                    bool hasCascade = notesSql.Contains("ON DELETE CASCADE", StringComparison.OrdinalIgnoreCase);
                    notesHasCascadeOrMissingV2 = !hasJenisCol || hasCascade || schemaVer < 2;
                }
            }

            if (!hasNotesTable)
            {
                // Instalasi baru / basis data kosong -> bangun langsung Skema v2 lengkap
                using var db = OpenConnectionForPath(targetDbPath, enableForeignKeys: true, pooling: false);
                using var tx = db.BeginTransaction();
                CreateAllV2TablesAndIndexes(db, tx);
                SeedDefaultCategoriesIfEmpty(db, tx);
                db.Execute("INSERT OR REPLACE INTO Settings (Nama, Nilai) VALUES ('SchemaVersion', @v)",
                    new { v = CurrentSchemaVersion.ToString() }, tx);
                tx.Commit();
                return;
            }

            if (notesHasCascadeOrMissingV2)
            {
                // Basis data lama (v1.x) -> jalankan pencadangan pra-migrasi lalu migrasi atomik ke v2
                if (createBackupBeforeMigrate && File.Exists(targetDbPath))
                {
                    string backupDir = Path.Combine(dir, "Backups");
                    Directory.CreateDirectory(backupDir);
                    string preMigPath = Path.Combine(backupDir, $"perpustakaan.pre-v2-{DateTime.Now:yyyyMMdd-HHmmss-fff}.db");
                    PerformOnlineBackup(targetDbPath, preMigPath);
                }

                MigrateV1ToV2(targetDbPath);
                return;
            }

            // Sudah v2 -> pastikan seluruh tabel/kolom/indeks pendukung tersedia secara idempotent tanpa menimpa pilihan pengguna
            using (var db = OpenConnectionForPath(targetDbPath, enableForeignKeys: true, pooling: false))
            {
                using var tx = db.BeginTransaction();
                CreateAllV2TablesAndIndexes(db, tx);
                EnsureV2ColumnUpgrades(db, tx);
                SeedDefaultCategoriesIfEmpty(db, tx);
                db.Execute("INSERT OR REPLACE INTO Settings (Nama, Nilai) VALUES ('SchemaVersion', @v)",
                    new { v = CurrentSchemaVersion.ToString() }, tx);
                tx.Commit();
            }
        }

        private static bool TableExists(IDbConnection db, string tableName, IDbTransaction? tx = null) =>
            db.ExecuteScalar<int>("SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name=@name",
                new { name = tableName }, tx) > 0;

        private static bool ColumnExists(IDbConnection db, string tableName, string columnName, IDbTransaction? tx = null)
        {
            var cols = db.Query($"PRAGMA table_info({tableName});", transaction: tx);
            foreach (var c in cols)
            {
                string? n = (string?)c.name;
                if (string.Equals(n, columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static void CreateAllV2TablesAndIndexes(IDbConnection db, IDbTransaction? tx = null)
        {
            db.Execute(@"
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
                    TanggalSelesai TEXT,
                    HalamanTerakhir INTEGER
                );

                CREATE TABLE IF NOT EXISTS Notes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EbookId INTEGER NULL,
                    Jenis TEXT NOT NULL DEFAULT 'Ide',
                    JudulCatatan TEXT NOT NULL DEFAULT '',
                    IsiCatatan TEXT NOT NULL DEFAULT '',
                    IsiFormat TEXT NOT NULL DEFAULT '',
                    FormatIsi TEXT NOT NULL DEFAULT 'plain',
                    IsFavorite INTEGER NOT NULL DEFAULT 0,
                    TanggalDibuat TEXT NOT NULL,
                    TanggalDiubah TEXT NOT NULL,
                    FOREIGN KEY (EbookId) REFERENCES Ebooks(Id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS NoteSources (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NoteId INTEGER NOT NULL,
                    EbookId INTEGER NULL,
                    JudulBukuSnapshot TEXT NOT NULL DEFAULT '',
                    PenulisSnapshot TEXT NOT NULL DEFAULT '',
                    KategoriSnapshot TEXT NOT NULL DEFAULT '',
                    FilePathSnapshot TEXT NOT NULL DEFAULT '',
                    Halaman INTEGER NULL,
                    Kutipan TEXT NOT NULL DEFAULT '',
                    Urutan INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (NoteId) REFERENCES Notes(Id) ON DELETE CASCADE,
                    FOREIGN KEY (EbookId) REFERENCES Ebooks(Id) ON DELETE SET NULL
                );

                CREATE TABLE IF NOT EXISTS NoteMentions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SourceNoteId INTEGER NOT NULL,
                    OccurrenceOrder INTEGER NOT NULL,
                    RawToken TEXT NOT NULL DEFAULT '',
                    DisplayLabel TEXT NOT NULL DEFAULT '',
                    CustomAlias TEXT NULL,
                    TargetNoteId INTEGER NULL,
                    Status TEXT NOT NULL DEFAULT 'Belum terhubung',
                    FOREIGN KEY (SourceNoteId) REFERENCES Notes(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS NoteLinks (
                    SourceNoteId INTEGER NOT NULL,
                    TargetNoteId INTEGER NOT NULL,
                    PRIMARY KEY (SourceNoteId, TargetNoteId),
                    FOREIGN KEY (SourceNoteId) REFERENCES Notes(Id) ON DELETE CASCADE,
                    FOREIGN KEY (TargetNoteId) REFERENCES Notes(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Tags (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaNorm TEXT NOT NULL UNIQUE,
                    NamaTampil TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS NoteTags (
                    NoteId INTEGER NOT NULL,
                    TagId INTEGER NOT NULL,
                    PRIMARY KEY (NoteId, TagId),
                    FOREIGN KEY (NoteId) REFERENCES Notes(Id) ON DELETE CASCADE,
                    FOREIGN KEY (TagId) REFERENCES Tags(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS NoteDrafts (
                    DraftKey TEXT PRIMARY KEY,
                    NoteId INTEGER NULL,
                    Jenis TEXT NOT NULL DEFAULT 'Ide',
                    JudulCatatan TEXT NOT NULL DEFAULT '',
                    IsiCatatan TEXT NOT NULL DEFAULT '',
                    IsiFormat TEXT NOT NULL DEFAULT '',
                    FormatIsi TEXT NOT NULL DEFAULT 'plain',
                    IsFavorite INTEGER NOT NULL DEFAULT 0,
                    SourcesJson TEXT NOT NULL DEFAULT '[]',
                    TagsJson TEXT NOT NULL DEFAULT '[]',
                    MentionsJson TEXT NOT NULL DEFAULT '[]',
                    BaseUpdatedAt TEXT NULL,
                    SavedAt TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Projects (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaProyek TEXT NOT NULL,
                    Deskripsi TEXT NOT NULL DEFAULT '',
                    IsArchived INTEGER NOT NULL DEFAULT 0,
                    TanggalDibuat TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS ProjectNotes (
                    ProjectId INTEGER NOT NULL,
                    NoteId INTEGER NOT NULL,
                    Posisi INTEGER NOT NULL DEFAULT 0,
                    CatatanProyek TEXT NOT NULL DEFAULT '',
                    PRIMARY KEY (ProjectId, NoteId),
                    FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE,
                    FOREIGN KEY (NoteId) REFERENCES Notes(Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS MigrationConflicts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NoteId INTEGER NOT NULL,
                    JenisKonflik TEXT NOT NULL,
                    Detail TEXT NOT NULL,
                    Tanggal TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaKategori TEXT NOT NULL UNIQUE COLLATE NOCASE
                );

                CREATE TABLE IF NOT EXISTS Settings (
                    Nama TEXT PRIMARY KEY,
                    Nilai TEXT
                );

                CREATE TABLE IF NOT EXISTS Nodes (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Label TEXT NOT NULL,
                    Tipe TEXT NOT NULL DEFAULT 'buku',
                    EntityId INTEGER NULL,
                    SubTipe TEXT NOT NULL DEFAULT '',
                    Standalone INTEGER NOT NULL DEFAULT 0
                );

                CREATE TABLE IF NOT EXISTS Edges (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    SourceNodeId INTEGER NOT NULL,
                    TargetNodeId INTEGER NOT NULL,
                    Directed INTEGER NOT NULL DEFAULT 0,
                    FOREIGN KEY (SourceNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE,
                    FOREIGN KEY (TargetNodeId) REFERENCES Nodes(Id) ON DELETE CASCADE
                );

                CREATE INDEX IF NOT EXISTS idx_notes_jenis ON Notes(Jenis);
                CREATE INDEX IF NOT EXISTS idx_notes_fav ON Notes(IsFavorite);
                CREATE INDEX IF NOT EXISTS idx_notesources_note ON NoteSources(NoteId);
                CREATE INDEX IF NOT EXISTS idx_notesources_book ON NoteSources(EbookId);
                CREATE INDEX IF NOT EXISTS idx_notementions_source ON NoteMentions(SourceNoteId);
                CREATE INDEX IF NOT EXISTS idx_notementions_target ON NoteMentions(TargetNoteId);
                CREATE INDEX IF NOT EXISTS idx_notelinks_target ON NoteLinks(TargetNoteId);
                CREATE INDEX IF NOT EXISTS idx_projectnotes_note ON ProjectNotes(NoteId);
            ", transaction: tx);
        }

        private static void EnsureV2ColumnUpgrades(IDbConnection db, IDbTransaction tx)
        {
            if (!ColumnExists(db, "Ebooks", "HalamanTerakhir", tx))
                db.Execute("ALTER TABLE Ebooks ADD COLUMN HalamanTerakhir INTEGER NULL;", transaction: tx);
            if (!ColumnExists(db, "Nodes", "EntityId", tx))
                db.Execute("ALTER TABLE Nodes ADD COLUMN EntityId INTEGER NULL;", transaction: tx);
            if (!ColumnExists(db, "Nodes", "SubTipe", tx))
                db.Execute("ALTER TABLE Nodes ADD COLUMN SubTipe TEXT NOT NULL DEFAULT '';", transaction: tx);
            if (!ColumnExists(db, "Nodes", "Standalone", tx))
                db.Execute("ALTER TABLE Nodes ADD COLUMN Standalone INTEGER NOT NULL DEFAULT 0;", transaction: tx);
            if (!ColumnExists(db, "Edges", "Directed", tx))
                db.Execute("ALTER TABLE Edges ADD COLUMN Directed INTEGER NOT NULL DEFAULT 0;", transaction: tx);
        }

        private static void SeedDefaultCategoriesIfEmpty(IDbConnection db, IDbTransaction? tx = null)
        {
            if (db.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories", transaction: tx) == 0)
            {
                foreach (var nama in new[] { "Umum", "Fiksi", "Sains & Teknologi", "Sejarah", "Pendidikan", "Bisnis & Manajemen", "Filsafat" })
                    db.Execute("INSERT OR IGNORE INTO Categories (NamaKategori) VALUES (@nama)", new { nama }, tx);
            }
        }

        private sealed class LegacyNoteRow
        {
            public int Id { get; set; }
            public int? EbookId { get; set; }
            public string? Jenis { get; set; }
            public string? JudulCatatan { get; set; }
            public string? IsiCatatan { get; set; }
            public string? IsiFormat { get; set; }
            public string? FormatIsi { get; set; }
            public int IsFavorite { get; set; }
            public string? TanggalDibuat { get; set; }
            public string? TanggalDiubah { get; set; }
        }

        /// <summary>
        /// Migrasi transaksional berversi dari skema v1 ke skema v2 (CR-009):
        /// - Mengubah seluruh catatan lama menjadi jenis "Referensi" dengan ID utuh.
        /// - Menghapus ON DELETE CASCADE dari Ebooks ke Notes (diganti ON DELETE SET NULL + NoteSources).
        /// - Mencatat tautan ambigu (judul kembar) ke MigrationConflicts tanpa memilih kandidat pertama secara otomatis.
        /// - Memverifikasi jumlah, ID, isi teks, dan integritas kunci asing sebelum Commit; Rollback penuh bila gagal.
        /// </summary>
        private static void MigrateV1ToV2(string targetDbPath)
        {
            // PRAGMA foreign_keys harus OFF di luar transaksi saat mengganti struktur tabel Notes agar DROP TABLE tidak memicu cascade
            using var db = OpenConnectionForPath(targetDbPath, enableForeignKeys: false, pooling: false);
            using var tx = db.BeginTransaction();
            try
            {
                // Pastikan tabel dasar lama ada sebelum inventarisasi
                if (!TableExists(db, "Ebooks", tx))
                    CreateAllV2TablesAndIndexes(db, tx);
                if (!TableExists(db, "Categories", tx))
                    db.Execute("CREATE TABLE Categories (Id INTEGER PRIMARY KEY AUTOINCREMENT, NamaKategori TEXT NOT NULL UNIQUE COLLATE NOCASE);", transaction: tx);
                if (!TableExists(db, "Settings", tx))
                    db.Execute("CREATE TABLE Settings (Nama TEXT PRIMARY KEY, Nilai TEXT);", transaction: tx);

                // 1. Inventarisasi pra-migrasi
                var preBooks = db.Query<Ebook>("SELECT * FROM Ebooks ORDER BY Id", transaction: tx).ToList();
                var preBookMap = preBooks.ToDictionary(b => b.Id);
                int preCatCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories", transaction: tx);
                int preSettingCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Settings", transaction: tx);

                bool hadJenis = ColumnExists(db, "Notes", "Jenis", tx);
                bool hadIsiFormat = ColumnExists(db, "Notes", "IsiFormat", tx);
                bool hadFormatIsi = ColumnExists(db, "Notes", "FormatIsi", tx);
                bool hadFav = ColumnExists(db, "Notes", "IsFavorite", tx);
                bool hadDiubah = ColumnExists(db, "Notes", "TanggalDiubah", tx);

                string selectLegacyNotes = $@"
                    SELECT Id,
                           EbookId,
                           {(hadJenis ? "Jenis" : "'Referensi' AS Jenis")},
                           JudulCatatan,
                           IsiCatatan,
                           {(hadIsiFormat ? "IsiFormat" : "'' AS IsiFormat")},
                           {(hadFormatIsi ? "FormatIsi" : "'plain' AS FormatIsi")},
                           {(hadFav ? "IsFavorite" : "0 AS IsFavorite")},
                           TanggalDibuat,
                           {(hadDiubah ? "TanggalDiubah" : "TanggalDibuat AS TanggalDiubah")}
                    FROM Notes ORDER BY Id;";

                var legacyNotes = db.Query<LegacyNoteRow>(selectLegacyNotes, transaction: tx).ToList();

                bool hadNoteSources = TableExists(db, "NoteSources", tx);
                var existingSources = hadNoteSources
                    ? db.Query<NoteSource>("SELECT * FROM NoteSources ORDER BY NoteId, Urutan, Id", transaction: tx).ToList()
                    : new List<NoteSource>();

                // 2. Bangun tabel Notes pengganti yang aman tanpa ON DELETE CASCADE ke Ebooks
                db.Execute("DROP TABLE IF EXISTS Notes_v2_mig;", transaction: tx);
                db.Execute(@"
                    CREATE TABLE Notes_v2_mig (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        EbookId INTEGER NULL,
                        Jenis TEXT NOT NULL DEFAULT 'Referensi',
                        JudulCatatan TEXT NOT NULL DEFAULT '',
                        IsiCatatan TEXT NOT NULL DEFAULT '',
                        IsiFormat TEXT NOT NULL DEFAULT '',
                        FormatIsi TEXT NOT NULL DEFAULT 'plain',
                        IsFavorite INTEGER NOT NULL DEFAULT 0,
                        TanggalDibuat TEXT NOT NULL,
                        TanggalDiubah TEXT NOT NULL,
                        FOREIGN KEY (EbookId) REFERENCES Ebooks(Id) ON DELETE SET NULL
                    );", transaction: tx);

                string sekarang = Now();
                var pendingConflicts = new List<MigrationConflict>();

                foreach (var ln in legacyNotes)
                {
                    int? validBookId = ln.EbookId.HasValue && preBookMap.ContainsKey(ln.EbookId.Value)
                        ? ln.EbookId.Value
                        : null;

                    if (ln.EbookId.HasValue && !validBookId.HasValue)
                    {
                        pendingConflicts.Add(new MigrationConflict
                        {
                            NoteId = ln.Id,
                            JenisKonflik = "SumberTidakDitemukan",
                            Detail = $"EbookId lama #{ln.EbookId.Value} tidak ditemukan di tabel Ebooks; catatan tetap dipertahankan sebagai 'Di luar koleksi'.",
                            Tanggal = sekarang
                        });
                    }

                    string jenis = string.IsNullOrWhiteSpace(ln.Jenis) ? NoteTypes.Referensi : NoteTypes.Normalize(ln.Jenis);
                    string tglBuat = string.IsNullOrWhiteSpace(ln.TanggalDibuat) ? sekarang : ln.TanggalDibuat!;
                    string tglUbah = string.IsNullOrWhiteSpace(ln.TanggalDiubah) ? tglBuat : ln.TanggalDiubah!;

                    db.Execute(@"
                        INSERT INTO Notes_v2_mig (Id, EbookId, Jenis, JudulCatatan, IsiCatatan, IsiFormat, FormatIsi, IsFavorite, TanggalDibuat, TanggalDiubah)
                        VALUES (@Id, @EbookId, @Jenis, @Judul, @Isi, @IsiFormat, @FormatIsi, @Fav, @Dibuat, @Diubah);",
                        new
                        {
                            ln.Id,
                            EbookId = validBookId,
                            Jenis = jenis,
                            Judul = ln.JudulCatatan ?? "",
                            Isi = ln.IsiCatatan ?? "",
                            IsiFormat = ln.IsiFormat ?? "",
                            FormatIsi = string.IsNullOrWhiteSpace(ln.FormatIsi) ? "plain" : ln.FormatIsi,
                            Fav = ln.IsFavorite,
                            Dibuat = tglBuat,
                            Diubah = tglUbah
                        }, tx);
                }

                db.Execute("DROP TABLE Notes;", transaction: tx);
                db.Execute("ALTER TABLE Notes_v2_mig RENAME TO Notes;", transaction: tx);

                if (legacyNotes.Count > 0 && TableExists(db, "sqlite_sequence", tx))
                {
                    int maxNoteId = legacyNotes.Max(x => x.Id);
                    db.Execute("DELETE FROM sqlite_sequence WHERE name = 'Notes';", transaction: tx);
                    db.Execute("INSERT INTO sqlite_sequence (name, seq) VALUES ('Notes', @seq);", new { seq = maxNoteId }, tx);
                }

                // 3. Pastikan seluruh tabel & kolom v2 lainnya lengkap
                CreateAllV2TablesAndIndexes(db, tx);
                EnsureV2ColumnUpgrades(db, tx);

                // 4. Salin rujukan buku lama ke NoteSources tanpa duplikasi
                var notesWithSources = existingSources.Select(s => s.NoteId).ToHashSet();
                foreach (var ln in legacyNotes)
                {
                    if (notesWithSources.Contains(ln.Id)) continue;
                    if (ln.EbookId.HasValue)
                    {
                        preBookMap.TryGetValue(ln.EbookId.Value, out var bk);
                        db.Execute(@"
                            INSERT INTO NoteSources (NoteId, EbookId, JudulBukuSnapshot, PenulisSnapshot, KategoriSnapshot, FilePathSnapshot, Halaman, Kutipan, Urutan)
                            VALUES (@NoteId, @EbookId, @Judul, @Penulis, @Kategori, @Path, NULL, '', 0);",
                            new
                            {
                                NoteId = ln.Id,
                                EbookId = bk != null ? (int?)bk.Id : null,
                                Judul = bk?.Judul ?? $"Buku lama #{ln.EbookId.Value}",
                                Penulis = bk?.Penulis ?? "",
                                Kategori = bk?.Kategori ?? "",
                                Path = bk?.FilePath ?? ""
                            }, tx);
                    }
                }

                // Hook simulasi kegagalan di tengah migrasi (U-03 / A3)
                if (SimulateMigrationFailureOnce)
                {
                    SimulateMigrationFailureOnce = false;
                    throw new IOException("Simulasi kegagalan di tengah transaksi migrasi skema v1 -> v2.");
                }

                // 5. Bangun NoteMentions & NoteLinks dengan aturan ketat anti-tebak judul kembar
                var migratedNotes = LoadAllNotesInternal(db, tx);
                bool hadMentions = db.ExecuteScalar<int>("SELECT COUNT(*) FROM NoteMentions", transaction: tx) > 0;
                if (!hadMentions)
                {
                    db.Execute("DELETE FROM NoteLinks;", transaction: tx);
                    foreach (var src in migratedNotes)
                    {
                        var mentions = NoteLinkHelper.ExtractMentions(src.IsiCatatan, savedBindings: null, migratedNotes, src.Id);
                        foreach (var m in mentions)
                        {
                            db.Execute(@"
                                INSERT INTO NoteMentions (SourceNoteId, OccurrenceOrder, RawToken, DisplayLabel, CustomAlias, TargetNoteId, Status)
                                VALUES (@SourceNoteId, @OccurrenceOrder, @RawToken, @DisplayLabel, @CustomAlias, @TargetNoteId, @Status);",
                                new
                                {
                                    SourceNoteId = src.Id,
                                    m.OccurrenceOrder,
                                    m.RawToken,
                                    m.DisplayLabel,
                                    m.CustomAlias,
                                    m.TargetNoteId,
                                    m.Status
                                }, tx);

                            if (m.TargetNoteId.HasValue && m.TargetNoteId.Value != src.Id)
                            {
                                db.Execute("INSERT OR IGNORE INTO NoteLinks (SourceNoteId, TargetNoteId) VALUES (@s, @t);",
                                    new { s = src.Id, t = m.TargetNoteId.Value }, tx);
                            }
                            else if (m.Status == "Ambigu")
                            {
                                pendingConflicts.Add(new MigrationConflict
                                {
                                    NoteId = src.Id,
                                    JenisKonflik = "TautanAmbigu",
                                    Detail = $"Token [[{m.RawToken}]] memiliki lebih dari satu kandidat judul yang sama; ditandai 'Ambigu' untuk pemilihan eksplisit.",
                                    Tanggal = sekarang
                                });
                            }
                            else if (m.Status == "Belum terhubung")
                            {
                                pendingConflicts.Add(new MigrationConflict
                                {
                                    NoteId = src.Id,
                                    JenisKonflik = "TargetTidakDitemukan",
                                    Detail = $"Token [[{m.RawToken}]] belum memiliki catatan tujuan yang cocok.",
                                    Tanggal = sekarang
                                });
                            }
                        }
                    }
                }

                foreach (var c in pendingConflicts)
                {
                    db.Execute(@"INSERT INTO MigrationConflicts (NoteId, JenisKonflik, Detail, Tanggal)
                                 VALUES (@NoteId, @JenisKonflik, @Detail, @Tanggal);", c, tx);
                }

                SeedDefaultCategoriesIfEmpty(db, tx);

                // 6. Verifikasi kecocokan jumlah, ID, teks, dan kunci asing sebelum commit
                int postBookCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Ebooks", transaction: tx);
                int postNoteCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes", transaction: tx);
                int postCatCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Categories", transaction: tx);
                int postSettingCount = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Settings", transaction: tx);

                if (postBookCount != preBooks.Count || postNoteCount != legacyNotes.Count || postCatCount < preCatCount || postSettingCount < preSettingCount)
                    throw new InvalidDataException("Verifikasi pasca-migrasi gagal: jumlah rekaman tidak cocok dengan inventaris awal.");

                foreach (var ln in legacyNotes)
                {
                    var check = db.QueryFirstOrDefault<LegacyNoteRow>(
                        "SELECT Id, JudulCatatan, IsiCatatan, TanggalDibuat FROM Notes WHERE Id = @Id",
                        new { ln.Id }, tx);
                    if (check == null ||
                        !string.Equals(check.JudulCatatan ?? "", ln.JudulCatatan ?? "", StringComparison.Ordinal) ||
                        !string.Equals(check.IsiCatatan ?? "", ln.IsiCatatan ?? "", StringComparison.Ordinal))
                    {
                        throw new InvalidDataException($"Verifikasi pasca-migrasi gagal pada catatan ID #{ln.Id}.");
                    }
                }

                var fkErrors = db.Query("PRAGMA foreign_key_check;", transaction: tx).ToList();
                if (fkErrors.Count > 0)
                    throw new InvalidDataException($"Verifikasi kunci asing gagal ({fkErrors.Count} pelanggaran terdeteksi).");

                string integrity = db.ExecuteScalar<string?>("PRAGMA quick_check;", transaction: tx) ?? "";
                if (!string.Equals(integrity, "ok", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Pemeriksaan integritas SQLite pasca-migrasi gagal: " + integrity);

                db.Execute("INSERT OR REPLACE INTO Settings (Nama, Nilai) VALUES ('SchemaVersion', @v);",
                    new { v = CurrentSchemaVersion.ToString() }, tx);

                tx.Commit();
            }
            catch
            {
                try { tx.Rollback(); } catch { }
                throw;
            }
        }

        public static int GetSchemaVersion()
        {
            using var db = OpenConnection();
            string? v = db.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = 'SchemaVersion'");
            return int.TryParse(v, out int ver) ? ver : 1;
        }

        public static List<MigrationConflict> GetMigrationConflicts()
        {
            using var db = OpenConnection();
            return db.Query<MigrationConflict>("SELECT * FROM MigrationConflicts ORDER BY Id DESC").ToList();
        }

        // ==================== 3. PENCADANGAN & PEMULIHAN DATABASE (A1 · CR-002) ====================

        private static void PerformOnlineBackup(string sourceDbFile, string destinationDbFile)
        {
            string? dir = Path.GetDirectoryName(destinationDbFile);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            if (File.Exists(destinationDbFile)) File.Delete(destinationDbFile);

            using (var src = OpenConnectionForPath(sourceDbFile, enableForeignKeys: true, pooling: false))
            using (var dst = OpenConnectionForPath(destinationDbFile, enableForeignKeys: false, pooling: false))
            {
                src.BackupDatabase(dst);
            }
        }

        /// <summary>
        /// Membuat salinan cadangan konsisten dari database aktif menggunakan SQLite Online Backup API
        /// (aman walaupun database sedang terbuka/WAL aktif), lalu memvalidasi hasil cadangan.
        /// Catatan: Berkas PDF eksternal di komputer pengguna tidak termasuk dalam berkas .db ini.
        /// </summary>
        public static BackupRestoreResult BackupDatabase(string destinationPath)
        {
            try
            {
                CheckSimulatedWriteFailure();
                if (string.IsNullOrWhiteSpace(destinationPath))
                    return new BackupRestoreResult { Success = false, Message = "Lokasi berkas cadangan belum dipilih." };

                string fullDest = Path.GetFullPath(destinationPath);
                if (string.Equals(fullDest, Path.GetFullPath(DbPath), StringComparison.OrdinalIgnoreCase))
                    return new BackupRestoreResult { Success = false, Message = "Pilih lokasi berkas cadangan yang berbeda dari berkas database aktif." };

                PerformOnlineBackup(DbPath, fullDest);

                if (!ValidateDatabaseFile(fullDest, out string err, out int books, out int notes))
                {
                    try { File.Delete(fullDest); } catch { }
                    return new BackupRestoreResult { Success = false, Message = "Cadangan gagal diverifikasi: " + err };
                }

                return new BackupRestoreResult
                {
                    Success = true,
                    BackupPath = fullDest,
                    BooksCount = books,
                    NotesCount = notes,
                    Message = $"Cadangan basis data berhasil disimpan ({books} buku, {notes} catatan).\nCatatan: Berkas PDF eksternal tidak termasuk dalam cadangan ini."
                };
            }
            catch (Exception ex)
            {
                return new BackupRestoreResult
                {
                    Success = false,
                    Message = "Gagal mencadangkan basis data. Pastikan folder tujuan dapat ditulis dan memiliki ruang penyimpanan cukup.\nDetail teknis: " + ex.GetType().Name
                };
            }
        }

        /// <summary>
        /// Memeriksa keabsahan berkas cadangan SQLite di lokasi terpisah tanpa menyentuh database aktif.
        /// Menolak berkas rusak, bukan SQLite, tabel inti hilang, pelanggaran FK, atau skema masa depan yang tidak didukung.
        /// </summary>
        public static bool ValidateDatabaseFile(string filePath, out string errorMessage, out int booksCount, out int notesCount)
        {
            errorMessage = "";
            booksCount = 0;
            notesCount = 0;

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                errorMessage = "Berkas cadangan tidak ditemukan.";
                return false;
            }

            try
            {
                var fi = new FileInfo(filePath);
                if (fi.Length < 100)
                {
                    errorMessage = "Berkas terlalu kecil atau terpotong (bukan berkas SQLite yang utuh).";
                    return false;
                }

                byte[] header = new byte[16];
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    if (fs.Read(header, 0, 16) < 16)
                    {
                        errorMessage = "Header berkas tidak dapat dibaca.";
                        return false;
                    }
                }

                string magic = Encoding.ASCII.GetString(header);
                if (!string.Equals(magic, "SQLite format 3\0", StringComparison.Ordinal))
                {
                    errorMessage = "Format berkas tidak dikenali (bukan basis data SQLite).";
                    return false;
                }

                using var conn = OpenConnectionForPath(filePath, enableForeignKeys: true, pooling: false);
                string integrity = conn.ExecuteScalar<string?>("PRAGMA integrity_check;") ?? "";
                if (!string.Equals(integrity, "ok", StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Pemeriksaan integritas SQLite gagal (berkas basis data rusak).";
                    return false;
                }

                foreach (string requiredTable in new[] { "Ebooks", "Notes", "Categories", "Settings" })
                {
                    if (!TableExists(conn, requiredTable))
                    {
                        errorMessage = $"Struktur basis data tidak lengkap (tabel '{requiredTable}' tidak ditemukan).";
                        return false;
                    }
                }

                string? rawVer = conn.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = 'SchemaVersion'");
                if (int.TryParse(rawVer, out int ver) && ver > CurrentSchemaVersion)
                {
                    errorMessage = $"Versi skema cadangan (v{ver}) lebih baru daripada versi aplikasi ini (v{CurrentSchemaVersion}).";
                    return false;
                }

                var fkViolations = conn.Query("PRAGMA foreign_key_check;").ToList();
                if (fkViolations.Count > 0)
                {
                    errorMessage = "Berkas cadangan memiliki ketidakkonsistenan relasi kunci asing.";
                    return false;
                }

                booksCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Ebooks;");
                notesCount = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes;");
                return true;
            }
            catch
            {
                errorMessage = "Berkas cadangan rusak atau tidak dapat dibuka sebagai basis data SQLite.";
                return false;
            }
        }

        /// <summary>
        /// Memulihkan cadangan database secara aman:
        /// 1) Salin ke berkas sementara &amp; validasi penuh (termasuk uji migrasi v1 -> v2 bila cadangan lama).
        /// 2) Cadangkan database aktif saat ini secara otomatis ke folder Backups.
        /// 3) Tutup pool koneksi SQLite, ganti berkas secara aman, dan segarkan seluruh tampilan.
        /// </summary>
        public static BackupRestoreResult RestoreDatabase(string backupFilePath)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "SecarikRestore_" + Guid.NewGuid().ToString("N"));
            string stagingDb = Path.Combine(tempDir, "staging_perpustakaan.db");

            try
            {
                CheckSimulatedWriteFailure();
                if (string.IsNullOrWhiteSpace(backupFilePath) || !File.Exists(backupFilePath))
                    return new BackupRestoreResult { Success = false, Message = "Berkas cadangan yang dipilih tidak ditemukan." };

                Directory.CreateDirectory(tempDir);
                File.Copy(backupFilePath, stagingDb, overwrite: true);

                // 1. Validasi berkas di lokasi sementara
                if (!ValidateDatabaseFile(stagingDb, out string valErr, out _, out _))
                {
                    return new BackupRestoreResult
                    {
                        Success = false,
                        Message = "Pemulihan dibatalkan demi keamanan data aktif.\nAlasan: " + valErr
                    };
                }

                // 2. Jalankan inisialisasi/migrasi pada salinan sementara (menangani cadangan v1 maupun v2)
                InitializeDatabaseAtPath(stagingDb, createBackupBeforeMigrate: false);

                if (!ValidateDatabaseFile(stagingDb, out string postMigErr, out int restoredBooks, out int restoredNotes))
                {
                    return new BackupRestoreResult
                    {
                        Success = false,
                        Message = "Pemulihan dibatalkan karena validasi pasca-pemutakhiran gagal: " + postMigErr
                    };
                }

                // 3. Cadangkan versi aktif saat ini sebelum mengganti
                Directory.CreateDirectory(BackupFolder);
                string safetyBackup = Path.Combine(BackupFolder, $"perpustakaan.pre-restore-{DateTime.Now:yyyyMMdd-HHmmss-fff}.db");
                if (File.Exists(DbPath))
                    PerformOnlineBackup(DbPath, safetyBackup);

                // 4. Lepaskan seluruh pool koneksi & ganti berkas utama secara atomik
                SqliteConnection.ClearAllPools();
                string walPath = DbPath + "-wal";
                string shmPath = DbPath + "-shm";
                if (File.Exists(walPath)) File.Delete(walPath);
                if (File.Exists(shmPath)) File.Delete(shmPath);

                PerformOnlineBackup(stagingDb, DbPath);
                SqliteConnection.ClearAllPools();
                InitializeDatabase();
                AppEvents.RaiseDataChanged();

                return new BackupRestoreResult
                {
                    Success = true,
                    BackupPath = safetyBackup,
                    BooksCount = restoredBooks,
                    NotesCount = restoredNotes,
                    Message = $"Basis data berhasil dipulihkan ({restoredBooks} buku, {restoredNotes} catatan).\n" +
                              "Salinan pengaman data sebelumnya telah disimpan di folder Backups. Berkas PDF eksternal tetap mengacu pada lokasi di komputer."
                };
            }
            catch (Exception ex)
            {
                return new BackupRestoreResult
                {
                    Success = false,
                    Message = "Pemulihan gagal dijalankan; data aktif tetap dipertahankan. Pastikan tidak ada proses lain yang mengunci berkas basis data.\nDetail: " + ex.GetType().Name
                };
            }
            finally
            {
                SqliteConnection.ClearAllPools();
                try { if (Directory.Exists(tempDir)) Directory.Delete(tempDir, true); } catch { }
            }
        }

        // ==================== 4. OPERASI EBOOKS & PEMISAHAN KEPEMILIKAN (CR-010) ====================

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
                if (string.Equals(kategori, "Tanpa Kategori", StringComparison.OrdinalIgnoreCase))
                    sql.Append(" AND TRIM(Kategori) = ''");
                else
                {
                    sql.Append(" AND Kategori = @kategori COLLATE NOCASE");
                    p.Add("kategori", kategori);
                }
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
            return db.Query<BookItem>("SELECT Id, Judul, Penulis, Kategori FROM Ebooks ORDER BY Judul COLLATE NOCASE").ToList();
        }

        public static int AddBook(Ebook b)
        {
            CheckSimulatedWriteFailure();
            b.TanggalDitambahkan = Now();
            b.TanggalSelesai = b.StatusBaca == "Selesai" ? b.TanggalDitambahkan : null;
            const string sql = @"
                INSERT INTO Ebooks (Judul, Penulis, TahunTerbit, Penerbit, ISBN, Kategori, StatusBaca, Tags, Sinopsis, FilePath, TanggalDitambahkan, TanggalSelesai, HalamanTerakhir)
                VALUES (@Judul, @Penulis, @TahunTerbit, @Penerbit, @ISBN, @Kategori, @StatusBaca, @Tags, @Sinopsis, @FilePath, @TanggalDitambahkan, @TanggalSelesai, @HalamanTerakhir);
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
            CheckSimulatedWriteFailure();
            const string sql = @"
                UPDATE Ebooks SET
                    Judul = @Judul, Penulis = @Penulis, TahunTerbit = @TahunTerbit, Penerbit = @Penerbit,
                    ISBN = @ISBN, Kategori = @Kategori, StatusBaca = @StatusBaca, Tags = @Tags,
                    Sinopsis = @Sinopsis, FilePath = @FilePath,
                    HalamanTerakhir = COALESCE(@HalamanTerakhir, HalamanTerakhir),
                    TanggalSelesai = CASE WHEN @StatusBaca = 'Selesai' THEN COALESCE(TanggalSelesai, @Sekarang) ELSE NULL END
                WHERE Id = @Id;";
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();
                db.Execute(sql, new
                {
                    b.Judul, b.Penulis, b.TahunTerbit, b.Penerbit, b.ISBN, b.Kategori, b.StatusBaca,
                    b.Tags, b.Sinopsis, b.FilePath, b.HalamanTerakhir, b.Id, Sekarang = Now()
                }, tx);

                // Segarkan snapshot metadata pada NoteSources yang masih terhubung aktif ke buku ini
                db.Execute(@"
                    UPDATE NoteSources
                    SET JudulBukuSnapshot = @Judul,
                        PenulisSnapshot = @Penulis,
                        KategoriSnapshot = @Kategori,
                        FilePathSnapshot = @FilePath
                    WHERE EbookId = @Id;",
                    new { b.Judul, b.Penulis, b.Kategori, b.FilePath, b.Id }, tx);

                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        public static void UpdateBookLastPage(int ebookId, int? halaman)
        {
            if (halaman.HasValue && halaman.Value < 1) return;
            using var db = OpenConnection();
            db.Execute("UPDATE Ebooks SET HalamanTerakhir = @halaman WHERE Id = @ebookId", new { halaman, ebookId });
        }

        public static void UpdateBookStatus(int id, string status)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                db.Execute(@"UPDATE Ebooks SET StatusBaca = @status,
                                TanggalSelesai = CASE WHEN @status = 'Selesai' THEN COALESCE(TanggalSelesai, @sekarang) ELSE NULL END
                             WHERE Id = @id", new { id, status, sekarang = Now() });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menghitung jumlah catatan unik yang memiliki rujukan aktif ke sebuah buku (untuk dialog konfirmasi CR-010).</summary>
        public static int CountNotesReferencingBook(int ebookId)
        {
            using var db = OpenConnection();
            return db.ExecuteScalar<int>(@"
                SELECT COUNT(DISTINCT n.Id)
                FROM Notes n
                LEFT JOIN NoteSources ns ON ns.NoteId = n.Id
                WHERE n.EbookId = @ebookId OR ns.EbookId = @ebookId;",
                new { ebookId });
        }

        /// <summary>
        /// Menghapus entri buku dari katalog TANPA menghapus catatan terkait maupun berkas PDF fisik (CR-010 / revisi FR-007).
        /// Seluruh rujukan pada NoteSources disalin snapshot metadatanya lalu ditandai EbookId = NULL ("Di luar koleksi").
        /// </summary>
        public static void DeleteBook(int id)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();
                var buku = db.QueryFirstOrDefault<Ebook>("SELECT * FROM Ebooks WHERE Id = @id", new { id }, tx);
                if (buku != null)
                {
                    // Pastikan catatan yang hanya punya kolom EbookId lama tanpa baris NoteSources tetap punya rekaman riwayat sumber
                    var legacyOnlyNoteIds = db.Query<int>(@"
                        SELECT n.Id FROM Notes n
                        WHERE n.EbookId = @id
                          AND NOT EXISTS (SELECT 1 FROM NoteSources ns WHERE ns.NoteId = n.Id AND ns.EbookId = @id);",
                        new { id }, tx).ToList();

                    foreach (int nid in legacyOnlyNoteIds)
                    {
                        db.Execute(@"
                            INSERT INTO NoteSources (NoteId, EbookId, JudulBukuSnapshot, PenulisSnapshot, KategoriSnapshot, FilePathSnapshot, Halaman, Kutipan, Urutan)
                            VALUES (@nid, NULL, @Judul, @Penulis, @Kategori, @FilePath, NULL, '', 0);",
                            new { nid, buku.Judul, buku.Penulis, buku.Kategori, buku.FilePath }, tx);
                    }

                    // Perbarui snapshot terakhir lalu lepaskan EbookId aktif menjadi NULL ("Di luar koleksi")
                    db.Execute(@"
                        UPDATE NoteSources
                        SET JudulBukuSnapshot = CASE WHEN TRIM(JudulBukuSnapshot) = '' THEN @Judul ELSE @Judul END,
                            PenulisSnapshot = @Penulis,
                            KategoriSnapshot = @Kategori,
                            FilePathSnapshot = @FilePath,
                            EbookId = NULL
                        WHERE EbookId = @id;",
                        new { id, buku.Judul, buku.Penulis, buku.Kategori, buku.FilePath }, tx);

                    var affectedNoteIds = db.Query<int>(
                        "SELECT DISTINCT NoteId FROM NoteSources WHERE FilePathSnapshot = @FilePath UNION SELECT Id FROM Notes WHERE EbookId = @id",
                        new { buku.FilePath, id }, tx).ToList();

                    // Hapus entri katalog buku
                    db.Execute("DELETE FROM Ebooks WHERE Id = @id", new { id }, tx);

                    // Arahkan Notes.EbookId ke sumber aktif berikutnya bila catatan memiliki >1 buku, atau NULL bila habis
                    foreach (int nid in affectedNoteIds)
                    {
                        int? nextActiveBook = db.ExecuteScalar<int?>(
                            "SELECT EbookId FROM NoteSources WHERE NoteId = @nid AND EbookId IS NOT NULL ORDER BY Urutan, Id LIMIT 1",
                            new { nid }, tx);
                        db.Execute("UPDATE Notes SET EbookId = @nextActiveBook WHERE Id = @nid",
                            new { nextActiveBook, nid }, tx);
                    }
                }
                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 5. OPERASI CATEGORIES (ATOMIK) & TARGET TAHUNAN ====================

        public static List<Category> GetCategories()
        {
            using var db = OpenConnection();
            return db.Query<Category>(@"
                SELECT c.Id, c.NamaKategori,
                       (SELECT COUNT(*) FROM Ebooks e WHERE e.Kategori = c.NamaKategori COLLATE NOCASE) AS Jumlah
                FROM Categories c ORDER BY c.NamaKategori COLLATE NOCASE").ToList();
        }

        public static bool AddCategory(string nama)
        {
            CheckSimulatedWriteFailure();
            if (string.IsNullOrWhiteSpace(nama)) return false;
            int rows;
            using (var db = OpenConnection())
            {
                rows = db.Execute("INSERT OR IGNORE INTO Categories (NamaKategori) VALUES (@nama)", new { nama = nama.Trim() });
            }
            if (rows > 0) AppEvents.RaiseDataChanged();
            return rows > 0;
        }

        /// <summary>Menghapus kategori dan mereset kolom Kategori buku terkait secara atomik dalam satu transaksi (CR-003).</summary>
        public static void DeleteCategory(int id)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();
                string? nama = db.ExecuteScalar<string?>("SELECT NamaKategori FROM Categories WHERE Id = @id", new { id }, tx);
                if (nama != null)
                    db.Execute("UPDATE Ebooks SET Kategori = '' WHERE Kategori = @nama COLLATE NOCASE", new { nama }, tx);
                db.Execute("DELETE FROM Categories WHERE Id = @id", new { id }, tx);
                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        public static int GetTarget(int year)
        {
            using var db = OpenConnection();
            string? v = db.ExecuteScalar<string?>("SELECT Nilai FROM Settings WHERE Nama = @n", new { n = $"TargetBuku_{year}" });
            return int.TryParse(v, out var x) ? x : 0;
        }

        public static void SetTarget(int year, int value)
        {
            CheckSimulatedWriteFailure();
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

        // ==================== 6. RINGKASAN & STATISTIK PENGETAHUAN (FR-001, FR-010, CR-022) ====================

        /// <summary>
        /// Menghitung ringkasan pustaka dan catatan tersimpan (setiap catatan dihitung tepat 1x termasuk catatan mandiri;
        /// banyak sumber maupun draf belum disimpan tidak menambah hitungan).
        /// </summary>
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
            r.CatatanCepat = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes WHERE Jenis = 'Cepat'");
            r.CatatanReferensi = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes WHERE Jenis = 'Referensi'");
            r.CatatanIde = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes WHERE Jenis = 'Ide'");
            r.CatatanFavorit = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Notes WHERE IsFavorite = 1");
            r.CatatanTanpaBuku = db.ExecuteScalar<int>(@"
                SELECT COUNT(*) FROM Notes n
                WHERE n.EbookId IS NULL
                  AND NOT EXISTS (SELECT 1 FROM NoteSources ns WHERE ns.NoteId = n.Id AND ns.EbookId IS NOT NULL);");
            r.TautanBerarahUnik = db.ExecuteScalar<int>("SELECT COUNT(*) FROM NoteLinks WHERE SourceNoteId <> TargetNoteId");
            return r;
        }

        /// <summary>
        /// Menyusun statistik koleksi buku dan statistik pengetahuan Zettelkasten (CR-022 / D3):
        /// membedakan total seluruh waktu dari catatan baru pada periode terpilih tanpa menggandakan catatan multisumber.
        /// </summary>
        public static StatistikData GetStatistik(DateTime? dari)
        {
            var allBooks = GetBooks();
            var allNotes = GetNotes();
            using var db = OpenConnection();
            var allLinks = db.Query<NoteLink>("SELECT DISTINCT SourceNoteId, TargetNoteId FROM NoteLinks WHERE SourceNoteId <> TargetNoteId").ToList();

            var periodBooks = allBooks;
            var periodNotes = allNotes;
            if (dari.HasValue)
            {
                periodBooks = allBooks.Where(b => (Theme.ParseDate(b.TanggalDitambahkan) ?? DateTime.MinValue) >= dari.Value).ToList();
                periodNotes = allNotes.Where(n => (Theme.ParseDate(n.TanggalDibuat) ?? DateTime.MinValue) >= dari.Value).ToList();
            }

            var periodNoteIds = periodNotes.Select(n => n.Id).ToHashSet();
            int periodLinks = dari.HasValue
                ? allLinks.Count(l => periodNoteIds.Contains(l.SourceNoteId) || periodNoteIds.Contains(l.TargetNoteId))
                : allLinks.Count;

            var s = new StatistikData
            {
                Total = periodBooks.Count,
                Belum = periodBooks.Count(b => b.StatusBaca == "Belum Dibaca"),
                Sedang = periodBooks.Count(b => b.StatusBaca == "Sedang Dibaca"),
                Selesai = periodBooks.Count(b => b.StatusBaca == "Selesai"),
                Referensi = periodBooks.Count(b => b.StatusBaca == "Referensi"),
                Catatan = periodNotes.Count,

                TotalCatatanSemuaWaktu = allNotes.Count,
                TotalIde = allNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Ide),
                TotalReferensiCatatan = allNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Referensi),
                TotalCepat = allNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Cepat),

                IdePeriode = periodNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Ide),
                ReferensiCatatanPeriode = periodNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Referensi),
                CepatPeriode = periodNotes.Count(n => NoteTypes.Normalize(n.Jenis) == NoteTypes.Cepat),

                TautanBerarahUnik = allLinks.Count,
                TautanBerarahPeriode = periodLinks
            };

            s.PerKategori = periodBooks
                .GroupBy(b => string.IsNullOrWhiteSpace(b.Kategori) ? "Tanpa Kategori" : b.Kategori)
                .Select(g => new LabelCount { Label = g.Key, Jumlah = g.Count() })
                .OrderByDescending(x => x.Jumlah).ToList();

            var bulan = new SortedDictionary<string, BulanCount>();
            BulanCount Get(string key)
            {
                if (!bulan.TryGetValue(key, out var bc)) bulan[key] = bc = new BulanCount { Bulan = key };
                return bc;
            }
            foreach (var b in periodBooks)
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

        // ==================== 7. KNOWLEDGE GRAPH BERARAH & CATATAN MANDIRI (CR-016) ====================

        /// <summary>
        /// Membangun ulang tabel Nodes dan Edges tanpa menimpa hasil pemilihan tautan pengguna:
        /// - Menyertakan seluruh buku, penulis, kategori, DAN seluruh catatan (termasuk catatan mandiri tanpa buku).
        /// - Menghubungkan setiap sumber buku aktif pada NoteSources ke simpul catatan terkait (tanpa duplikasi edge).
        /// - Menyimpan arah eksplisit (Directed = 1) untuk setiap pasangan unik di NoteLinks (A -> B satu panah;
        ///   jika B -> A juga ditulis eksplisit maka menjadi dua panah berlawanan arah).
        /// </summary>
        public static void RebuildGraph()
        {
            using var db = OpenConnection();
            using var tx = db.BeginTransaction();

            db.Execute("DELETE FROM Edges", transaction: tx);
            db.Execute("DELETE FROM Nodes", transaction: tx);

            var books = db.Query<Ebook>("SELECT * FROM Ebooks", transaction: tx).ToList();
            var notes = LoadAllNotesInternal(db, tx);
            var noteLinks = db.Query<NoteLink>(
                "SELECT DISTINCT SourceNoteId, TargetNoteId FROM NoteLinks WHERE SourceNoteId <> TargetNoteId",
                transaction: tx).ToList();

            var map = new Dictionary<string, int>();

            int GetNode(string key, string label, string tipe, int? entityId = null, string subTipe = "", bool standalone = false)
            {
                if (map.TryGetValue(key, out var existing)) return existing;
                int id = db.ExecuteScalar<int>(
                    @"INSERT INTO Nodes (Label, Tipe, EntityId, SubTipe, Standalone)
                      VALUES (@label, @tipe, @entityId, @subTipe, @standalone);
                      SELECT last_insert_rowid();",
                    new { label, tipe, entityId, subTipe, standalone = standalone ? 1 : 0 }, tx);
                map[key] = id;
                return id;
            }

            void Link(int a, int b, bool directed) =>
                db.Execute("INSERT INTO Edges (SourceNodeId, TargetNodeId, Directed) VALUES (@a, @b, @d)",
                    new { a, b, d = directed ? 1 : 0 }, tx);

            // 1. Simpul Buku, Penulis, Kategori
            foreach (var b in books)
            {
                int bookNode = GetNode("b" + b.Id, b.Judul, "buku", entityId: b.Id);

                foreach (var penulis in b.Penulis.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    Link(bookNode, GetNode("p" + penulis.ToLowerInvariant(), penulis, "penulis"), directed: false);

                if (!string.IsNullOrWhiteSpace(b.Kategori))
                    Link(bookNode, GetNode("k" + b.Kategori.ToLowerInvariant(), b.Kategori, "kategori"), directed: false);
            }

            // 2. Simpul Seluruh Catatan (baik bersumber buku maupun catatan mandiri tanpa buku!)
            var bookNoteEdges = new HashSet<(int, int)>();
            foreach (var n in notes)
            {
                var activeBookIds = n.Sources
                    .Where(s => s.EbookId.HasValue)
                    .Select(s => s.EbookId!.Value)
                    .Distinct()
                    .ToList();
                if (activeBookIds.Count == 0 && n.EbookId.HasValue)
                    activeBookIds.Add(n.EbookId.Value);

                bool isStandalone = activeBookIds.Count == 0;
                int noteNode = GetNode("n" + n.Id, n.JudulTampil, "catatan",
                    entityId: n.Id, subTipe: NoteTypes.Normalize(n.Jenis), standalone: isStandalone);

                foreach (int bid in activeBookIds)
                {
                    if (map.TryGetValue("b" + bid, out int bookNode) && bookNoteEdges.Add((bookNode, noteNode)))
                        Link(bookNode, noteNode, directed: false);
                }
            }

            // 3. Relasi Berarah Antar-Catatan (A -> B disimpan berarah, B -> A hanya ditambahkan bila eksplisit ada!)
            var directedPairs = new HashSet<(int, int)>();
            foreach (var rel in noteLinks)
            {
                if (rel.SourceNoteId == rel.TargetNoteId) continue;
                if (!map.TryGetValue("n" + rel.SourceNoteId, out int srcNode)) continue;
                if (!map.TryGetValue("n" + rel.TargetNoteId, out int dstNode)) continue;
                if (directedPairs.Add((srcNode, dstNode)))
                    Link(srcNode, dstNode, directed: true);
            }

            tx.Commit();
        }

        public static GraphData GetGraph()
        {
            using var db = OpenConnection();
            return new GraphData
            {
                Nodes = db.Query<GraphNode>("SELECT Id, Label, Tipe, EntityId, SubTipe, Standalone FROM Nodes").ToList(),
                Edges = db.Query<GraphEdge>("SELECT SourceNodeId AS S, TargetNodeId AS T, Directed FROM Edges").ToList()
            };
        }

        /// <summary>Mengambil graf lokal khusus sebuah catatan beserta tetangga langsung keluar &amp; masuk (CR-020).</summary>
        public static (Note? Center, List<Note> Outgoing, List<Note> Incoming) GetLocalNoteGraph(int noteId)
        {
            var all = GetNotes();
            var map = all.ToDictionary(n => n.Id);
            if (!map.TryGetValue(noteId, out var center))
                return (null, new List<Note>(), new List<Note>());

            using var db = OpenConnection();
            var outIds = db.Query<int>("SELECT TargetNoteId FROM NoteLinks WHERE SourceNoteId = @noteId AND TargetNoteId <> @noteId", new { noteId }).ToList();
            var inIds = db.Query<int>("SELECT SourceNoteId FROM NoteLinks WHERE TargetNoteId = @noteId AND SourceNoteId <> @noteId", new { noteId }).ToList();

            var outgoing = outIds.Where(map.ContainsKey).Select(id => map[id]).ToList();
            var incoming = inIds.Where(map.ContainsKey).Select(id => map[id]).ToList();
            return (center, outgoing, incoming);
        }
    }
}
