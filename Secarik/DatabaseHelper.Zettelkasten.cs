// ============================================================================
// FILE        : DatabaseHelper.Zettelkasten.cs
// PERAN       : Bagian partial class DatabaseHelper untuk seluruh fitur inti
//               Zettelkasten V3 (Tahap A, B, C, dan D):
//               1. Query Catatan Mandiri & Filter Lengkap (GetNotes, SearchNotes)
//               2. Simpan, Konversi, Duplikat, Buat Ide Terkait & Hapus Aman
//               3. Multi-Sumber Buku, Halaman PDF & Hubungkan Ulang (NoteSources)
//               4. Resolusi Tautan ID, Backlinks & Unlinked Mentions (CR-020)
//               5. Tag Catatan (Tags & NoteTags)
//               6. Draf Otomatis yang Dapat Dipulihkan (NoteDrafts, CR-017)
//               7. Proyek, Urutan Kerangka & Arsip (Projects & ProjectNotes, CR-021)
//               8. Ekspor Markdown Bebas Benturan Judul Kembar (CR-008)
// ============================================================================

using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using Dapper;
using Newtonsoft.Json;

namespace AppPerpustakaan
{
    public partial class DatabaseHelper
    {
        // ==================== 1. PEMBACAAN & FILTER CATATAN (TERMASUK MANDIRI) ====================

        /// <summary>
        /// Memuat seluruh catatan dimulai dari tabel Notes (LEFT JOIN ke sumber) sehingga catatan mandiri
        /// tanpa buku maupun catatan dengan sumber 'Di luar koleksi' selalu muncul tanpa penggandaan baris.
        /// </summary>
        public static List<Note> GetNotes()
        {
            using var db = OpenConnection();
            return LoadAllNotesInternal(db, null);
        }

        public static Note? GetNote(int noteId)
        {
            return GetNotes().FirstOrDefault(n => n.Id == noteId);
        }

