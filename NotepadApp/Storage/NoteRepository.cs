using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NotepadApp.Models;

namespace NotepadApp.Storage
{
    /// <summary>
    /// Notları bellekte List&lt;Note&gt; olarak tutan ve her değişiklikten sonra
    /// depolama katmanına (INoteStore) otomatik kaydeden sınıf.
    /// Form, dosya işlemleriyle doğrudan uğraşmaz; yalnızca bu sınıfı kullanır.
    /// </summary>
    public class NoteRepository
    {
        private readonly List<Note> _notes = new List<Note>();
        private readonly INoteStore _store;

        public NoteRepository(INoteStore store)
        {
            if (store == null) throw new ArgumentNullException("store");
            _store = store;
            AutoSave = true;
        }

        /// <summary>Açıksa her ekleme/düzenleme/silmeden sonra dosyaya yazılır.</summary>
        public bool AutoSave { get; set; }

        public DateTime? LastSavedAt { get; private set; }

        /// <summary>Otomatik kayıt kapalıyken diske yazılmamış değişiklik var mı?</summary>
        public bool HasUnsavedChanges { get; private set; }

        public int Count { get { return _notes.Count; } }

        public string StoragePath { get { return _store.FilePath; } }

        /// <summary>
        /// Kayıt dosyası açılışta okunamadıysa (kilitli, izin yok, disk hatası) true.
        /// Bu durumda bellekteki liste dosyadaki notları içermez; diske yazmak onları
        /// silmek demek olur. Bu yüzden başarılı bir Load/ImportFrom'a kadar kayıt yapılmaz.
        /// </summary>
        public bool SaveBlocked { get; private set; }

        /// <summary>Not listesi değiştiğinde tetiklenir.</summary>
        public event EventHandler NotesChanged;

        /// <summary>Dosyadan yükler. Dosya yoksa boş liste ile başlar.</summary>
        public LoadResult Load()
        {
            LoadResult result;
            try
            {
                result = _store.Load();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // Dosya var ama okunamadı: boş listeyle devam edilir, fakat bu liste
                // asıl dosyanın üzerine yazılmamalı (yoksa tüm eski notlar kaybolur).
                SaveBlocked = true;
                _notes.Clear();
                HasUnsavedChanges = false;
                OnChanged();
                throw;
            }

            SaveBlocked = false;
            _notes.Clear();
            _notes.AddRange(result.Notes);
            HasUnsavedChanges = false;
            OnChanged();
            return result;
        }

        public void Save()
        {
            if (SaveBlocked)
                throw new IOException(
                    "Notlar açılışta dosyadan okunamadığı için diske kayıt kapatıldı; aksi halde " +
                    _store.FilePath + " dosyasındaki eski notların üzerine yazılırdı.\n\n" +
                    "Yeni notlarınızı korumak için Dosya > Yedekle ile başka bir dosyaya kaydedin, " +
                    "sonra dosyayı kullanan programı (OneDrive, antivirüs...) kapatıp uygulamayı yeniden başlatın.");

            _store.Save(_notes);
            LastSavedAt = DateTime.Now;
            HasUnsavedChanges = false;
        }

        /// <summary>Notları farklı bir dosyadan içe aktarır (mevcutların yerine geçer).</summary>
        public LoadResult ImportFrom(string path)
        {
            LoadResult result = new JsonNoteStore(path).Load();
            if (result.Status == LoadStatus.Ok)
            {
                SaveBlocked = false;   // kullanıcı mevcut notların yerine bunları açıkça seçti
                _notes.Clear();
                _notes.AddRange(result.Notes);
                PersistIfNeeded();
                OnChanged();
            }
            return result;
        }

        /// <summary>Tüm notları başka bir JSON dosyasına yedekler.</summary>
        public void ExportAllTo(string path)
        {
            new JsonNoteStore(path).Save(_notes);
        }

        public Note Add(string title, string content, string richContent, string category)
        {
            ValidateTitle(title);
            Note note = Note.Create(title.Trim(), content, (category ?? "").Trim());
            note.RichContent = richContent;
            _notes.Add(note);
            PersistIfNeeded();
            OnChanged();
            return note;
        }

        public void Update(Note note, string title, string content, string richContent, string category)
        {
            if (note == null) throw new ArgumentNullException("note");
            if (!_notes.Contains(note)) throw new InvalidOperationException("Not bulunamadı (silinmiş olabilir).");
            ValidateTitle(title);

            note.Update(title.Trim(), content, richContent, (category ?? "").Trim());
            PersistIfNeeded();
            OnChanged();
        }

        public bool Delete(Note note)
        {
            if (note == null || !_notes.Remove(note)) return false;
            PersistIfNeeded();
            OnChanged();
            return true;
        }

        /// <summary>Arama metni ve kategoriye göre filtreler; en son düzenlenen en üstte.</summary>
        public List<Note> Search(string query, string category)
        {
            return _notes
                .Where(n => n.Matches(query))
                .Where(n => string.IsNullOrEmpty(category) ||
                            string.Equals(n.Category, category, StringComparison.CurrentCultureIgnoreCase))
                .OrderByDescending(n => n.ModifiedAt)
                .ToList();
        }

        public List<string> GetCategories()
        {
            return _notes
                .Select(n => n.Category)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }

        private static void ValidateTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Not başlığı boş olamaz.");
            if (title.Trim().Length > 100)
                throw new ArgumentException("Not başlığı en fazla 100 karakter olabilir.");
        }

        private void PersistIfNeeded()
        {
            if (AutoSave && !SaveBlocked) Save();
            else HasUnsavedChanges = true;
        }

        private void OnChanged()
        {
            EventHandler h = NotesChanged;
            if (h != null) h(this, EventArgs.Empty);
        }
    }
}
