// ============================================================================
// FILE        : Models.cs
// PERAN       : Definisi seluruh model data (POCO / DTO), format dokumen lokal,
//               parser tautan berbasis ID + kompatibilitas [[Judul]], dan Event Bus.
// DAFTAR ISI  :
//   1. Konstanta & Entitas Inti : NoteTypes, Ebook, Note, NoteSource, Category
//   2. Relasi, Tag, Draf, Proyek: NoteMention, NoteLink, NoteDraft, Project,
//                                 ProjectNote, MigrationConflict, BackupRestoreResult
//   3. Format Teks Aman         : SecarikDocFormat (tanpa raw HTML di DB produksi)
//   4. DTO Analitik & Graf      : BookItem, StatusCount, RingkasanData, StatistikData,
//                                 GraphNode, GraphEdge, GraphData
//   5. Resolusi Tautan ID       : NoteLinkRef, NoteLinkHelper
//   6. Event Bus Observer       : AppEvents
// TERKAIT     : DatabaseHelper.cs, DatabaseHelper.Zettelkasten.cs, GrafikHtml.cs, UC_*.cs
// ============================================================================

using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace AppPerpustakaan
{
    // ==================== 1. KONSTANTA JENIS CATATAN & ENTITAS INTI ====================

    /// <summary>Tiga jenis utama catatan Zettelkasten sesuai PRD 2.1 dan ZETTELKASTEN.md.</summary>
    public static class NoteTypes
    {
        public const string Cepat = "Cepat";
        public const string Referensi = "Referensi";
        public const string Ide = "Ide";

        public static readonly string[] Semua = { Ide, Referensi, Cepat };

        public static string Normalize(string? jenis)
        {
            if (string.Equals(jenis, Cepat, StringComparison.OrdinalIgnoreCase)) return Cepat;
            if (string.Equals(jenis, Referensi, StringComparison.OrdinalIgnoreCase)) return Referensi;
            return Ide;
        }

        public static string LabelTampil(string? jenis) => Normalize(jenis) switch
        {
            Cepat => "Cepat",
            Referensi => "Referensi",
            _ => "Ide permanen"
        };
    }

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
        public string FilePath { get; set; } = "";
        public string TanggalDitambahkan { get; set; } = "";
        public string? TanggalSelesai { get; set; }
        /// <summary>Nomor halaman PDF terakhir yang dicatat pembaca (dimulai dari 1, opsional).</summary>
        public int? HalamanTerakhir { get; set; }
    }

    /// <summary>
    /// Representasi satu catatan pada tabel Notes (Skema v2: mandiri, multi-sumber, berjenis Cepat/Referensi/Ide).
    /// Tetap mempertahankan properti kompatibilitas lama (EbookId, JudulBuku, Kategori).
    /// </summary>
    public class Note
    {
        public int Id { get; set; }
        /// <summary>Rujukan buku utama aktif (NULL jika catatan mandiri atau buku telah dihapus dari koleksi).</summary>
        public int? EbookId { get; set; }
        /// <summary>Jenis catatan: "Cepat", "Referensi", atau "Ide".</summary>
        public string Jenis { get; set; } = NoteTypes.Ide;
        public string JudulBuku { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string JudulCatatan { get; set; } = "";
        public string IsiCatatan { get; set; } = "";
        /// <summary>Metadata format paragraf/rentang teks JSON aman (kosong untuk catatan teks biasa lama).</summary>
        public string IsiFormat { get; set; } = "";
        /// <summary>"plain" untuk catatan teks biasa/lama, "secfmt" untuk catatan berformat editor V3.</summary>
        public string FormatIsi { get; set; } = "plain";
        public bool IsFavorite { get; set; }
        public string TanggalDibuat { get; set; } = "";
        public string TanggalDiubah { get; set; } = "";

        // Metadata turunan untuk tampilan daftar & editor V3
        public int JumlahSumber { get; set; }
        public bool AdaSumberDiluarKoleksi { get; set; }
        public int OutgoingLinkCount { get; set; }
        public int IncomingLinkCount { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<NoteSource> Sources { get; set; } = new();
        public List<NoteMention> Mentions { get; set; } = new();

        /// <summary>
        /// Judul tampilan catatan: memakai JudulCatatan bila ada, atau baris pertama IsiCatatan
        /// (khususnya pada Catatan Cepat tanpa judul sesuai ZETTELKASTEN.md §2).
        /// </summary>
        public string JudulTampil
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(JudulCatatan))
                    return JudulCatatan.Trim();

                string bersih = NoteLinkHelper.DisplayPlainText(IsiCatatan);
                foreach (string baris in bersih.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string t = baris.Trim();
                    if (t.Length > 0)
                        return t.Length <= 52 ? t : t[..51] + "…";
                }
                return "Tanpa judul";
            }
        }

        /// <summary>Label ringkas sumber utama untuk tampilan kartu dan pemilih tautan.</summary>
        public string SumberRingkas
        {
            get
            {
                if (Sources.Count > 0)
                {
                    var utama = Sources[0];
                    string nama = string.IsNullOrWhiteSpace(utama.JudulBukuTampil) ? "Sumber tanpa judul" : utama.JudulBukuTampil;
                    if (utama.IsOutOfCollection) nama += " (Di luar koleksi)";
                    return Sources.Count > 1 ? $"{nama} +{Sources.Count - 1}" : nama;
                }
                if (!string.IsNullOrWhiteSpace(JudulBuku))
                {
                    string nama = AdaSumberDiluarKoleksi ? $"{JudulBuku} (Di luar koleksi)" : JudulBuku;
                    return JumlahSumber > 1 ? $"{nama} +{JumlahSumber - 1}" : nama;
                }
                return "Mandiri";
            }
        }
    }

    /// <summary>
    /// Rujukan sumber buku pada sebuah catatan (tabel NoteSources).
    /// Menyimpan snapshot metadata buku sehingga saat buku dihapus dari koleksi, riwayat sumber tetap utuh.
    /// </summary>
    public class NoteSource
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        /// <summary>NULL apabila buku telah dikeluarkan/dihapus dari katalog Ebooks ("Di luar koleksi").</summary>
        public int? EbookId { get; set; }
        public string JudulBukuSnapshot { get; set; } = "";
        public string PenulisSnapshot { get; set; } = "";
        public string KategoriSnapshot { get; set; } = "";
        public string FilePathSnapshot { get; set; } = "";
        /// <summary>Nomor halaman PDF mulai dari 1 (NULL jika tidak ditentukan).</summary>
        public int? Halaman { get; set; }
        public string Kutipan { get; set; } = "";
        public int Urutan { get; set; }

        // Kolom hasil LEFT JOIN ke Ebooks aktif bila EbookId masih ada
        public string? JudulBukuAktif { get; set; }
        public string? PenulisAktif { get; set; }
        public string? KategoriAktif { get; set; }
        public string? FilePathAktif { get; set; }

        public bool IsOutOfCollection => !EbookId.HasValue;
        public string JudulBukuTampil => !string.IsNullOrWhiteSpace(JudulBukuAktif) ? JudulBukuAktif! : JudulBukuSnapshot;
        public string PenulisTampil => !string.IsNullOrWhiteSpace(PenulisAktif) ? PenulisAktif! : PenulisSnapshot;
        public string KategoriTampil => !string.IsNullOrWhiteSpace(KategoriAktif) ? KategoriAktif! : KategoriSnapshot;
        public string FilePathTampil => !string.IsNullOrWhiteSpace(FilePathAktif) ? FilePathAktif! : FilePathSnapshot;
    }

    /// <summary>Representasi satu kategori buku pada tabel Categories beserta jumlah buku yang memakainya.</summary>
    public class Category
    {
        public int Id { get; set; }
        public string NamaKategori { get; set; } = "";
        public int Jumlah { get; set; }
        public override string ToString() => $"{NamaKategori}   ·   {Jumlah} buku";
    }

    // ==================== 2. RELASI BERBASIS ID, TAG, DRAF, PROYEK & PEMULIHAN ====================

    /// <summary>
    /// Rekaman setiap kemunculan penyebutan tautan [[...]] di dalam sebuah catatan (tabel NoteMentions).
    /// Menyimpan TargetNoteId eksplisit agar judul kembar dan perubahan judul tetap menjaga identitas tujuan.
    /// </summary>
    public class NoteMention
    {
        public int Id { get; set; }
        public int SourceNoteId { get; set; }
        public int OccurrenceOrder { get; set; }
        public int CharStart { get; set; }
        public int CharLength { get; set; }
        public string RawToken { get; set; } = "";
        public string TargetTitleHint { get; set; } = "";
        public string? BookHint { get; set; }
        public string DisplayLabel { get; set; } = "";
        public string? CustomAlias { get; set; }
        public int? TargetNoteId { get; set; }
        /// <summary>"Terhubung", "Belum terhubung", atau "Ambigu".</summary>
        public string Status { get; set; } = "Belum terhubung";
    }

    /// <summary>Pasangan berarah unik (SourceNoteId -> TargetNoteId) pada tabel NoteLinks.</summary>
    public class NoteLink
    {
        public int SourceNoteId { get; set; }
        public int TargetNoteId { get; set; }
    }

    /// <summary>Tag catatan ternormalisasi beserta jumlah catatan yang memakainya.</summary>
    public class TagItem
    {
        public int Id { get; set; }
        public string NamaNorm { get; set; } = "";
        public string NamaTampil { get; set; } = "";
        public int Jumlah { get; set; }
    }

    /// <summary>Draf otomatis editor catatan yang belum di-commit ke tabel Notes (tabel NoteDrafts).</summary>
    public class NoteDraft
    {
        /// <summary>"new" untuk draf catatan baru, atau "note_{Id}" untuk suntingan catatan lama.</summary>
        public string DraftKey { get; set; } = "new";
        public int? NoteId { get; set; }
        public string Jenis { get; set; } = NoteTypes.Ide;
        public string JudulCatatan { get; set; } = "";
        public string IsiCatatan { get; set; } = "";
        public string IsiFormat { get; set; } = "";
        public string FormatIsi { get; set; } = "plain";
        public bool IsFavorite { get; set; }
        public string SourcesJson { get; set; } = "[]";
        public string TagsJson { get; set; } = "[]";
        public string MentionsJson { get; set; } = "[]";
        public string? BaseUpdatedAt { get; set; }
        public string SavedAt { get; set; } = "";
    }

    /// <summary>Wadah proyek / kerangka tulisan yang merujuk sejumlah catatan tanpa menggandakan isi.</summary>
    public class Project
    {
        public int Id { get; set; }
        public string NamaProyek { get; set; } = "";
        public string Deskripsi { get; set; } = "";
        public bool IsArchived { get; set; }
        public string TanggalDibuat { get; set; } = "";
        public int JumlahCatatan { get; set; }
    }

    /// <summary>Keanggotaan sebuah catatan di dalam satu proyek dengan urutan posisi independen per proyek.</summary>
    public class ProjectNote
    {
        public int ProjectId { get; set; }
        public int NoteId { get; set; }
        public int Posisi { get; set; }
        public string CatatanProyek { get; set; } = "";
        public string JudulCatatan { get; set; } = "";
        public string IsiCatatan { get; set; } = "";
        public string Jenis { get; set; } = NoteTypes.Ide;
    }

    /// <summary>Catatan konflik sumber atau tautan ambigu yang ditemukan saat migrasi skema v1 -> v2.</summary>
    public class MigrationConflict
    {
        public int Id { get; set; }
        public int NoteId { get; set; }
        public string JenisKonflik { get; set; } = "";
        public string Detail { get; set; } = "";
        public string Tanggal { get; set; } = "";
    }

    /// <summary>Hasil operasi pencadangan atau pemulihan basis data SQLite.</summary>
    public class BackupRestoreResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string? BackupPath { get; set; }
        public int BooksCount { get; set; }
        public int NotesCount { get; set; }
    }

    /// <summary>Penyebutan judul catatan lain dalam teks biasa yang belum dijadikan tautan [[...]] (CR-020).</summary>
    public class UnlinkedMentionCandidate
    {
        public int CandidateNoteId { get; set; }
        public string JudulCatatan { get; set; } = "";
        public string Jenis { get; set; } = NoteTypes.Ide;
        public string SumberRingkas { get; set; } = "";
        public int CharIndex { get; set; }
        public int MatchLength { get; set; }
    }

    // ==================== 3. FORMAT DOKUMEN EDITOR AMAN (TANPA RAW HTML) ====================

    /// <summary>Gaya paragraf per indeks baris (\n) pada editor V3.</summary>
    public class DocParagraphStyle
    {
        public int Line { get; set; }
        /// <summary>"h2", "quote", "ul", atau "ol".</summary>
        public string Kind { get; set; } = "normal";
    }

    /// <summary>Rentang gaya karakter inline (Bold, Italic, Underline, Strikeout) pada editor V3.</summary>
    public class DocInlineSpan
    {
        public int Start { get; set; }
        public int Length { get; set; }
        public bool Bold { get; set; }
        public bool Italic { get; set; }
        public bool Underline { get; set; }
        public bool Strike { get; set; }
    }

    /// <summary>
    /// Struktur serialisasi ringan untuk menyimpan pemformatan teks RichTextBox secara aman di SQLite
    /// tanpa menyimpan raw HTML maupun RTF spesifik mesin.
    /// </summary>
    public class SecarikDocFormat
    {
        public List<DocParagraphStyle> Paragraphs { get; set; } = new();
        public List<DocInlineSpan> Spans { get; set; } = new();

        public bool IsEmpty => Paragraphs.Count == 0 && Spans.Count == 0;

        public string ToJson() => IsEmpty ? "" : JsonConvert.SerializeObject(this);

        public static SecarikDocFormat FromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new SecarikDocFormat();
            try
            {
                return JsonConvert.DeserializeObject<SecarikDocFormat>(json) ?? new SecarikDocFormat();
            }
            catch
            {
                return new SecarikDocFormat();
            }
        }
    }

    // ==================== 4. DTO PROYEKSI, ANALITIK & KNOWLEDGE GRAPH ====================

    public class BookItem
    {
        public int Id { get; set; }
        public string Judul { get; set; } = "";
        public string Penulis { get; set; } = "";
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
        public int CatatanCepat { get; set; }
        public int CatatanIde { get; set; }
        public int CatatanReferensi { get; set; }
        public int CatatanFavorit { get; set; }
        public int CatatanTanpaBuku { get; set; }
        public int TautanBerarahUnik { get; set; }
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
        // Statistik pengetahuan Zettelkasten (CR-022 / D3)
        public int TotalCatatanSemuaWaktu { get; set; }
        public int TotalIde { get; set; }
        public int TotalReferensiCatatan { get; set; }
        public int TotalCepat { get; set; }
        public int IdePeriode { get; set; }
        public int ReferensiCatatanPeriode { get; set; }
        public int CepatPeriode { get; set; }
        public int TautanBerarahUnik { get; set; }
        public int TautanBerarahPeriode { get; set; }
        public List<LabelCount> PerKategori { get; set; } = new();
        public List<BulanCount> PerBulan { get; set; } = new();
    }

    /// <summary>Simpul visualisasi Knowledge Graph (EntityId memetakan kembali ke Note.Id atau Ebook.Id asli).</summary>
    public class GraphNode
    {
        public int Id { get; set; }
        public string Label { get; set; } = "";
        public string Tipe { get; set; } = "buku";
        public int? EntityId { get; set; }
        public string SubTipe { get; set; } = "";
        public bool Standalone { get; set; }
    }

    /// <summary>Garis penghubung Knowledge Graph; Directed = true untuk tautan berarah Catatan -> Catatan.</summary>
    public class GraphEdge
    {
        public int S { get; set; }
        public int T { get; set; }
        public bool Directed { get; set; }
    }

    public class GraphData
    {
        public List<GraphNode> Nodes { get; set; } = new();
        public List<GraphEdge> Edges { get; set; } = new();
    }

    // ==================== 5. PARSER & RESOLUSI TAUTAN CATATAN BERBASIS ID ====================

    public class NoteLinkRef
    {
        public string RawToken { get; set; } = "";
        public string JudulCatatan { get; set; } = "";
        public string? JudulBuku { get; set; }
        public int? ExplicitTargetId { get; set; }
        public string? CustomAlias { get; set; }
    }

    /// <summary>
    /// Mengelola ekstraksi, resolusi berbasis ID, pembaruan nama, dan pelepasan token [[...]].
    /// Mendukung:
    /// - Bentuk lama: [[Judul Catatan]] dan [[Judul Catatan | Judul Buku]]
    /// - Bentuk ber-ID eksplisit: [[#12|Label Tampilan]] atau [[Judul Catatan #12]]
    /// - Binding pendamping (NoteMentions) sehingga judul kembar tetap terikat ke ID pilihan pengguna.
    /// </summary>
    public static class NoteLinkHelper
    {
        public static readonly Regex LinkPattern =
            new(@"\[\[([^\[\]]+)\]\]", RegexOptions.Compiled);

        private static readonly Regex LeadingIdPattern =
            new(@"^#(\d+)\s*(?:\|\s*(.*))?$", RegexOptions.Compiled);

        private static readonly Regex TrailingIdPattern =
            new(@"^(.*?)\s+#(\d+)(?:\s*\|\s*(.+))?$", RegexOptions.Compiled);

        /// <summary>Mengubah teks yang memuat token [[...]] menjadi teks tampilan bersih tanpa kurung siku.</summary>
        public static string DisplayPlainText(string? text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return LinkPattern.Replace(text, m =>
            {
                var parsed = ParseRawToken(m.Groups[1].Value);
                return !string.IsNullOrWhiteSpace(parsed.CustomAlias)
                    ? parsed.CustomAlias!
                    : parsed.JudulCatatan;
            });
        }

        /// <summary>Mengurai isi di dalam [[...]] menjadi komponen ID eksplisit, judul, petunjuk buku, atau alias.</summary>
        public static NoteLinkRef ParseRawToken(string rawInsideBrackets)
        {
            string raw = (rawInsideBrackets ?? "").Trim();
            if (raw.Length == 0)
                return new NoteLinkRef();

            // 1. Format [[#12|Label atau Alias]] atau [[#12]]
            var mLead = LeadingIdPattern.Match(raw);
            if (mLead.Success && int.TryParse(mLead.Groups[1].Value, out int leadId))
            {
                string lbl = mLead.Groups[2].Success ? mLead.Groups[2].Value.Trim() : "";
                return new NoteLinkRef
                {
                    RawToken = raw,
                    ExplicitTargetId = leadId,
                    JudulCatatan = lbl.Length > 0 ? lbl : $"#{leadId}",
                    CustomAlias = lbl.Length > 0 ? lbl : null
                };
            }

            // 2. Format [[Judul Catatan #12]] atau [[Judul Catatan #12 | Alias]]
            var mTrail = TrailingIdPattern.Match(raw);
            if (mTrail.Success && int.TryParse(mTrail.Groups[2].Value, out int trailId))
            {
                string judul = mTrail.Groups[1].Value.Trim();
                string? alias = mTrail.Groups[3].Success ? mTrail.Groups[3].Value.Trim() : null;
                if (string.IsNullOrEmpty(alias)) alias = null;
                return new NoteLinkRef
                {
                    RawToken = raw,
                    ExplicitTargetId = trailId,
                    JudulCatatan = judul.Length > 0 ? judul : (alias ?? $"#{trailId}"),
                    CustomAlias = alias
                };
            }

            // 3. Format [[Judul Catatan | Disambiguasi Buku / Alias]] atau [[Judul Catatan]]
            int pipe = raw.IndexOf('|');
            if (pipe >= 0)
            {
                string left = raw[..pipe].Trim();
                string right = raw[(pipe + 1)..].Trim();
                if (right.StartsWith('#') && int.TryParse(right[1..].Trim(), out int rightId))
                {
                    return new NoteLinkRef
                    {
                        RawToken = raw,
                        ExplicitTargetId = rightId,
                        JudulCatatan = left
                    };
                }
                return new NoteLinkRef
                {
                    RawToken = raw,
                    JudulCatatan = left,
                    JudulBuku = right.Length > 0 ? right : null
                };
            }

            return new NoteLinkRef
            {
                RawToken = raw,
                JudulCatatan = raw
            };
        }

        /// <summary>
        /// Mengekstrak seluruh kemunculan [[...]] secara berurutan lengkap dengan posisi karakter dan resolusi ID.
        /// Tidak pernah menebak kandidat pertama bila terdapat >= 2 catatan berjudul sama tanpa pengikat ID!
        /// </summary>
        public static List<NoteMention> ExtractMentions(
            string? text,
            IReadOnlyList<NoteMention>? savedBindings,
            IReadOnlyList<Note> semuaCatatan,
            int? excludeNoteId = null)
        {
            var list = new List<NoteMention>();
            if (string.IsNullOrEmpty(text)) return list;

            var byId = semuaCatatan
                .Where(n => !excludeNoteId.HasValue || n.Id != excludeNoteId.Value)
                .ToDictionary(n => n.Id);

            // Lacak pemakaian savedBindings agar dua kemunculan berjudul sama tetap mencocokkan urutannya
            var usedBindingIdx = new HashSet<int>();
            int order = 0;

            foreach (Match m in LinkPattern.Matches(text))
            {
                var parsed = ParseRawToken(m.Groups[1].Value);
                if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan))
                    continue;

                var mention = new NoteMention
                {
                    SourceNoteId = excludeNoteId ?? 0,
                    OccurrenceOrder = order,
                    CharStart = m.Index,
                    CharLength = m.Length,
                    RawToken = parsed.RawToken,
                    TargetTitleHint = parsed.JudulCatatan,
                    BookHint = parsed.JudulBuku,
                    CustomAlias = parsed.CustomAlias,
                    DisplayLabel = !string.IsNullOrWhiteSpace(parsed.CustomAlias) ? parsed.CustomAlias! : parsed.JudulCatatan
                };

                // Prioritas 1: ID eksplisit di dalam token (mis. [[#12|Alias]] atau [[Judul #12]])
                if (parsed.ExplicitTargetId.HasValue)
                {
                    if (byId.TryGetValue(parsed.ExplicitTargetId.Value, out var explicitNote))
                    {
                        mention.TargetNoteId = explicitNote.Id;
                        mention.Status = "Terhubung";
                        if (string.IsNullOrWhiteSpace(parsed.CustomAlias))
                            mention.DisplayLabel = explicitNote.JudulTampil;
                        else
                        {
                            // Bila format [[#12|Label]] memiliki label sama persis dengan judul target, itu bukan alias khusus
                            if (mLeadIsSameAsTitle(parsed, explicitNote))
                                mention.CustomAlias = null;
                        }
                    }
                    else
                    {
                        mention.TargetNoteId = null;
                        mention.Status = "Belum terhubung";
                    }
                    list.Add(mention);
                    order++;
                    continue;
                }

                // Prioritas 2: Binding pendamping yang sudah tersimpan oleh pilihan eksplisit pengguna
                NoteMention? matchedBinding = null;
                if (savedBindings != null && savedBindings.Count > 0)
                {
                    // Cari pada urutan kemunculan yang sama lebih dulu, lalu kemunculan mana pun dengan RawToken sama
                    for (int pass = 0; pass < 2 && matchedBinding == null; pass++)
                    {
                        for (int bi = 0; bi < savedBindings.Count; bi++)
                        {
                            if (usedBindingIdx.Contains(bi)) continue;
                            var sb = savedBindings[bi];
                            if (!sb.TargetNoteId.HasValue) continue;
                            if (pass == 0 && sb.OccurrenceOrder != order) continue;

                            bool tokenMatch = string.Equals(sb.RawToken?.Trim(), parsed.RawToken, StringComparison.OrdinalIgnoreCase)
                                           || string.Equals(sb.DisplayLabel?.Trim(), parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase);
                            if (tokenMatch && byId.TryGetValue(sb.TargetNoteId.Value, out var boundTarget))
                            {
                                // Pastikan judul target masih selaras atau memang terikat dari pilihan sebelumnya
                                bool titleMatchesTarget = string.Equals(boundTarget.JudulTampil, parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase)
                                                       || string.Equals(boundTarget.JudulCatatan.Trim(), parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase)
                                                       || string.Equals(sb.RawToken?.Trim(), parsed.RawToken, StringComparison.OrdinalIgnoreCase);
                                if (titleMatchesTarget)
                                {
                                    matchedBinding = sb;
                                    usedBindingIdx.Add(bi);
                                    break;
                                }
                            }
                        }
                    }
                }

                if (matchedBinding != null && matchedBinding.TargetNoteId.HasValue && byId.TryGetValue(matchedBinding.TargetNoteId.Value, out var boundNote))
                {
                    mention.TargetNoteId = boundNote.Id;
                    mention.CustomAlias = matchedBinding.CustomAlias;
                    mention.DisplayLabel = !string.IsNullOrWhiteSpace(mention.CustomAlias) ? mention.CustomAlias! : boundNote.JudulTampil;
                    mention.Status = "Terhubung";
                    list.Add(mention);
                    order++;
                    continue;
                }

                // Prioritas 3: Resolusi judul (dan disambiguasi buku lama [[Judul | Buku]] atau alias [[Judul | Alias]])
                var candidates = byId.Values.Where(n =>
                    string.Equals(n.JudulCatatan.Trim(), parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase) ||
                    (string.IsNullOrWhiteSpace(n.JudulCatatan) && string.Equals(n.JudulTampil, parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase)))
                    .ToList();

                if (!string.IsNullOrWhiteSpace(parsed.JudulBuku) && candidates.Count > 0)
                {
                    var bookMatches = candidates.Where(n =>
                        string.Equals(n.JudulBuku.Trim(), parsed.JudulBuku, StringComparison.OrdinalIgnoreCase) ||
                        n.Sources.Any(s => string.Equals(s.JudulBukuTampil.Trim(), parsed.JudulBuku, StringComparison.OrdinalIgnoreCase)))
                        .ToList();

                    if (bookMatches.Count > 0)
                    {
                        candidates = bookMatches;
                    }
                    else if (candidates.Count == 1)
                    {
                        // [[Judul Unik | Alias Pengguna]] -> bagian kanan adalah alias tampilan pengguna!
                        mention.CustomAlias = parsed.JudulBuku;
                        mention.DisplayLabel = parsed.JudulBuku!;
                    }
                }

                if (candidates.Count == 1)
                {
                    mention.TargetNoteId = candidates[0].Id;
                    mention.Status = "Terhubung";
                }
                else if (candidates.Count > 1)
                {
                    // JANGAN memilih kandidat[0] secara diam-diam saat judul kembar!
                    mention.TargetNoteId = null;
                    mention.Status = "Ambigu";
                }
                else
                {
                    mention.TargetNoteId = null;
                    mention.Status = "Belum terhubung";
                }

                list.Add(mention);
                order++;
            }

            return list;
        }

        private static bool mLeadIsSameAsTitle(NoteLinkRef parsed, Note target) =>
            !string.IsNullOrWhiteSpace(parsed.CustomAlias) &&
            (string.Equals(parsed.CustomAlias.Trim(), target.JudulCatatan.Trim(), StringComparison.OrdinalIgnoreCase) ||
             string.Equals(parsed.CustomAlias.Trim(), target.JudulTampil.Trim(), StringComparison.OrdinalIgnoreCase));

        /// <summary>Mengekstrak daftar referensi unik (kompatibilitas API lama).</summary>
        public static List<NoteLinkRef> ExtractRefs(string? text)
        {
            var result = new List<NoteLinkRef>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            foreach (Match m in LinkPattern.Matches(text))
            {
                var parsed = ParseRawToken(m.Groups[1].Value);
                if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan)) continue;

                bool sudahAda = result.Any(x =>
                    x.ExplicitTargetId == parsed.ExplicitTargetId &&
                    string.Equals(x.JudulCatatan, parsed.JudulCatatan, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(x.JudulBuku ?? "", parsed.JudulBuku ?? "", StringComparison.OrdinalIgnoreCase));

                if (!sudahAda) result.Add(parsed);
            }
            return result;
        }

        /// <summary>
        /// Mencari catatan tujuan yang pasti untuk NoteLinkRef.
        /// Mengembalikan null bila ambigu (>= 2 kandidat berjudul sama tanpa ID eksplisit).
        /// </summary>
        public static Note? ResolveTarget(NoteLinkRef linkRef, IEnumerable<Note> semuaCatatan, int? excludeNoteId = null)
        {
            var pool = semuaCatatan.Where(n => !excludeNoteId.HasValue || n.Id != excludeNoteId.Value).ToList();
            if (linkRef.ExplicitTargetId.HasValue)
                return pool.FirstOrDefault(n => n.Id == linkRef.ExplicitTargetId.Value);

            var kandidat = pool.Where(n =>
                string.Equals(n.JudulCatatan.Trim(), linkRef.JudulCatatan, StringComparison.OrdinalIgnoreCase) ||
                (string.IsNullOrWhiteSpace(n.JudulCatatan) && string.Equals(n.JudulTampil, linkRef.JudulCatatan, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (kandidat.Count == 0) return null;
            if (!string.IsNullOrWhiteSpace(linkRef.JudulBuku))
            {
                var cocokBuku = kandidat.Where(n =>
                    string.Equals(n.JudulBuku.Trim(), linkRef.JudulBuku, StringComparison.OrdinalIgnoreCase) ||
                    n.Sources.Any(s => string.Equals(s.JudulBukuTampil.Trim(), linkRef.JudulBuku, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
                if (cocokBuku.Count == 1) return cocokBuku[0];
                if (cocokBuku.Count > 1) return null;
            }
            return kandidat.Count == 1 ? kandidat[0] : null;
        }

        /// <summary>
        /// Membentuk token tautan untuk disisipkan ke editor.
        /// Bila judul unik: [[Judul]]. Bila ada catatan lain berjudul sama: [[Judul #Id]] agar terbaca rapi sekaligus pasti.
        /// </summary>
        public static string FormatToken(Note target, IEnumerable<Note> semuaCatatan)
        {
            string judul = target.JudulTampil.Trim();
            bool kembar = semuaCatatan.Any(n =>
                n.Id != target.Id &&
                (string.Equals(n.JudulCatatan.Trim(), judul, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(n.JudulTampil.Trim(), judul, StringComparison.OrdinalIgnoreCase)));

            return kembar ? $"[[{judul} #{target.Id}]]" : $"[[{judul}]]";
        }

        /// <summary>Melepas tanda kurung [[...]] untuk satu token menjadi teks biasa.</summary>
        public static string RemoveLinkToken(string? text, string rawToken)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(rawToken)) return text ?? "";
            string clean = rawToken.Trim();
            var parsed = ParseRawToken(clean);
            string pengganti = !string.IsNullOrWhiteSpace(parsed.CustomAlias) ? parsed.CustomAlias! : parsed.JudulCatatan;
            string pattern = @"\[\[\s*" + Regex.Escape(clean) + @"\s*\]\]";
            return Regex.Replace(text, pattern, _ => pengganti, RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Memperbarui teks catatan sumber ketika catatan tujuan (targetId) berganti judul:
        /// - Hanya menyentuh kemunculan yang benar-benar terikat ke targetId.
        /// - Mempertahankan alias kustom yang ditulis pengguna.
        /// </summary>
        public static string RenameMentionsForTargetId(
            string? text,
            IReadOnlyList<NoteMention> sourceMentions,
            int targetId,
            string newTitle,
            bool hasTitleCollisionWithOtherNotes)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(newTitle)) return text ?? "";
            string cleanNewTitle = newTitle.Trim();

            var matches = LinkPattern.Matches(text);
            if (matches.Count == 0) return text;

            var sb = new StringBuilder(text.Length + 32);
            int lastPos = 0;
            int order = 0;

            foreach (Match m in matches)
            {
                var parsed = ParseRawToken(m.Groups[1].Value);
                if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan))
                    continue;

                var bound = sourceMentions.FirstOrDefault(x => x.OccurrenceOrder == order);
                bool pointsToTarget = (bound != null && bound.TargetNoteId == targetId)
                                   || parsed.ExplicitTargetId == targetId;

                if (pointsToTarget)
                {
                    sb.Append(text, lastPos, m.Index - lastPos);
                    string? alias = bound?.CustomAlias ?? parsed.CustomAlias;
                    if (!string.IsNullOrWhiteSpace(alias))
                    {
                        // Pertahankan alias pengguna sambil menjaga ID tujuan tetap akurat
                        sb.Append($"[[#{targetId}|{alias.Trim()}]]");
                    }
                    else if (hasTitleCollisionWithOtherNotes || parsed.ExplicitTargetId.HasValue)
                    {
                        sb.Append($"[[{cleanNewTitle} #{targetId}]]");
                    }
                    else
                    {
                        sb.Append($"[[{cleanNewTitle}]]");
                    }
                    lastPos = m.Index + m.Length;
                }
                order++;
            }

            if (lastPos == 0) return text;
            sb.Append(text, lastPos, text.Length - lastPos);
            return sb.ToString();
        }

        /// <summary>
        /// Mengubah seluruh penyebutan masuk yang mengarah ke catatan yang dihapus (deletedTargetId)
        /// menjadi teks biasa tanpa [[...]], sehingga tidak pernah beralih ke catatan lain yang berjudul sama.
        /// </summary>
        public static string ConvertMentionsToPlainTextForDeletedTarget(
            string? text,
            IReadOnlyList<NoteMention> sourceMentions,
            int deletedTargetId)
        {
            if (string.IsNullOrEmpty(text)) return "";
            var matches = LinkPattern.Matches(text);
            if (matches.Count == 0) return text;

            var sb = new StringBuilder(text.Length);
            int lastPos = 0;
            int order = 0;

            foreach (Match m in matches)
            {
                var parsed = ParseRawToken(m.Groups[1].Value);
                if (string.IsNullOrWhiteSpace(parsed.RawToken) || string.IsNullOrWhiteSpace(parsed.JudulCatatan))
                    continue;

                var bound = sourceMentions.FirstOrDefault(x => x.OccurrenceOrder == order);
                bool pointsToDeleted = (bound != null && bound.TargetNoteId == deletedTargetId)
                                    || parsed.ExplicitTargetId == deletedTargetId;

                if (pointsToDeleted)
                {
                    sb.Append(text, lastPos, m.Index - lastPos);
                    string plain = !string.IsNullOrWhiteSpace(bound?.CustomAlias)
                        ? bound!.CustomAlias!
                        : (!string.IsNullOrWhiteSpace(parsed.CustomAlias) ? parsed.CustomAlias! : parsed.JudulCatatan);
                    sb.Append(plain);
                    lastPos = m.Index + m.Length;
                }
                order++;
            }

            if (lastPos == 0) return text;
            sb.Append(text, lastPos, text.Length - lastPos);
            return sb.ToString();
        }

        /// <summary>Kompatibilitas metode lama untuk pembaruan token berdasarkan judul.</summary>
        public static string RenameLinkToken(string? text, string judulLama, string judulBaru, string? judulBukuTarget = null)
        {
            if (string.IsNullOrEmpty(text) || string.IsNullOrWhiteSpace(judulLama) || string.IsNullOrWhiteSpace(judulBaru))
                return text ?? "";

            string lama = judulLama.Trim();
            string baru = judulBaru.Trim();
            string? bukuTarget = string.IsNullOrWhiteSpace(judulBukuTarget) ? null : judulBukuTarget.Trim();
            if (string.Equals(lama, baru, StringComparison.Ordinal)) return text;

            return LinkPattern.Replace(text, m =>
            {
                string raw = m.Groups[1].Value.Trim();
                int pipe = raw.IndexOf('|');
                if (pipe >= 0)
                {
                    string j = raw[..pipe].Trim();
                    string b = raw[(pipe + 1)..].Trim();
                    if (string.Equals(j, lama, StringComparison.OrdinalIgnoreCase) &&
                        (bukuTarget == null || string.Equals(b, bukuTarget, StringComparison.OrdinalIgnoreCase)))
                        return $"[[{baru} | {b}]]";
                }
                else if (string.Equals(raw, lama, StringComparison.OrdinalIgnoreCase))
                {
                    return $"[[{baru}]]";
                }
                return m.Value;
            });
        }
    }

    // ==================== 6. EVENT BUS OBSERVER GLOBAL ====================

    public static class AppEvents
    {
        public static event Action? DataChanged;
        public static void RaiseDataChanged() => DataChanged?.Invoke();
    }
}
