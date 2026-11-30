using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using NotepadApp.Models;
using NotepadApp.Storage;

namespace NotepadApp.Tests
{
    internal static class NoteTests
    {
        [Test]
        public static void Create_AssignsIdAndEqualDates()
        {
            Note n = Note.Create("Başlık", "içerik", "Ev");
            Assert.True(n.Id != Guid.Empty, "Id atanmalı");
            Assert.Equal(n.CreatedAt, n.ModifiedAt, "ilk tarihler");
        }

        [Test]
        public static void Matches_SearchesTitleContentAndCategory_CaseInsensitive()
        {
            Note n = Note.Create("Alışveriş", "süt, ekmek", "Ev");
            Assert.True(n.Matches("EKMEK"), "içerikte aramalı");
            Assert.True(n.Matches("  ev "), "kategoride aramalı (boşluklar kırpılır)");
            Assert.True(n.Matches(""), "boş arama her şeyle eşleşir");
            Assert.True(!n.Matches("okul"), "olmayan kelime eşleşmemeli");
        }
    }

    internal static class JsonNoteStoreTests
    {
        [Test]
        public static void Load_MissingFile_ReturnsFileNotFound()
        {
            using (var dir = new TempDir())
            {
                LoadResult r = new JsonNoteStore(dir.File("yok.json")).Load();
                Assert.Equal(LoadStatus.FileNotFound, r.Status, "durum");
                Assert.Equal(0, r.Notes.Count, "not sayısı");
            }
        }

        [Test]
        public static void SaveThenLoad_RoundTripsTurkishTextUnescaped()
        {
            using (var dir = new TempDir())
            {
                var store = new JsonNoteStore(dir.File("alt/klasor/notes.json"));
                Note n = Note.Create("Ağaç şişe ılık", "çğıöşü İ", "Okul");
                store.Save(new[] { n });

                string json = File.ReadAllText(store.FilePath, Encoding.UTF8);
                Assert.True(json.Contains("Ağaç şişe ılık"), "Türkçe karakterler kaçışsız yazılmalı");
                Assert.True(!json.Contains("\\u011F"), "\\u011F gibi kaçış olmamalı");

                LoadResult r = store.Load();
                Assert.Equal(LoadStatus.Ok, r.Status, "durum");
                Assert.Equal(n.Id, r.Notes[0].Id, "Id");
                Assert.Equal("çğıöşü İ", r.Notes[0].Content, "içerik");
            }
        }

        [Test]
        public static void Load_CorruptedJson_KeepsOriginalAndMakesBackup()
        {
            using (var dir = new TempDir())
            {
                string path = dir.File("notes.json");
                File.WriteAllText(path, "[ { \"Title\": ");
                LoadResult r = new JsonNoteStore(path).Load();

                Assert.Equal(LoadStatus.Corrupted, r.Status, "durum");
                Assert.True(File.Exists(path), "bozuk dosya silinmemeli");
                Assert.Equal(1, Directory.GetFiles(dir.Path, "notes.json.bozuk-*.bak").Length, "yedek sayısı");
            }
        }

        [Test]
        public static void Load_RepairsMissingFieldsAndNullEntries()
        {
            using (var dir = new TempDir())
            {
                string path = dir.File("notes.json");
                File.WriteAllText(path, "[ null, { \"Title\": \"elle\" } ]");
                LoadResult r = new JsonNoteStore(path).Load();

                Assert.Equal(1, r.Notes.Count, "null kayıt atılmalı");
                Note n = r.Notes[0];
                Assert.True(n.Id != Guid.Empty, "Id tamamlanmalı");
                Assert.Equal("", n.Content, "Content boş metin olmalı");
                Assert.True(n.CreatedAt != default(DateTime), "CreatedAt tamamlanmalı");
                Assert.True(n.ModifiedAt >= n.CreatedAt, "ModifiedAt >= CreatedAt");
            }
        }

        [Test]
        public static void Save_ReplacesExistingFile_AndLeavesNoTempFile()
        {
            using (var dir = new TempDir())
            {
                var store = new JsonNoteStore(dir.File("notes.json"));
                store.Save(new[] { Note.Create("bir", "", "") });
                store.Save(new[] { Note.Create("iki", "", ""), Note.Create("üç", "", "") });

                Assert.Equal(2, store.Load().Notes.Count, "son kayıt okunmalı");
                Assert.True(!File.Exists(store.FilePath + ".tmp"), ".tmp kalmamalı");
            }
        }
    }