        private static List<Note> LoadAllNotesInternal(IDbConnection db, IDbTransaction? tx)
        {
            var notes = db.Query<Note>(@"
                SELECT n.Id,
                       n.EbookId,
                       n.Jenis,
                       COALESCE(e.Judul, '') AS JudulBuku,
                       COALESCE(e.Kategori, '') AS Kategori,
                       n.JudulCatatan,
                       n.IsiCatatan,
                       n.IsiFormat,
                       n.FormatIsi,
                       n.IsFavorite,
                       n.TanggalDibuat,
                       COALESCE(NULLIF(n.TanggalDiubah, ''), n.TanggalDibuat) AS TanggalDiubah
                FROM Notes n
                LEFT JOIN Ebooks e ON e.Id = n.EbookId
                ORDER BY n.Id DESC;", transaction: tx).ToList();

            if (notes.Count == 0) return notes;

            var noteMap = notes.ToDictionary(n => n.Id);

            // Muat seluruh NoteSources sekaligus (O(N), tidak menggandakan baris Notes!)
            if (TableExists(db, "NoteSources", tx))
            {
                var allSources = db.Query<NoteSource>(@"
                    SELECT ns.*,
                           eb.Judul AS JudulBukuAktif,
                           eb.Penulis AS PenulisAktif,
                           eb.Kategori AS KategoriAktif,
                           eb.FilePath AS FilePathAktif
                    FROM NoteSources ns
                    LEFT JOIN Ebooks eb ON eb.Id = ns.EbookId
                    ORDER BY ns.NoteId, ns.Urutan, ns.Id;", transaction: tx).ToList();

                foreach (var src in allSources)
                {
                    if (noteMap.TryGetValue(src.NoteId, out var owner))
                        owner.Sources.Add(src);
                }
            }

            // Muat seluruh Tag per catatan
            if (TableExists(db, "NoteTags", tx) && TableExists(db, "Tags", tx))
            {
                var tagRows = db.Query<(int NoteId, string NamaTampil)>(@"
                    SELECT nt.NoteId, t.NamaTampil
                    FROM NoteTags nt
                    INNER JOIN Tags t ON t.Id = nt.TagId
                    ORDER BY t.NamaTampil COLLATE NOCASE;", transaction: tx);

                foreach (var (nid, tag) in tagRows)
                {
                    if (noteMap.TryGetValue(nid, out var owner))
                        owner.Tags.Add(tag);
                }
            }

            // Muat NoteMentions & hitung pasangan NoteLinks unik
            if (TableExists(db, "NoteMentions", tx))
            {
                var mentions = db.Query<NoteMention>(
                    "SELECT * FROM NoteMentions ORDER BY SourceNoteId, OccurrenceOrder, Id;", transaction: tx);
                foreach (var m in mentions)
                {
                    if (noteMap.TryGetValue(m.SourceNoteId, out var owner))
                        owner.Mentions.Add(m);
                }
            }

            if (TableExists(db, "NoteLinks", tx))
            {
                var links = db.Query<NoteLink>(
                    "SELECT DISTINCT SourceNoteId, TargetNoteId FROM NoteLinks WHERE SourceNoteId <> TargetNoteId;",
                    transaction: tx).ToList();

                foreach (var l in links)
                {
                    if (noteMap.TryGetValue(l.SourceNoteId, out var src)) src.OutgoingLinkCount++;
                    if (noteMap.TryGetValue(l.TargetNoteId, out var dst)) dst.IncomingLinkCount++;
                }
            }

            // Lengkapi ringkasan sumber utama pada objek Note untuk kompatibilitas tampilan
            foreach (var n in notes)
            {
                n.Jenis = NoteTypes.Normalize(n.Jenis);
                n.JumlahSumber = n.Sources.Count > 0 ? n.Sources.Count : (n.EbookId.HasValue ? 1 : 0);
                n.AdaSumberDiluarKoleksi = n.Sources.Any(s => s.IsOutOfCollection);

                if (n.Sources.Count > 0)
                {
                    var utama = n.Sources.FirstOrDefault(s => !s.IsOutOfCollection) ?? n.Sources[0];
                    if (string.IsNullOrWhiteSpace(n.JudulBuku))
                        n.JudulBuku = utama.JudulBukuTampil;
                    if (string.IsNullOrWhiteSpace(n.Kategori))
                        n.Kategori = utama.KategoriTampil;
                }
            }

            return notes;
        }

        /// <summary>
        /// Pencarian dan penyaringan terpadu catatan berdasarkan kata kunci (judul/isi/tag/sumber),
        /// jenis (Semua/Ide/Referensi/Cepat), kategori buku, ID buku spesifik, tag, Hanya Tanpa Buku, dan Hanya Favorit (CR-015).
        /// </summary>
        public static List<Note> QueryNotes(
            string? search = null,
            string? jenisFilter = null,
            string? kategoriFilter = null,
            int? ebookIdFilter = null,
            string? tagFilter = null,
            bool onlyStandalone = false,
            bool onlyFavorite = false,
            bool oldestFirst = false)
        {
            IEnumerable<Note> q = GetNotes();

            if (onlyFavorite || string.Equals(jenisFilter, "Favorit", StringComparison.OrdinalIgnoreCase))
                q = q.Where(n => n.IsFavorite);
            else if (onlyStandalone || string.Equals(jenisFilter, "Tanpa Buku", StringComparison.OrdinalIgnoreCase))
                q = q.Where(n => !n.EbookId.HasValue && n.Sources.All(s => s.IsOutOfCollection));
            else if (!string.IsNullOrWhiteSpace(jenisFilter) && !string.Equals(jenisFilter, "Semua", StringComparison.OrdinalIgnoreCase))
            {
                string norm = string.Equals(jenisFilter, "Kotak Masuk", StringComparison.OrdinalIgnoreCase)
                    ? NoteTypes.Cepat
                    : NoteTypes.Normalize(jenisFilter);
                q = q.Where(n => string.Equals(n.Jenis, norm, StringComparison.OrdinalIgnoreCase));
            }

            if (onlyStandalone)
                q = q.Where(n => !n.EbookId.HasValue && n.Sources.All(s => s.IsOutOfCollection));

            if (ebookIdFilter.HasValue)
            {
                int bid = ebookIdFilter.Value;
                q = q.Where(n => n.EbookId == bid || n.Sources.Any(s => s.EbookId == bid));
            }

            if (!string.IsNullOrWhiteSpace(kategoriFilter) &&
                !string.Equals(kategoriFilter, "Semua kategori", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(kategoriFilter, "Tanpa Kategori", StringComparison.OrdinalIgnoreCase))
                {
                    q = q.Where(n => string.IsNullOrWhiteSpace(n.Kategori) &&
                                     n.Sources.All(s => string.IsNullOrWhiteSpace(s.KategoriTampil)));
                }
                else
                {
                    q = q.Where(n =>
                        string.Equals(n.Kategori, kategoriFilter, StringComparison.OrdinalIgnoreCase) ||
                        n.Sources.Any(s => string.Equals(s.KategoriTampil, kategoriFilter, StringComparison.OrdinalIgnoreCase)));
                }
            }

            if (!string.IsNullOrWhiteSpace(tagFilter))
            {
                string normTag = NormalizeTag(tagFilter);
                q = q.Where(n => n.Tags.Any(t => NormalizeTag(t) == normTag));
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                string kw = search.Trim();
                if (kw.StartsWith('#') && kw.Length > 1 && !kw.Contains(' '))
                {
                    string tkw = NormalizeTag(kw);
                    q = q.Where(n => n.Tags.Any(t => NormalizeTag(t).Contains(tkw, StringComparison.OrdinalIgnoreCase)) ||
                                     n.JudulTampil.Contains(tkw, StringComparison.OrdinalIgnoreCase) ||
                                     n.IsiCatatan.Contains(tkw, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    q = q.Where(n =>
                        n.JudulTampil.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        n.JudulCatatan.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        NoteLinkHelper.DisplayPlainText(n.IsiCatatan).Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        n.Tags.Any(t => t.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                        n.JudulBuku.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        n.Sources.Any(s => s.JudulBukuTampil.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                                           s.Kutipan.Contains(kw, StringComparison.OrdinalIgnoreCase)));
                }
            }

            q = oldestFirst
                ? q.OrderBy(n => n.TanggalDiubah).ThenBy(n => n.Id)
                : q.OrderByDescending(n => n.TanggalDiubah).ThenByDescending(n => n.Id);

            return q.ToList();
        }

        // ==================== 2. VALIDASI & PENYIMPANAN CATATAN V3 (TRANSAKSI ACID) ====================

        /// <summary>Memvalidasi syarat simpan sesuai jenis catatan (ZETTELKASTEN.md §2).</summary>
        public static bool ValidateNoteForSave(
            string jenis,
            string? judul,
            string? isi,
            IReadOnlyList<NoteSource>? sources,
            bool isExistingReferenceWithLostSource,
            out string pesanError)
        {
            pesanError = "";
            string normJenis = NoteTypes.Normalize(jenis);
            string cleanJudul = (judul ?? "").Trim();
            string cleanIsi = (isi ?? "").Trim();

            if (cleanIsi.Length == 0)
            {
                pesanError = "Isi catatan tidak boleh kosong atau hanya berisi spasi.";
                return false;
            }

            if (normJenis != NoteTypes.Cepat && cleanJudul.Length == 0)
            {
                pesanError = $"Judul wajib diisi untuk catatan berjenis {NoteTypes.LabelTampil(normJenis)}.";
                return false;
            }

            if (normJenis == NoteTypes.Referensi)
            {
                bool punyaSumber = (sources != null && sources.Count > 0);
                if (!punyaSumber && !isExistingReferenceWithLostSource)
                {
                    pesanError = "Catatan Referensi memerlukan sedikitnya satu buku sumber saat dibuat.";
                    return false;
                }
            }

            if (sources != null)
            {
                foreach (var s in sources)
                {
                    if (s.Halaman.HasValue && s.Halaman.Value < 1)
                    {
                        pesanError = "Nomor halaman PDF harus berupa bilangan bulat mulai dari 1.";
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>Kompatibilitas API lama AddNote(Note) -> mendelegasikan ke SaveNoteV3.</summary>
        public static void AddNote(Note n)
        {
            if (n.Sources.Count == 0 && n.EbookId.HasValue)
            {
                var bk = GetBook(n.EbookId.Value);
                if (bk != null)
                {
                    n.Sources.Add(new NoteSource
                    {
                        EbookId = bk.Id,
                        JudulBukuSnapshot = bk.Judul,
                        PenulisSnapshot = bk.Penulis,
                        KategoriSnapshot = bk.Kategori,
                        FilePathSnapshot = bk.FilePath
                    });
                }
                if (string.IsNullOrWhiteSpace(n.Jenis) || (n.Jenis == NoteTypes.Ide && n.EbookId.HasValue && n.Sources.Count > 0))
                    n.Jenis = NoteTypes.Referensi;
            }
            n.Id = SaveNoteV3(n, n.Sources, n.Tags, n.Mentions);
        }

        /// <summary>Kompatibilitas API lama UpdateNote(Note) -> mendelegasikan ke SaveNoteV3.</summary>
        public static void UpdateNote(Note n)
        {
            if (n.Sources.Count == 0 && n.EbookId.HasValue)
            {
                var bk = GetBook(n.EbookId.Value);
                if (bk != null)
                {
                    n.Sources.Add(new NoteSource
                    {
                        NoteId = n.Id,
                        EbookId = bk.Id,
                        JudulBukuSnapshot = bk.Judul,
                        PenulisSnapshot = bk.Penulis,
                        KategoriSnapshot = bk.Kategori,
                        FilePathSnapshot = bk.FilePath
                    });
                }
            }
            SaveNoteV3(n, n.Sources, n.Tags, n.Mentions);
        }

        /// <summary>
        /// Menyimpan catatan baru (n.Id == 0) atau memperbarui catatan lama (n.Id > 0) beserta
        /// NoteSources, Tags/NoteTags, NoteMentions berbasis ID, pembaruan nama pada penyebutan masuk,
        /// NoteLinks, dan pembersihan NoteDrafts dalam SATU transaksi SQLite yang atomik.
        /// </summary>
        public static int SaveNoteV3(
            Note n,
            IReadOnlyList<NoteSource>? sources = null,
            IReadOnlyList<string>? tags = null,
            IReadOnlyList<NoteMention>? explicitMentions = null,
            string? clearDraftKey = null)
        {
            CheckSimulatedWriteFailure();

            string jenis = NoteTypes.Normalize(n.Jenis);
            var srcList = (sources ?? n.Sources ?? new List<NoteSource>()).ToList();
            var tagList = (tags ?? n.Tags ?? new List<string>())
                .Select(t => (t ?? "").Trim().TrimStart('#').Trim())
                .Where(t => t.Length > 0)
                .ToList();

            string sekarang = Now();
            int savedId;

            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();

                int? primaryActiveBookId = srcList.FirstOrDefault(s => s.EbookId.HasValue)?.EbookId ?? n.EbookId;
                if (primaryActiveBookId.HasValue)
                {
                    bool exists = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Ebooks WHERE Id = @id", new { id = primaryActiveBookId.Value }, tx) > 0;
                    if (!exists) primaryActiveBookId = null;
                }

                string formatIsi = string.IsNullOrWhiteSpace(n.IsiFormat) ? "plain" : "secfmt";
                string? oldTitle = null;

                if (n.Id <= 0)
                {
                    string tglBuat = string.IsNullOrWhiteSpace(n.TanggalDibuat) ? sekarang : n.TanggalDibuat;
                    savedId = db.ExecuteScalar<int>(@"
                        INSERT INTO Notes (EbookId, Jenis, JudulCatatan, IsiCatatan, IsiFormat, FormatIsi, IsFavorite, TanggalDibuat, TanggalDiubah)
                        VALUES (@EbookId, @Jenis, @Judul, @Isi, @IsiFormat, @FormatIsi, @Fav, @Dibuat, @Diubah);
                        SELECT last_insert_rowid();",
                        new
                        {
                            EbookId = primaryActiveBookId,
                            Jenis = jenis,
                            Judul = (n.JudulCatatan ?? "").Trim(),
                            Isi = n.IsiCatatan ?? "",
                            IsiFormat = n.IsiFormat ?? "",
                            FormatIsi = formatIsi,
                            Fav = n.IsFavorite ? 1 : 0,
                            Dibuat = tglBuat,
                            Diubah = sekarang
                        }, tx);
                    n.Id = savedId;
                    n.TanggalDibuat = tglBuat;
                    n.TanggalDiubah = sekarang;
                }
                else
                {
                    savedId = n.Id;
                    var prev = db.QueryFirstOrDefault<Note>("SELECT Id, JudulCatatan, IsiCatatan FROM Notes WHERE Id = @Id", new { Id = savedId }, tx);
                    oldTitle = prev != null ? prev.JudulTampil : null;

                    db.Execute(@"
                        UPDATE Notes
                        SET EbookId = @EbookId,
                            Jenis = @Jenis,
                            JudulCatatan = @Judul,
                            IsiCatatan = @Isi,
                            IsiFormat = @IsiFormat,
                            FormatIsi = @FormatIsi,
                            IsFavorite = @Fav,
                            TanggalDiubah = @Diubah
                        WHERE Id = @Id;",
                        new
                        {
                            Id = savedId,
                            EbookId = primaryActiveBookId,
                            Jenis = jenis,
                            Judul = (n.JudulCatatan ?? "").Trim(),
                            Isi = n.IsiCatatan ?? "",
                            IsiFormat = n.IsiFormat ?? "",
                            FormatIsi = formatIsi,
                            Fav = n.IsFavorite ? 1 : 0,
                            Diubah = sekarang
                        }, tx);
                    n.TanggalDiubah = sekarang;
                }

                // 1. Simpan NoteSources dengan snapshot metadata buku terbaru
                db.Execute("DELETE FROM NoteSources WHERE NoteId = @savedId", new { savedId }, tx);
                for (int i = 0; i < srcList.Count; i++)
                {
                    var s = srcList[i];
                    Ebook? liveBook = s.EbookId.HasValue
                        ? db.QueryFirstOrDefault<Ebook>("SELECT * FROM Ebooks WHERE Id = @id", new { id = s.EbookId.Value }, tx)
                        : null;

                    int? activeBid = liveBook?.Id;
                    string jSnap = liveBook?.Judul ?? s.JudulBukuSnapshot ?? "";
                    string pSnap = liveBook?.Penulis ?? s.PenulisSnapshot ?? "";
                    string kSnap = liveBook?.Kategori ?? s.KategoriSnapshot ?? "";
                    string fSnap = liveBook?.FilePath ?? s.FilePathSnapshot ?? "";

                    db.Execute(@"
                        INSERT INTO NoteSources (NoteId, EbookId, JudulBukuSnapshot, PenulisSnapshot, KategoriSnapshot, FilePathSnapshot, Halaman, Kutipan, Urutan)
                        VALUES (@NoteId, @EbookId, @Judul, @Penulis, @Kategori, @Path, @Halaman, @Kutipan, @Urutan);",
                        new
                        {
                            NoteId = savedId,
                            EbookId = activeBid,
                            Judul = jSnap,
                            Penulis = pSnap,
                            Kategori = kSnap,
                            Path = fSnap,
                            Halaman = s.Halaman.HasValue && s.Halaman.Value >= 1 ? s.Halaman : null,
                            Kutipan = s.Kutipan ?? "",
                            Urutan = i
                        }, tx);
                }

                // 2. Simpan Tags & NoteTags (normalisasi duplikat, pertahankan ejaan tampilan)
                db.Execute("DELETE FROM NoteTags WHERE NoteId = @savedId", new { savedId }, tx);
                var seenNormTags = new HashSet<string>();
                foreach (string rawTag in tagList)
                {
                    string norm = NormalizeTag(rawTag);
                    if (norm.Length == 0 || !seenNormTags.Add(norm)) continue;

                    int? tagId = db.ExecuteScalar<int?>("SELECT Id FROM Tags WHERE NamaNorm = @norm", new { norm }, tx);
                    if (!tagId.HasValue)
                    {
                        tagId = db.ExecuteScalar<int>(
                            "INSERT INTO Tags (NamaNorm, NamaTampil) VALUES (@norm, @tampil); SELECT last_insert_rowid();",
                            new { norm, tampil = rawTag }, tx);
                    }
                    db.Execute("INSERT OR IGNORE INTO NoteTags (NoteId, TagId) VALUES (@savedId, @tagId)",
                        new { savedId, tagId = tagId.Value }, tx);
                }

                // Bersihkan tag yatim yang sudah tidak dipakai catatan mana pun
                db.Execute("DELETE FROM Tags WHERE NOT EXISTS (SELECT 1 FROM NoteTags nt WHERE nt.TagId = Tags.Id);", transaction: tx);

                // 3. Sinkronkan NoteMentions & NoteLinks berbasis ID untuk catatan ini
                var allNotesSnapshot = LoadAllNotesInternal(db, tx);
                var priorBindings = (explicitMentions != null && explicitMentions.Count > 0)
                    ? explicitMentions
                    : db.Query<NoteMention>("SELECT * FROM NoteMentions WHERE SourceNoteId = @savedId ORDER BY OccurrenceOrder, Id", new { savedId }, tx).ToList();

                SyncSingleNoteMentionsAndLinks(db, tx, savedId, n.IsiCatatan, priorBindings, allNotesSnapshot);

                // 4. Jika judul berubah pada catatan lama, perbarui label pada catatan lain yang merujuk ID ini (mempertahankan alias!)
                string newTitle = n.JudulTampil;
                if (!string.IsNullOrWhiteSpace(oldTitle) && !string.Equals(oldTitle, newTitle, StringComparison.Ordinal))
                {
                    bool collision = allNotesSnapshot.Any(x =>
                        x.Id != savedId &&
                        string.Equals(x.JudulTampil, newTitle, StringComparison.OrdinalIgnoreCase));

                    var incomingSourceIds = db.Query<int>(
                        "SELECT DISTINCT SourceNoteId FROM NoteMentions WHERE TargetNoteId = @savedId AND SourceNoteId <> @savedId",
                        new { savedId }, tx).ToList();

                    foreach (int srcId in incomingSourceIds)
                    {
                        var srcNote = allNotesSnapshot.FirstOrDefault(x => x.Id == srcId);
                        if (srcNote == null) continue;

                        var srcMentions = db.Query<NoteMention>(
                            "SELECT * FROM NoteMentions WHERE SourceNoteId = @srcId ORDER BY OccurrenceOrder, Id",
                            new { srcId }, tx).ToList();

                        string updatedBody = NoteLinkHelper.RenameMentionsForTargetId(
                            srcNote.IsiCatatan, srcMentions, savedId, newTitle, collision);

                        if (!string.Equals(updatedBody, srcNote.IsiCatatan, StringComparison.Ordinal))
                        {
                            db.Execute("UPDATE Notes SET IsiCatatan = @updatedBody WHERE Id = @srcId",
                                new { updatedBody, srcId }, tx);
                            srcNote.IsiCatatan = updatedBody;
                            SyncSingleNoteMentionsAndLinks(db, tx, srcId, updatedBody, srcMentions, allNotesSnapshot);
                        }
                    }
                }

                // 5. Hapus draf terkait karena versi tersimpan sudah berhasil di-commit
                if (!string.IsNullOrWhiteSpace(clearDraftKey))
                    db.Execute("DELETE FROM NoteDrafts WHERE DraftKey = @k", new { k = clearDraftKey }, tx);
                db.Execute("DELETE FROM NoteDrafts WHERE DraftKey = @k", new { k = "note_" + savedId }, tx);

                tx.Commit();
            }

            AppEvents.RaiseDataChanged();
            return savedId;
        }

        private static void SyncSingleNoteMentionsAndLinks(
            IDbConnection db,
            IDbTransaction tx,
            int sourceNoteId,
            string? bodyText,
            IReadOnlyList<NoteMention>? savedBindings,
            IReadOnlyList<Note> allNotes)
        {
            var resolved = NoteLinkHelper.ExtractMentions(bodyText, savedBindings, allNotes, sourceNoteId);

            db.Execute("DELETE FROM NoteMentions WHERE SourceNoteId = @sourceNoteId", new { sourceNoteId }, tx);
            db.Execute("DELETE FROM NoteLinks WHERE SourceNoteId = @sourceNoteId", new { sourceNoteId }, tx);

            foreach (var m in resolved)
            {
                db.Execute(@"
                    INSERT INTO NoteMentions (SourceNoteId, OccurrenceOrder, RawToken, DisplayLabel, CustomAlias, TargetNoteId, Status)
                    VALUES (@SourceNoteId, @OccurrenceOrder, @RawToken, @DisplayLabel, @CustomAlias, @TargetNoteId, @Status);",
                    new
                    {
                        SourceNoteId = sourceNoteId,
                        m.OccurrenceOrder,
                        m.RawToken,
                        m.DisplayLabel,
                        m.CustomAlias,
                        m.TargetNoteId,
                        m.Status
                    }, tx);

                // Hanya token dengan tujuan pasti (TargetNoteId != null) yang masuk ke korelasi aktif NoteLinks!
                if (m.TargetNoteId.HasValue && m.TargetNoteId.Value != sourceNoteId)
                {
                    db.Execute("INSERT OR IGNORE INTO NoteLinks (SourceNoteId, TargetNoteId) VALUES (@s, @t)",
                        new { s = sourceNoteId, t = m.TargetNoteId.Value }, tx);
                }
            }
        }

        public static void ToggleNoteFavorite(int noteId, bool isFavorite)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                db.Execute("UPDATE Notes SET IsFavorite = @fav WHERE Id = @noteId",
                    new { fav = isFavorite ? 1 : 0, noteId });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>
        /// Mengonversi jenis catatan (Cepat / Referensi / Ide) dengan mempertahankan ID, isi, tanggal buat, tag, tautan, dan sumber (ZETTELKASTEN.md §2).
        /// </summary>
        public static bool ConvertNoteType(int noteId, string targetJenis, string? judulBaru, NoteSource? sumberTambahan, out string pesanError)
        {
            var note = GetNote(noteId);
            if (note == null)
            {
                pesanError = "Catatan tidak ditemukan.";
                return false;
            }

            string norm = NoteTypes.Normalize(targetJenis);
            string judul = !string.IsNullOrWhiteSpace(judulBaru) ? judulBaru!.Trim() : note.JudulCatatan;
            if (norm != NoteTypes.Cepat && string.IsNullOrWhiteSpace(judul))
                judul = note.JudulTampil;

            var sources = note.Sources.ToList();
            if (sumberTambahan != null)
                sources.Add(sumberTambahan);

            if (!ValidateNoteForSave(norm, judul, note.IsiCatatan, sources, isExistingReferenceWithLostSource: false, out pesanError))
                return false;

            note.Jenis = norm;
            note.JudulCatatan = judul;
            SaveNoteV3(note, sources, note.Tags, note.Mentions);
            return true;
        }

        /// <summary>Menduplikasi catatan menjadi entri baru dengan ID baru.</summary>
        public static int DuplicateNote(int sourceNoteId)
        {
            var src = GetNote(sourceNoteId) ?? throw new InvalidOperationException("Catatan asal tidak ditemukan.");
            var copy = new Note
            {
                Id = 0,
                EbookId = src.EbookId,
                Jenis = src.Jenis,
                JudulCatatan = string.IsNullOrWhiteSpace(src.JudulCatatan) ? "" : src.JudulCatatan.Trim() + " — Salinan",
                IsiCatatan = src.IsiCatatan,
                IsiFormat = src.IsiFormat,
                FormatIsi = src.FormatIsi,
                IsFavorite = false
            };
            var copiedSources = src.Sources.Select(s => new NoteSource
            {
                EbookId = s.EbookId,
                JudulBukuSnapshot = s.JudulBukuSnapshot,
                PenulisSnapshot = s.PenulisSnapshot,
                KategoriSnapshot = s.KategoriSnapshot,
                FilePathSnapshot = s.FilePathSnapshot,
                Halaman = s.Halaman,
                Kutipan = s.Kutipan
            }).ToList();

            var copiedMentions = src.Mentions.Select(m => new NoteMention
            {
                OccurrenceOrder = m.OccurrenceOrder,
                RawToken = m.RawToken,
                DisplayLabel = m.DisplayLabel,
                CustomAlias = m.CustomAlias,
                TargetNoteId = m.TargetNoteId,
                Status = m.Status
            }).ToList();

            return SaveNoteV3(copy, copiedSources, src.Tags, copiedMentions);
        }

        /// <summary>
        /// "Buat ide terkait" dari catatan A (ZETTELKASTEN.md §2):
        /// Membuat catatan Ide baru B (ID baru) dan menyisipkan tepat satu hubungan eksplisit A -> B
        /// TANPA menyisipkan B -> A palsu (backlink pada B otomatis muncul dari relasi A -> B!).
        /// </summary>
        public static int CreateLinkedIdeaFromNote(int originNoteId, string judulIdeBaru, string isiIdeBaru, bool appendLinkToOrigin = true)
        {
            var origin = GetNote(originNoteId) ?? throw new InvalidOperationException("Catatan asal tidak ditemukan.");
            string cleanTitle = string.IsNullOrWhiteSpace(judulIdeBaru) ? "Ide baru" : judulIdeBaru.Trim();
            string cleanBody = string.IsNullOrWhiteSpace(isiIdeBaru)
                ? $"Pengembangan gagasan dari {origin.JudulTampil}."
                : isiIdeBaru.Trim();

            var newIdea = new Note
            {
                Id = 0,
                Jenis = NoteTypes.Ide,
                JudulCatatan = cleanTitle,
                IsiCatatan = cleanBody
            };
            int newId = SaveNoteV3(newIdea, new List<NoteSource>(), origin.Tags, null);

            if (appendLinkToOrigin)
            {
                var refreshedAll = GetNotes();
                var created = refreshedAll.First(x => x.Id == newId);
                string token = NoteLinkHelper.FormatToken(created, refreshedAll);

                var updatedOrigin = refreshedAll.First(x => x.Id == originNoteId);
                string sep = string.IsNullOrWhiteSpace(updatedOrigin.IsiCatatan) ? "" : "\r\n\r\n";
                updatedOrigin.IsiCatatan = (updatedOrigin.IsiCatatan ?? "") + sep + $"Ide terkait: {token}";

                var mentions = updatedOrigin.Mentions.ToList();
                mentions.Add(new NoteMention
                {
                    SourceNoteId = originNoteId,
                    OccurrenceOrder = mentions.Count,
                    RawToken = token[2..^2],
                    DisplayLabel = created.JudulTampil,
                    TargetNoteId = newId,
                    Status = "Terhubung"
                });
                SaveNoteV3(updatedOrigin, updatedOrigin.Sources, updatedOrigin.Tags, mentions);
            }

            return newId;
        }

        // ==================== 3. PENGHAPUSAN CATATAN AMAN & DAMPAK RELASI (ZETTELKASTEN.md §5) ====================

        /// <summary>Menghitung jumlah catatan masuk (backlinks) dan proyek yang merujuk sebuah catatan sebelum konfirmasi hapus.</summary>
        public static (int IncomingLinks, int AffectedProjects) GetNoteDeleteImpact(int noteId)
        {
            using var db = OpenConnection();
            int backlinks = db.ExecuteScalar<int>(
                "SELECT COUNT(DISTINCT SourceNoteId) FROM NoteLinks WHERE TargetNoteId = @noteId AND SourceNoteId <> @noteId",
                new { noteId });
            int projects = db.ExecuteScalar<int>(
                "SELECT COUNT(DISTINCT ProjectId) FROM ProjectNotes WHERE NoteId = @noteId",
                new { noteId });
            return (backlinks, projects);
        }

        /// <summary>
        /// Menghapus satu catatan secara atomik:
        /// - Mengubah seluruh penyebutan [[...]] pada catatan lain yang menunjuk ID ini menjadi teks biasa
        ///   (sehingga tidak pernah beralih ke catatan lain yang berjudul sama!).
        /// - Menghapus hubungan NoteLinks, NoteMentions, NoteSources, NoteTags, ProjectNotes, dan NoteDrafts terkait.
        /// </summary>
        public static void DeleteNote(int id)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();

                var allNotes = LoadAllNotesInternal(db, tx);
                var incomingSourceIds = db.Query<int>(
                    "SELECT DISTINCT SourceNoteId FROM NoteMentions WHERE TargetNoteId = @id AND SourceNoteId <> @id",
                    new { id }, tx).ToList();

                // Hapus catatan target terlebih dahulu atau sesudah konversi teks penyebutan masuk
                var remainingNotes = allNotes.Where(n => n.Id != id).ToList();

                foreach (int srcId in incomingSourceIds)
                {
                    var srcNote = allNotes.FirstOrDefault(x => x.Id == srcId);
                    if (srcNote == null) continue;

                    var srcMentions = db.Query<NoteMention>(
                        "SELECT * FROM NoteMentions WHERE SourceNoteId = @srcId ORDER BY OccurrenceOrder, Id",
                        new { srcId }, tx).ToList();

                    string plainReplaced = NoteLinkHelper.ConvertMentionsToPlainTextForDeletedTarget(
                        srcNote.IsiCatatan, srcMentions, id);

                    db.Execute("UPDATE Notes SET IsiCatatan = @plainReplaced WHERE Id = @srcId",
                        new { plainReplaced, srcId }, tx);

                    var remainingBindings = srcMentions.Where(m => m.TargetNoteId != id).ToList();
                    SyncSingleNoteMentionsAndLinks(db, tx, srcId, plainReplaced, remainingBindings, remainingNotes);
                }

                db.Execute("DELETE FROM NoteDrafts WHERE DraftKey = @k OR NoteId = @id", new { k = "note_" + id, id }, tx);
                db.Execute("DELETE FROM ProjectNotes WHERE NoteId = @id", new { id }, tx);
                db.Execute("DELETE FROM NoteLinks WHERE SourceNoteId = @id OR TargetNoteId = @id", new { id }, tx);
                db.Execute("DELETE FROM NoteMentions WHERE SourceNoteId = @id OR TargetNoteId = @id", new { id }, tx);
                db.Execute("DELETE FROM Notes WHERE Id = @id", new { id }, tx);
                db.Execute("DELETE FROM Tags WHERE NOT EXISTS (SELECT 1 FROM NoteTags nt WHERE nt.TagId = Tags.Id);", transaction: tx);

                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 4. HUBUNGKAN ULANG SUMBER & UNLINKED MENTIONS ====================

        /// <summary>Menyambungkan kembali sumber catatan yang berstatus "Di luar koleksi" ke buku pilihan pengguna secara eksplisit.</summary>
        public static void RelinkNoteSource(int noteSourceId, int targetEbookId)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();
                var book = db.QueryFirstOrDefault<Ebook>("SELECT * FROM Ebooks WHERE Id = @targetEbookId", new { targetEbookId }, tx)
                    ?? throw new InvalidOperationException("Buku tujuan tidak ditemukan di koleksi.");

                int? noteId = db.ExecuteScalar<int?>("SELECT NoteId FROM NoteSources WHERE Id = @noteSourceId", new { noteSourceId }, tx);
                if (!noteId.HasValue)
                    throw new InvalidOperationException("Rujukan sumber tidak ditemukan.");

                db.Execute(@"
                    UPDATE NoteSources
                    SET EbookId = @BookId,
                        JudulBukuSnapshot = @Judul,
                        PenulisSnapshot = @Penulis,
                        KategoriSnapshot = @Kategori,
                        FilePathSnapshot = @FilePath
                    WHERE Id = @noteSourceId;",
                    new { BookId = book.Id, book.Judul, book.Penulis, book.Kategori, book.FilePath, noteSourceId }, tx);

                db.Execute(@"
                    UPDATE Notes
                    SET EbookId = COALESCE(EbookId, @BookId)
                    WHERE Id = @NoteId;",
                    new { BookId = book.Id, NoteId = noteId.Value }, tx);

                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>
        /// Mendeteksi penyebutan judul catatan lain dalam teks biasa yang belum dibungkus [[...]] (CR-020).
        /// Tidak otomatis membuat hubungan; pengguna harus memilih untuk menautkannya secara eksplisit.
        /// </summary>
        public static List<UnlinkedMentionCandidate> FindUnlinkedMentions(int? currentNoteId, string? text)
        {
            var results = new List<UnlinkedMentionCandidate>();
            if (string.IsNullOrWhiteSpace(text)) return results;

            string body = text!;
            var bracketRanges = NoteLinkHelper.LinkPattern.Matches(body)
                .Select(m => (Start: m.Index, End: m.Index + m.Length))
                .ToList();

            var allNotes = GetNotes();
            var alreadyLinkedIds = NoteLinkHelper.ExtractMentions(body, null, allNotes, currentNoteId)
                .Where(m => m.TargetNoteId.HasValue)
                .Select(m => m.TargetNoteId!.Value)
                .ToHashSet();

            foreach (var cand in allNotes)
            {
                if (currentNoteId.HasValue && cand.Id == currentNoteId.Value) continue;
                if (alreadyLinkedIds.Contains(cand.Id)) continue;

                string title = cand.JudulCatatan.Trim();
                if (title.Length < 4) continue; // Hindari kata terlalu pendek

                int searchFrom = 0;
                while (searchFrom < body.Length)
                {
                    int idx = body.IndexOf(title, searchFrom, StringComparison.OrdinalIgnoreCase);
                    if (idx < 0) break;
                    int end = idx + title.Length;

                    bool insideBrackets = bracketRanges.Any(r => idx >= r.Start && idx < r.End);
                    bool wordBoundaryLeft = idx == 0 || !char.IsLetterOrDigit(body[idx - 1]);
                    bool wordBoundaryRight = end >= body.Length || !char.IsLetterOrDigit(body[end]);

                    if (!insideBrackets && wordBoundaryLeft && wordBoundaryRight)
                    {
                        results.Add(new UnlinkedMentionCandidate
                        {
                            CandidateNoteId = cand.Id,
                            JudulCatatan = title,
                            Jenis = cand.Jenis,
                            SumberRingkas = cand.SumberRingkas,
                            CharIndex = idx,
                            MatchLength = title.Length
                        });
                        break;
                    }
                    searchFrom = idx + 1;
                }
            }
            return results;
        }

        // ==================== 5. TAG CATATAN & DRAF OTOMATIS (CR-015, CR-017) ====================

        public static string NormalizeTag(string? raw) =>
            (raw ?? "").Trim().TrimStart('#').Trim().ToLowerInvariant();

        public static List<TagItem> GetNoteTagsWithCounts()
        {
            using var db = OpenConnection();
            return db.Query<TagItem>(@"
                SELECT t.Id, t.NamaNorm, t.NamaTampil, COUNT(nt.NoteId) AS Jumlah
                FROM Tags t
                INNER JOIN NoteTags nt ON nt.TagId = t.Id
                GROUP BY t.Id, t.NamaNorm, t.NamaTampil
                ORDER BY Jumlah DESC, t.NamaTampil COLLATE NOCASE;").ToList();
        }

        public static void SaveDraft(NoteDraft draft)
        {
            CheckSimulatedWriteFailure();
            draft.SavedAt = Now();
            using var db = OpenConnection();
            db.Execute(@"
                INSERT OR REPLACE INTO NoteDrafts
                (DraftKey, NoteId, Jenis, JudulCatatan, IsiCatatan, IsiFormat, FormatIsi, IsFavorite, SourcesJson, TagsJson, MentionsJson, BaseUpdatedAt, SavedAt)
                VALUES (@DraftKey, @NoteId, @Jenis, @JudulCatatan, @IsiCatatan, @IsiFormat, @FormatIsi, @Fav, @SourcesJson, @TagsJson, @MentionsJson, @BaseUpdatedAt, @SavedAt);",
                new
                {
                    draft.DraftKey,
                    draft.NoteId,
                    Jenis = NoteTypes.Normalize(draft.Jenis),
                    draft.JudulCatatan,
                    draft.IsiCatatan,
                    draft.IsiFormat,
                    FormatIsi = string.IsNullOrWhiteSpace(draft.FormatIsi) ? "plain" : draft.FormatIsi,
                    Fav = draft.IsFavorite ? 1 : 0,
                    draft.SourcesJson,
                    draft.TagsJson,
                    draft.MentionsJson,
                    draft.BaseUpdatedAt,
                    draft.SavedAt
                });
        }

        public static NoteDraft? GetDraft(string draftKey)
        {
            using var db = OpenConnection();
            return db.QueryFirstOrDefault<NoteDraft>("SELECT * FROM NoteDrafts WHERE DraftKey = @draftKey", new { draftKey });
        }

        public static List<NoteDraft> GetAllDrafts()
        {
            using var db = OpenConnection();
            return db.Query<NoteDraft>("SELECT * FROM NoteDrafts ORDER BY SavedAt DESC").ToList();
        }

        public static void DeleteDraft(string draftKey)
        {
            using var db = OpenConnection();
            db.Execute("DELETE FROM NoteDrafts WHERE DraftKey = @draftKey", new { draftKey });
        }

        // ==================== 6. PROYEK & KERANGKA TULISAN (CR-021 / D1) ====================

        public static List<Project> GetProjects(bool includeArchived = true)
        {
            using var db = OpenConnection();
            string where = includeArchived ? "" : "WHERE p.IsArchived = 0";
            return db.Query<Project>($@"
                SELECT p.Id, p.NamaProyek, p.Deskripsi, p.IsArchived, p.TanggalDibuat,
                       (SELECT COUNT(*) FROM ProjectNotes pn WHERE pn.ProjectId = p.Id) AS JumlahCatatan
                FROM Projects p
                {where}
                ORDER BY p.IsArchived ASC, p.Id DESC;").ToList();
        }

        public static int CreateProject(string namaProyek, string deskripsi = "")
        {
            CheckSimulatedWriteFailure();
            if (string.IsNullOrWhiteSpace(namaProyek))
                throw new ArgumentException("Nama proyek tidak boleh kosong.");

            int id;
            using (var db = OpenConnection())
            {
                id = db.ExecuteScalar<int>(@"
                    INSERT INTO Projects (NamaProyek, Deskripsi, IsArchived, TanggalDibuat)
                    VALUES (@nama, @desc, 0, @tgl);
                    SELECT last_insert_rowid();",
                    new { nama = namaProyek.Trim(), desc = (deskripsi ?? "").Trim(), tgl = Now() });
            }
            AppEvents.RaiseDataChanged();
            return id;
        }

        public static void UpdateProject(int projectId, string namaProyek, string deskripsi, bool isArchived)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                db.Execute(@"
                    UPDATE Projects
                    SET NamaProyek = @nama, Deskripsi = @desc, IsArchived = @arch
                    WHERE Id = @projectId;",
                    new { nama = namaProyek.Trim(), desc = (deskripsi ?? "").Trim(), arch = isArchived ? 1 : 0, projectId });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menghapus wadah proyek tanpa menghapus catatan aslinya sama sekali.</summary>
        public static void DeleteProject(int projectId)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM Projects WHERE Id = @projectId", new { projectId });
            }
            AppEvents.RaiseDataChanged();
        }

        public static List<ProjectNote> GetProjectNotes(int projectId)
        {
            using var db = OpenConnection();
            return db.Query<ProjectNote>(@"
                SELECT pn.ProjectId, pn.NoteId, pn.Posisi, pn.CatatanProyek,
                       n.JudulCatatan, n.IsiCatatan, n.Jenis
                FROM ProjectNotes pn
                INNER JOIN Notes n ON n.Id = pn.NoteId
                WHERE pn.ProjectId = @projectId
                ORDER BY pn.Posisi ASC, pn.NoteId ASC;", new { projectId }).ToList();
        }

        public static void AddNoteToProject(int projectId, int noteId, string catatanProyek = "")
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                int nextPos = db.ExecuteScalar<int>(
                    "SELECT COALESCE(MAX(Posisi), -1) + 1 FROM ProjectNotes WHERE ProjectId = @projectId",
                    new { projectId });
                db.Execute(@"
                    INSERT OR IGNORE INTO ProjectNotes (ProjectId, NoteId, Posisi, CatatanProyek)
                    VALUES (@projectId, @noteId, @nextPos, @catatanProyek);",
                    new { projectId, noteId, nextPos, catatanProyek = catatanProyek ?? "" });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Melepas catatan dari proyek tanpa menghapus catatan aslinya.</summary>
        public static void RemoveNoteFromProject(int projectId, int noteId)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                db.Execute("DELETE FROM ProjectNotes WHERE ProjectId = @projectId AND NoteId = @noteId",
                    new { projectId, noteId });
            }
            AppEvents.RaiseDataChanged();
        }

        /// <summary>Menyimpan urutan posisi catatan yang independen untuk satu proyek tertentu.</summary>
        public static void ReorderProjectNotes(int projectId, IReadOnlyList<int> orderedNoteIds)
        {
            CheckSimulatedWriteFailure();
            using (var db = OpenConnection())
            {
                using var tx = db.BeginTransaction();
                for (int i = 0; i < orderedNoteIds.Count; i++)
                {
                    db.Execute("UPDATE ProjectNotes SET Posisi = @pos WHERE ProjectId = @projectId AND NoteId = @noteId",
                        new { pos = i, projectId, noteId = orderedNoteIds[i] }, tx);
                }
                tx.Commit();
            }
            AppEvents.RaiseDataChanged();
        }

        // ==================== 7. EKSPOR MARKDOWN BEBAS BENTURAN NAMA (CR-008 / D2) ====================

        /// <summary>
        /// Mengekspor sekumpulan catatan (dan opsional indeks kerangka proyek) ke berkas Markdown (.md) UTF-8:
        /// - Mendukung penuh karakter Unicode.
        /// - Menyertakan metadata jenis, tanggal, tag, dan sumber (buku, penulis, halaman, kutipan).
        /// - Mengonversi tautan internal menjadi tautan relatif antarberkas Markdown ([Label](nama-file.md)).
        /// - Menjamin judul kembar tidak saling menimpa berkas (slug unik deterministik).
        /// </summary>
        public static List<string> ExportNotesToMarkdown(
            string outputDirectory,
            IReadOnlyList<Note> notesToExport,
            Project? projectOutline = null)
        {
            Directory.CreateDirectory(outputDirectory);
            var allNotes = GetNotes();
            var allMap = allNotes.ToDictionary(n => n.Id);

            // Alokasikan nama berkas unik bebas benturan untuk seluruh catatan yang diekspor
            var usedFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var fileById = new Dictionary<int, string>();

            foreach (var n in notesToExport)
            {
                string baseSlug = MakeSafeSlug(n.JudulTampil);
                string candidate = baseSlug + ".md";
                int suffix = 2;
                while (!usedFileNames.Add(candidate))
                {
                    candidate = $"{baseSlug}-{suffix}.md";
                    suffix++;
                }
                fileById[n.Id] = candidate;
            }

            var writtenFiles = new List<string>();

            foreach (var n in notesToExport)
            {
                string fileName = fileById[n.Id];
                string fullPath = Path.Combine(outputDirectory, fileName);
                var sb = new StringBuilder();

                sb.AppendLine($"# {n.JudulTampil}");
                sb.AppendLine();
                sb.AppendLine($"- **ID Catatan**: #{n.Id}");
                sb.AppendLine($"- **Jenis**: {NoteTypes.LabelTampil(n.Jenis)}");
                sb.AppendLine($"- **Tanggal**: {n.TanggalDiubah}");
                if (n.Tags.Count > 0)
                    sb.AppendLine($"- **Tag**: {string.Join(", ", n.Tags.Select(t => "#" + t))}");

                if (n.Sources.Count > 0)
                {
                    sb.AppendLine("- **Sumber Bacaan**:");
                    foreach (var s in n.Sources)
                    {
                        string statusKoleksi = s.IsOutOfCollection ? " *(Di luar koleksi)*" : "";
                        string hlm = s.Halaman.HasValue ? $", hlm. {s.Halaman.Value}" : "";
                        string penulis = string.IsNullOrWhiteSpace(s.PenulisTampil) ? "" : $" — {s.PenulisTampil}";
                        sb.AppendLine($"  - *{s.JudulBukuTampil}*{penulis}{hlm}{statusKoleksi}");
                        if (!string.IsNullOrWhiteSpace(s.Kutipan))
                            sb.AppendLine($"    > \"{s.Kutipan.Replace("\r\n", " ").Replace('\n', ' ')}\"");
                    }
                }

                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();

                // Konversi isi beserta gaya paragraf/inline & tautan relatif
                string renderedBody = RenderBodyAsMarkdown(n, allNotes, fileById, allMap);
                sb.AppendLine(renderedBody);

                File.WriteAllText(fullPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                writtenFiles.Add(fullPath);
            }

            if (projectOutline != null)
            {
                string indexName = $"00-Proyek-{MakeSafeSlug(projectOutline.NamaProyek)}.md";
                int idxSuffix = 2;
                while (!usedFileNames.Add(indexName))
                {
                    indexName = $"00-Proyek-{MakeSafeSlug(projectOutline.NamaProyek)}-{idxSuffix}.md";
                    idxSuffix++;
                }
                string indexPath = Path.Combine(outputDirectory, indexName);
                var psb = new StringBuilder();
                psb.AppendLine($"# Proyek: {projectOutline.NamaProyek}");
                if (!string.IsNullOrWhiteSpace(projectOutline.Deskripsi))
                {
                    psb.AppendLine();
                    psb.AppendLine(projectOutline.Deskripsi);
                }
                psb.AppendLine();
                psb.AppendLine("## Urutan Kerangka Catatan");
                psb.AppendLine();
                for (int i = 0; i < notesToExport.Count; i++)
                {
                    var item = notesToExport[i];
                    string rel = Uri.EscapeDataString(fileById[item.Id]);
                    psb.AppendLine($"{i + 1}. [{item.JudulTampil}]({rel}) — *{NoteTypes.LabelTampil(item.Jenis)}*");
                }
                File.WriteAllText(indexPath, psb.ToString(), new UTF8Encoding(false));
                writtenFiles.Insert(0, indexPath);
            }

            return writtenFiles;
        }

        private static string RenderBodyAsMarkdown(
            Note note,
            IReadOnlyList<Note> allNotes,
            IReadOnlyDictionary<int, string> exportedFilesById,
            IReadOnlyDictionary<int, Note> allMap)
        {
            string rawText = note.IsiCatatan ?? "";
            var fmt = note.FormatIsi == "secfmt" ? SecarikDocFormat.FromJson(note.IsiFormat) : new SecarikDocFormat();
            var mentions = NoteLinkHelper.ExtractMentions(rawText, note.Mentions, allNotes, note.Id);

            // Pertama ganti token [[...]] dengan tautan Markdown relatif bila target ikut diekspor, atau teks tebal/tautan bersih
            var matches = NoteLinkHelper.LinkPattern.Matches(rawText);
            var converted = new StringBuilder(rawText.Length + 64);
            int lastPos = 0;
            int order = 0;

            foreach (Match m in matches)
            {
                var parsed = NoteLinkHelper.ParseRawToken(m.Groups[1].Value);
                if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan))
                    continue;

                converted.Append(rawText, lastPos, m.Index - lastPos);
                var bound = mentions.FirstOrDefault(x => x.OccurrenceOrder == order);
                string label = bound?.DisplayLabel ?? parsed.JudulCatatan;

                if (bound?.TargetNoteId != null && exportedFilesById.TryGetValue(bound.TargetNoteId.Value, out string? targetFile))
                {
                    string encodedFile = Uri.EscapeDataString(targetFile);
                    converted.Append($"[{label}]({encodedFile})");
                }
                else if (bound?.TargetNoteId != null && allMap.TryGetValue(bound.TargetNoteId.Value, out var targetNote))
                {
                    converted.Append($"[[{targetNote.JudulTampil}]]");
                }
                else
                {
                    converted.Append(label);
                }

                lastPos = m.Index + m.Length;
                order++;
            }
            converted.Append(rawText, lastPos, rawText.Length - lastPos);

            string[] lines = converted.ToString().Replace("\r\n", "\n").Split('\n');
            var paraMap = fmt.Paragraphs.ToDictionary(p => p.Line, p => p.Kind);
            var outSb = new StringBuilder();
            int olCounter = 1;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                paraMap.TryGetValue(i, out string? kind);
                if (kind != "ol") olCounter = 1;

                switch (kind)
                {
                    case "h2":
                        outSb.AppendLine(string.IsNullOrWhiteSpace(line) ? "" : "## " + line);
                        break;
                    case "quote":
                        outSb.AppendLine("> " + line);
                        break;
                    case "ul":
                        outSb.AppendLine(string.IsNullOrWhiteSpace(line) ? "" : "- " + line);
                        break;
                    case "ol":
                        if (string.IsNullOrWhiteSpace(line)) outSb.AppendLine();
                        else { outSb.AppendLine($"{olCounter}. {line}"); olCounter++; }
                        break;
                    default:
                        outSb.AppendLine(line);
                        break;
                }
            }

            return outSb.ToString().TrimEnd();
        }

        private static string MakeSafeSlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return "catatan";
            var invalid = Path.GetInvalidFileNameChars().ToHashSet();
            var sb = new StringBuilder();
            bool prevDash = false;

            foreach (char ch in title.Trim())
            {
                if (invalid.Contains(ch) || char.IsWhiteSpace(ch) || ch is '/' or '\\' or ':' or '*' or '?' or '"' or '<' or '>' or '|')
                {
                    if (!prevDash && sb.Length > 0)
                    {
                        sb.Append('-');
                        prevDash = true;
                    }
                }
                else
                {
                    sb.Append(ch);
                    prevDash = false;
                }
            }

            string res = sb.ToString().Trim('-', '.');
            if (res.Length > 64) res = res[..64].Trim('-', '.');
            return res.Length == 0 ? "catatan" : res;
        }
    }
}
