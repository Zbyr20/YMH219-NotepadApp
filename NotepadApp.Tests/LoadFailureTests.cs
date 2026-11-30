using System;
using System.IO;
using System.Text;
using NotepadApp.Models;
using NotepadApp.Storage;

namespace NotepadApp.Tests
{
    /// <summary>
    /// Açılışta notes.json okunamazsa (dosya başka bir program tarafından kilitli,
    /// izin yok, disk hatası) uygulama boş listeyle devam ediyor. Bu testler, o boş
    /// listenin daha sonra asıl dosyanın ÜZERİNE YAZILMADIĞINI doğrular.
    /// </summary>
    internal static class LoadFailureTests
    {
        [Test]
        public static void LoadThrows_ThenAdd_DoesNotOverwriteStore()
        {
            var store = new FakeStore();
            store.Stored.Add(Note.Create("eski not", "kaybolmamalı", ""));
            store.LoadError = new IOException("Dosya başka bir işlem tarafından kullanılıyor.");

            var repo = new NoteRepository(store);
            Assert.Throws<IOException>(() => repo.Load());

            repo.Add("yeni not", "", null, "");   // otomatik kayıt açık

            Assert.Equal(0, store.SaveCount, "yükleme başarısızken depoya yazılmamalı");
            Assert.True(repo.HasUnsavedChanges, "yeni not kaydedilmemiş sayılmalı");
            Assert.True(repo.SaveBlocked, "kayıt engelli olmalı");
        }

        [Test]
        public static void LoadThrows_ThenExplicitSave_ThrowsAndDoesNotOverwrite()
        {
            var store = new FakeStore();
            store.LoadError = new UnauthorizedAccessException("Erişim reddedildi.");

            var repo = new NoteRepository(store);
            Assert.Throws<UnauthorizedAccessException>(() => repo.Load());

            IOException ex = Assert.Throws<IOException>(() => repo.Save());
            Assert.True(ex.Message.Contains("Yedekle"), "mesaj kullanıcıya çıkış yolunu söylemeli");
            Assert.Equal(0, store.SaveCount, "depoya yazılmamalı");
        }

        [Test]
        public static void LoadThrows_ThenSuccessfulLoad_UnblocksSaving()
        {
            var store = new FakeStore();
            store.LoadError = new IOException("kilitli");
            var repo = new NoteRepository(store);
            Assert.Throws<IOException>(() => repo.Load());

            store.LoadError = null;
            repo.Load();
            repo.Add("a", "", null, "");

            Assert.True(!repo.SaveBlocked, "başarılı yüklemeden sonra engel kalkmalı");
            Assert.Equal(1, store.SaveCount, "kayıt yapılmalı");
        }

        [Test]
        public static void LoadThrows_BackupToAnotherFile_StillWorks()
        {
            using (var dir = new TempDir())
            {
                var store = new FakeStore { LoadError = new IOException("kilitli") };
                var repo = new NoteRepository(store);
                Assert.Throws<IOException>(() => repo.Load());
                repo.Add("kurtarılacak not", "", null, "");

                string backup = dir.File("yedek.json");
                repo.ExportAllTo(backup);

                Assert.Equal(1, new JsonNoteStore(backup).Load().Notes.Count, "yedek dosyasında yeni not olmalı");
            }
        }

        [Test]
        public static void LoadThrows_ImportFromBackup_UnblocksSaving()
        {
            using (var dir = new TempDir())
            {
                string backup = dir.File("yedek.json");
                new JsonNoteStore(backup).Save(new[] { Note.Create("yedekteki", "", "") });

                var store = new FakeStore { LoadError = new IOException("kilitli") };
                var repo = new NoteRepository(store);
                Assert.Throws<IOException>(() => repo.Load());

                // Kullanıcı bilerek "mevcut notların yerine yedeği koy" dedi.
                repo.ImportFrom(backup);

                Assert.True(!repo.SaveBlocked, "içe aktarma kullanıcının açık kararı: engel kalkmalı");
                Assert.Equal(1, store.SaveCount, "içe aktarılan notlar kaydedilmeli");
            }
        }

        /// <summary>
        /// Gerçek dosyayla uçtan uca: Windows'ta OneDrive/antivirüs notes.json'u kısa süre
        /// kilitlediğinde olanın aynısı. Kilit sonradan kalksa bile eski notlar ezilmemeli.
        /// </summary>
        [Test]
        public static void LockedFileAtStartup_LaterAutoSave_KeepsOriginalNotes()
        {
            using (var dir = new TempDir())
            {
                var store = new JsonNoteStore(dir.File("notes.json"));
                store.Save(new[] { Note.Create("eski 1", "", ""), Note.Create("eski 2", "", "") });

                var repo = new NoteRepository(store);
                using (new FileStream(store.FilePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    Assert.Throws<IOException>(() => repo.Load());
                }
                // Kilit kalktı; kullanıcı fark etmeden yeni not ekliyor (otomatik kayıt açık).
                repo.Add("yeni", "", null, "");

                LoadResult onDisk = store.Load();
                Assert.Equal(2, onDisk.Notes.Count, "diskteki eski notlar korunmalı");
                Assert.Equal("eski 1", onDisk.Notes[0].Title, "ilk not");
            }
        }
    }
}
