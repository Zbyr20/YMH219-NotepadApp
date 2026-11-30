using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using NotepadApp.Models;
using NotepadApp.Storage;

namespace NotepadApp.Tests
{
    /// <summary>
    /// NuGet'siz mini test çalıştırıcı: [Test] işaretli her statik metodu çalıştırır.
    /// Çıkış kodu: hepsi geçerse 0, en az biri düşerse 1.
    /// </summary>
    internal static class Program
    {
        private static int Main()
        {
            int passed = 0, failed = 0;
            foreach (MethodInfo m in typeof(Program).Assembly.GetTypes().SelectTests())
            {
                try
                {
                    m.Invoke(null, null);
                    passed++;
                    Console.WriteLine("  PASS  " + m.DeclaringType.Name + "." + m.Name);
                }
                catch (TargetInvocationException ex)
                {
                    failed++;
                    Console.WriteLine("  FAIL  " + m.DeclaringType.Name + "." + m.Name);
                    Console.WriteLine("        " + ex.InnerException.GetType().Name + ": " + ex.InnerException.Message);
                }
            }
            Console.WriteLine();
            Console.WriteLine(passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }

        private static IEnumerable<MethodInfo> SelectTests(this Type[] types)
        {
            foreach (Type t in types)
                foreach (MethodInfo m in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
                    if (m.GetCustomAttribute<TestAttribute>() != null) yield return m;
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class TestAttribute : Attribute { }

    internal static class Assert
    {
        public static void True(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        public static void Equal<T>(T expected, T actual, string what)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception(what + ": beklenen <" + expected + ">, gelen <" + actual + ">");
        }

        public static TException Throws<TException>(Action action) where TException : Exception
        {
            try { action(); }
            catch (TException ex) { return ex; }
            catch (Exception ex) { throw new Exception("Beklenen " + typeof(TException).Name + ", gelen " + ex.GetType().Name + ": " + ex.Message); }
            throw new Exception("Beklenen " + typeof(TException).Name + " fırlatılmadı.");
        }
    }

    /// <summary>Her test için ayrı, test bitince silinen geçici klasör.</summary>
    internal sealed class TempDir : IDisposable
    {
        public string Path { get; private set; }

        public TempDir()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "notepad-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string File(string name) { return System.IO.Path.Combine(Path, name); }

        public void Dispose()
        {
            try { Directory.Delete(Path, true); } catch (IOException) { }
        }
    }

    /// <summary>Yüklemede hata fırlatabilen, kayıtları sayan sahte depo.</summary>
    internal sealed class FakeStore : INoteStore
    {
        public Exception LoadError;
        public List<Note> Stored = new List<Note>();
        public int SaveCount;

        public string FilePath { get { return "sahte.json"; } }

        public LoadResult Load()
        {
            if (LoadError != null) throw LoadError;
            return new LoadResult(new List<Note>(Stored), LoadStatus.Ok, Stored.Count + " not yüklendi.");
        }

        public void Save(IEnumerable<Note> notes)
        {
            SaveCount++;
            Stored = new List<Note>(notes);
        }
    }
}
