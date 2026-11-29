using System;
using System.IO;
using System.Text;
using NotepadApp.Models;

namespace NotepadApp.Storage
{
    /// <summary>Bir notu düz metin (.txt) dosyasına aktarır.</summary>
    public static class TextExporter
    {
        public static void Export(Note note, string path)
        {
            if (note == null) throw new ArgumentNullException("note");
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Dosya yolu boş olamaz.");

            using (var writer = new StreamWriter(path, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(note.Title);
                writer.WriteLine(new string('=', Math.Max(3, Math.Min(note.Title.Length, 60))));
                if (!string.IsNullOrWhiteSpace(note.Category))
                    writer.WriteLine("Kategori   : " + note.Category);
                writer.WriteLine("Oluşturma  : " + note.CreatedAt.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine("Düzenleme  : " + note.ModifiedAt.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine();
                writer.Write(note.Content);
                writer.WriteLine();
            }
        }

        /// <summary>Başlıktan geçerli bir dosya adı üretir.</summary>
        public static string SuggestFileName(Note note)
        {
            string name = string.IsNullOrWhiteSpace(note.Title) ? "not" : note.Title.Trim();
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            if (name.Length > 60) name = name.Substring(0, 60);
            return name + ".txt";
        }
    }
}
