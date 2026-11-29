using System;

namespace NotepadApp.Models
{
    /// <summary>
    /// Tek bir not. JSON'a serileştirilen tüm alanlar public get/set özelliklerdir;
    /// System.Text.Json yalnızca bu tür özellikleri okur/yazar.
    /// </summary>
    public class Note
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        /// <summary>Düz metin içerik (arama ve .txt dışa aktarma için).</summary>
        public string Content { get; set; }
        /// <summary>Biçimlendirilmiş içerik (RichTextBox RTF'si). Boş olabilir.</summary>
        public string RichContent { get; set; }
        public string Category { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        /// <summary>Serileştirici için parametresiz yapıcı.</summary>
        public Note()
        {
            Title = "";
            Content = "";
            Category = "";
        }

        /// <summary>Yeni not oluşturur; kimlik ve tarihler otomatik atanır.</summary>
        public static Note Create(string title, string content, string category)
        {
            DateTime now = DateTime.Now;
            return new Note
            {
                Id = Guid.NewGuid(),
                Title = title ?? "",
                Content = content ?? "",
                Category = category ?? "",
                CreatedAt = now,
                ModifiedAt = now
            };
        }

        /// <summary>Not içeriğini günceller ve düzenleme tarihini yeniler.</summary>
        public void Update(string title, string content, string richContent, string category)
        {
            Title = title ?? "";
            Content = content ?? "";
            RichContent = richContent;
            Category = category ?? "";
            ModifiedAt = DateTime.Now;
        }

        /// <summary>Başlık, içerik veya kategoride arama (büyük/küçük harf duyarsız).</summary>
        public bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return true;
            return Contains(Title, query) || Contains(Content, query) || Contains(Category, query);
        }

        private static bool Contains(string text, string query)
        {
            return text != null && text.IndexOf(query.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        /// <summary>ListBox'ta görünen metin.</summary>
        public override string ToString()
        {
            string title = string.IsNullOrWhiteSpace(Title) ? "(başlıksız)" : Title;
            string cat = string.IsNullOrWhiteSpace(Category) ? "" : "  [" + Category + "]";
            return title + cat + "  —  " + ModifiedAt.ToString("dd.MM.yyyy HH:mm");
        }
    }
}
