using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Storage
{
    /// <summary>Notların nereye/nasıl saklandığını soyutlayan arayüz.</summary>
    public interface INoteStore
    {
        string FilePath { get; }
        LoadResult Load();
        void Save(IEnumerable<Note> notes);
    }

    public enum LoadStatus
    {
        Ok,             // dosya okundu
        FileNotFound,   // ilk çalıştırma: dosya yok, boş listeyle başlanır
        Corrupted       // dosya bozuk: yedeklendi, boş listeyle başlanır
    }

    /// <summary>Yükleme sonucu: notlar + durum + kullanıcıya gösterilecek mesaj.</summary>
    public class LoadResult
    {
        public List<Note> Notes { get; private set; }
        public LoadStatus Status { get; private set; }
        public string Message { get; private set; }

        public LoadResult(List<Note> notes, LoadStatus status, string message)
        {
            Notes = notes ?? new List<Note>();
            Status = status;
            Message = message;
        }
    }

    /// <summary>
    /// Notları System.Text.Json ile tek bir JSON dosyasına serileştirir.
    /// Kayıt önce geçici dosyaya yazılır, sonra asıl dosyanın yerine konur;
    /// böylece yazma sırasında hata olursa eski veriler bozulmaz.
    /// </summary>
    public class JsonNoteStore : INoteStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,   // dosya insan tarafından okunabilir olsun
            // Türkçe karakterler \u011f gibi kaçış dizilerine çevrilmesin (ğ, ş, ı ... olduğu gibi yazılsın)
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string FilePath { get; private set; }

        public JsonNoteStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("Dosya yolu boş olamaz.");
            FilePath = filePath;
        }

        /// <summary>Varsayılan konum: %AppData%\YMH219-NotepadApp\notes.json</summary>
        public static JsonNoteStore CreateDefault()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-NotepadApp");
            return new JsonNoteStore(Path.Combine(folder, "notes.json"));
        }

        public LoadResult Load()
        {
            if (!File.Exists(FilePath))
                return new LoadResult(new List<Note>(), LoadStatus.FileNotFound,
                    "Kayıt dosyası bulunamadı, yeni bir not defteri oluşturuldu.");

            string json;
            using (var reader = new StreamReader(FilePath, Encoding.UTF8))
            {
                json = reader.ReadToEnd();
            }

            try
            {
                List<Note> notes = string.IsNullOrWhiteSpace(json)
                    ? new List<Note>()
                    : JsonSerializer.Deserialize<List<Note>>(json, Options);

                notes = notes ?? new List<Note>();
                notes.RemoveAll(n => n == null);
                foreach (Note n in notes) Repair(n);

                return new LoadResult(notes, LoadStatus.Ok, notes.Count + " not yüklendi.");
            }
            catch (JsonException ex)
            {
                // Bozuk dosyayı silmek yerine yedekle: kullanıcı verisini kaybetmesin.
                string backup = FilePath + ".bozuk-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bak";
                File.Copy(FilePath, backup, true);
                return new LoadResult(new List<Note>(), LoadStatus.Corrupted,
                    "Kayıt dosyası okunamadı (bozuk JSON). Dosya şuraya yedeklendi:\n" + backup +
                    "\n\nAyrıntı: " + ex.Message);
            }
        }

        public void Save(IEnumerable<Note> notes)
        {
            string folder = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

            string json = JsonSerializer.Serialize(new List<Note>(notes), Options);
            string temp = FilePath + ".tmp";

            using (var writer = new StreamWriter(temp, false, new UTF8Encoding(false)))
            {
                writer.Write(json);
            }

            if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
            else File.Move(temp, FilePath);
        }

        /// <summary>Elle düzenlenmiş/eksik alanlı kayıtları güvenli değerlerle tamamlar.</summary>
        private static void Repair(Note n)
        {
            if (n.Id == Guid.Empty) n.Id = Guid.NewGuid();
            if (n.Title == null) n.Title = "";
            if (n.Content == null) n.Content = "";
            if (n.Category == null) n.Category = "";
            if (n.CreatedAt == default(DateTime)) n.CreatedAt = DateTime.Now;
            if (n.ModifiedAt < n.CreatedAt) n.ModifiedAt = n.CreatedAt;
        }
    }
}