    internal static class NoteRepositoryTests
    {
        [Test]
        public static void Add_TrimsAndAutoSaves()
        {
            var store = new FakeStore();
            var repo = new NoteRepository(store);
            repo.Load();
            Note n = repo.Add("  Başlık  ", "x", null, "  Ev ");

            Assert.Equal("Başlık", n.Title, "başlık kırpılmalı");
            Assert.Equal("Ev", n.Category, "kategori kırpılmalı");
            Assert.Equal(1, store.SaveCount, "otomatik kayıt");
            Assert.Equal(1, store.Stored.Count, "depodaki not");
        }

        [Test]
        public static void Add_RejectsEmptyOrTooLongTitle()
        {
            var repo = new NoteRepository(new FakeStore());
            repo.Load();
            Assert.Throws<ArgumentException>(() => repo.Add("   ", "x", null, ""));
            Assert.Throws<ArgumentException>(() => repo.Add(new string('a', 101), "x", null, ""));
            Assert.Equal(0, repo.Count, "geçersiz not eklenmemeli");
        }

        [Test]
        public static void AutoSaveOff_MarksUnsavedUntilSave()
        {
            var store = new FakeStore();
            var repo = new NoteRepository(store) { AutoSave = false };
            repo.Load();
            repo.Add("a", "", null, "");

            Assert.True(repo.HasUnsavedChanges, "kaydedilmemiş değişiklik olmalı");
            Assert.Equal(0, store.SaveCount, "otomatik kayıt kapalı");
            repo.Save();
            Assert.True(!repo.HasUnsavedChanges, "kayıttan sonra temiz");
            Assert.Equal(1, store.SaveCount, "elle kayıt");
        }

        [Test]
        public static void Update_DeletedNote_Throws()
        {
            var repo = new NoteRepository(new FakeStore());
            repo.Load();
            Note n = repo.Add("a", "", null, "");
            repo.Delete(n);
            Assert.Throws<InvalidOperationException>(() => repo.Update(n, "b", "", null, ""));
        }

        [Test]
        public static void Search_FiltersByCategoryAndSortsNewestFirst()
        {
            var store = new FakeStore();
            Note old = Note.Create("eski", "", "Ev");
            old.ModifiedAt = old.CreatedAt = new DateTime(2026, 1, 1);
            Note mid = Note.Create("orta", "", "Okul");
            mid.ModifiedAt = mid.CreatedAt = new DateTime(2026, 6, 1);
            Note yeni = Note.Create("yeni", "", "ev");
            yeni.ModifiedAt = yeni.CreatedAt = new DateTime(2026, 11, 1);
            store.Stored.AddRange(new[] { old, mid, yeni });

            var repo = new NoteRepository(store);
            repo.Load();
            List<Note> ev = repo.Search("", "Ev");

            Assert.Equal(2, ev.Count, "Ev kategorisi (büyük/küçük harf duyarsız)");
            Assert.Equal("yeni", ev[0].Title, "en yeni üstte");
            Assert.Equal(2, repo.GetCategories().Count, "Ev/ev tek kategori sayılmalı");
        }
    }

    internal static class TextExporterTests
    {
        [Test]
        public static void SuggestFileName_ReplacesInvalidCharsAndLimitsLength()
        {
            Note n = Note.Create("a/b" + new string('x', 100), "", "");
            string name = TextExporter.SuggestFileName(n);
            Assert.True(!name.Contains("/"), "geçersiz karakter kalmamalı");
            Assert.Equal(64, name.Length, "60 karakter + .txt");
        }

        [Test]
        public static void Export_WritesUtf8WithTitleAndContent()
        {
            using (var dir = new TempDir())
            {
                string path = dir.File("not.txt");
                TextExporter.Export(Note.Create("Şiir", "ılık rüzgâr", "Edebiyat"), path);
                string text = File.ReadAllText(path, Encoding.UTF8);
                Assert.True(text.StartsWith("Şiir"), "başlık ilk satırda");
                Assert.True(text.Contains("ılık rüzgâr"), "içerik");
                Assert.True(text.Contains("Kategori   : Edebiyat"), "kategori");
            }
        }
    }
}
