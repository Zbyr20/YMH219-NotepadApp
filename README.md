# YMH219 – Not Defteri Uygulaması (Dosya İşlemleri + Serileştirme)

Notları bilgisayarda **kalıcı** olarak saklayan Windows Forms not defteri. Notlar `List<Note>` koleksiyonunda tutulur, **System.Text.Json** ile bir JSON dosyasına serileştirilir ve uygulama açıldığında otomatik olarak geri yüklenir. Uygulama kapatılıp açılsa bile notlar korunur.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım |
|---|---|
| C# / .NET 8 | `net8.0-windows` |
| Windows Forms | ListBox, TextBox, ComboBox, RichTextBox, MenuStrip, StatusStrip |
| `System.Text.Json` | `List<Note>` ↔ JSON serileştirme (`JsonSerializer`) |
| `System.IO` | `File`, `StreamReader`, `StreamWriter`, `Directory`, `Path` |
| LINQ | Arama, kategori filtresi, sıralama |
| NuGet paketi | **Yok** (System.Text.Json .NET 8'in içinde gelir) |

## Kurulum ve Çalıştırma

1. Visual Studio 2022 + .NET 8 SDK.
2. `YMH219-NotepadApp.sln` dosyasını açıp **F5**.

Komut satırından: `dotnet run --project NotepadApp`

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notes.json`. **Dosya → Kayıt Klasörünü Aç** ile açabilirsiniz.

## Temel Özellikler

- **Not ekleme, listeleme, düzenleme ve silme** (başlık + içerik).
- Notlar **JSON dosyasına serileştirilir**, uygulama açılışında **otomatik geri yüklenir**.
- Her notun **oluşturma** ve **son düzenleme** tarihi tutulur ve gösterilir.
- Seçili notu **düz metin (.txt) olarak dışa aktarma** (`StreamWriter`, UTF-8).
- **Hata yönetimi:**
  - Kayıt dosyası yoksa (ilk çalıştırma) → boş not defteriyle başlanır, kullanıcı bilgilendirilir.
  - Dosya bozuksa (geçersiz JSON) → dosya **silinmez**, `notes.json.bozuk-<tarih>.bak` olarak yedeklenir ve uyarı gösterilir.
  - Eksik alanlı kayıtlar (ör. elle düzenlenmiş dosya) güvenli değerlerle tamamlanır.
  - Okuma/yazma izni yoksa ya da disk hatası olursa mesaj kutusuyla bildirilir; uygulama çökmez.
  - Kayıt dosyası açılışta **okunamazsa** (başka bir program kilitlemiş, izin yok) o oturumda diske kayıt **kapatılır**; böylece boş liste eski notların üzerine yazılmaz. Yeni notlar **Dosya → Yedekle** ile başka bir dosyaya kaydedilebilir.
  - Kayıt önce geçici dosyaya yazılır, sonra asıl dosyanın yerine konur; yazma yarıda kalırsa eski veriler bozulmaz.
- Boş başlık engellenir; kaydedilmemiş değişiklik varken başka nota geçerken veya çıkarken **"Kaydedilsin mi?"** diye sorulur.
- Durum çubuğunda son işlem, son kayıt saati ve dosya yolu gösterilir.

### Klavye kısayolları

| Kısayol | İşlev |
|---|---|
| `Ctrl+N` | Yeni not |
| `Ctrl+S` | Notu kaydet |
| `Ctrl+E` | .txt olarak dışa aktar |
| `Ctrl+Shift+S` | Tüm notları diske kaydet |
| `Ctrl+B` / `Ctrl+I` / `Ctrl+U` | Kalın / İtalik / Altı çizili |

### İsteğe bağlı geliştirmeler (yapıldı)

- ✅ **Başlık, içerik veya kategoriye göre arama** (yazdıkça filtreler).
- ✅ **Her işlemden sonra otomatik kaydetme** (Ayarlar menüsünden kapatılabilir).
- ✅ **Kategori desteği** ve kategoriye göre filtreleme.
- ✅ **RichTextBox ile basit biçimlendirme** (kalın, italik, altı çizili; RTF olarak saklanır).
- ➕ Tüm notları JSON olarak yedekleme / yedekten geri yükleme.

## Sınıf Yapısı

```
Models/
  Note                 → Id, Title, Content, RichContent, Category, CreatedAt, ModifiedAt
                          Create(), Update() (düzenleme tarihini yeniler), Matches() (arama)
Storage/
  INoteStore           → depolama arayüzü: Load(), Save()
  JsonNoteStore        → System.Text.Json ile JSON dosyası; StreamReader/StreamWriter; hata yönetimi
  LoadResult/LoadStatus→ yükleme sonucu: Ok / FileNotFound / Corrupted + kullanıcı mesajı
  NoteRepository       → List<Note> yönetimi: Add, Update, Delete, Search, GetCategories,
                          otomatik kayıt, NotesChanged olayı
  TextExporter         → notu .txt dosyasına yazar
MainForm               → arayüz; dosya işlemlerini bilmez, yalnızca NoteRepository'yi kullanır
```

**Örnek `notes.json`:**

```json
[
  {
    "Id": "6f1c2a0e-6b8e-4d2e-9a4b-1f0e5c3d7a21",
    "Title": "Alışveriş listesi",
    "Content": "süt, ekmek, yumurta",
    "RichContent": null,
    "Category": "Ev",
    "CreatedAt": "2026-11-29T20:08:51.81+03:00",
    "ModifiedAt": "2026-11-29T20:15:02.44+03:00"
  }
]
```

## Testler

`NotepadApp.Tests` NuGet paketi kullanmayan küçük bir konsol projesidir. `Note` ve `Storage/` sınıfları WinForms'a bağlı olmadığı için doğrudan bu projeye bağlanır (`<Compile Include … Link>`); testler Windows olmadan da çalışır:

```
dotnet run --project NotepadApp.Tests
```

Kapsanan konular: JSON gidiş-dönüş (Türkçe karakterler kaçışsız), bozuk dosyanın yedeklenmesi, eksik alanların onarılması, ekleme/güncelleme/silme ve doğrulama, arama/kategori/sıralama, .txt dışa aktarma ve **açılışta okunamayan dosyanın üzerine yazılmaması** (dosya kilitliyken uçtan uca test dahil).

## Ekran Görüntüleri

| Not listesi ve düzenleyici | Arama / kategori filtresi |
|---|---|
| ![Ana ekran](screenshots/ekran1.png) | ![Arama](screenshots/ekran2.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- Tüm notlar tek bir JSON dosyasında tutulur; çok sayıda (binlerce) büyük notta her kayıtta dosyanın tamamı yeniden yazılır.
- Biçimlendirme yalnızca kalın/italik/altı çizili ile sınırlıdır; .txt dışa aktarmada biçim kaybolur (düz metin).
- Aynı anda iki pencerede çalıştırılırsa son kaydeden kazanır (dosya kilitleme yok).

## Öğrenci

- **Ad Soyad:** Zübeyir Aslan
- **Öğrenci No:** 240541099
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
