using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using NotepadApp.Models;
using NotepadApp.Storage;

namespace NotepadApp
{
    public partial class MainForm : Form
    {
        private const string AllCategories = "(Tüm kategoriler)";

        private readonly NoteRepository _repo = new NoteRepository(JsonNoteStore.CreateDefault());

        private Note _current;          // düzenleyicide açık not; null = yeni (henüz kaydedilmemiş) not
        private bool _dirty;            // düzenleyicide kaydedilmemiş değişiklik var mı?
        private bool _loadingEditor;    // düzenleyiciyi kod doldururken TextChanged'i yok say
        private bool _suppressSelection;

        public MainForm()
        {
            InitializeComponent();
            _repo.NotesChanged += (s, e) => RefreshList();
        }

        // ============================================================ açılış / kapanış

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadResult result = _repo.Load();
                if (result.Status == LoadStatus.Corrupted)
                    MessageBox.Show(result.Message, "Kayıt Dosyası Bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetStatus(result.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar yüklenemedi:\n" + ex.Message +
                    "\n\nEski notlarınızın üzerine yazılmaması için bu oturumda diske kayıt kapatıldı. " +
                    "Yeni not eklerseniz Dosya > Yedekle ile başka bir dosyaya kaydedebilirsiniz.",
                    "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("Notlar yüklenemedi: diske kayıt kapalı (eski notları korumak için).");
            }

            lblFile.Text = "Dosya: " + _repo.StoragePath;
            mnuAutoSave.Checked = _repo.AutoSave;

            if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
            else StartNewNote();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscardEditorChanges()) { e.Cancel = true; return; }

            if (_repo.HasUnsavedChanges)
            {
                DialogResult r = MessageBox.Show("Diske kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                    "Çıkış", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (r == DialogResult.Cancel) { e.Cancel = true; return; }
                if (r == DialogResult.Yes && !TrySaveToDisk()) e.Cancel = true;
            }
        }

        // ============================================================ liste

        private void RefreshList()
        {
            Guid? selectedId = _current != null ? _current.Id : (Guid?)null;
            string category = cmbFilter.SelectedItem as string;
            if (category == AllCategories) category = null;

            List<Note> notes = _repo.Search(txtSearch.Text, category);

            _suppressSelection = true;
            lstNotes.BeginUpdate();
            lstNotes.Items.Clear();
            foreach (Note n in notes) lstNotes.Items.Add(n);
            if (selectedId.HasValue)
            {
                for (int i = 0; i < lstNotes.Items.Count; i++)
                    if (((Note)lstNotes.Items[i]).Id == selectedId.Value) { lstNotes.SelectedIndex = i; break; }
            }
            lstNotes.EndUpdate();
            _suppressSelection = false;

            lblCount.Text = notes.Count == _repo.Count
                ? _repo.Count + " not"
                : notes.Count + " / " + _repo.Count + " not gösteriliyor";

            RefreshCategories();
            UpdateButtons();
        }

        private void RefreshCategories()
        {
            List<string> categories = _repo.GetCategories();

            // Filtre kutusu
            string selectedFilter = cmbFilter.SelectedItem as string;
            cmbFilter.SelectedIndexChanged -= CmbFilter_SelectedIndexChanged;
            cmbFilter.Items.Clear();
            cmbFilter.Items.Add(AllCategories);
            foreach (string c in categories) cmbFilter.Items.Add(c);
            int idx = selectedFilter != null ? cmbFilter.Items.IndexOf(selectedFilter) : 0;
            cmbFilter.SelectedIndex = idx >= 0 ? idx : 0;
            cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;

            // Düzenleyicideki kategori kutusu (yazılabilir; mevcut metni koru)
            string text = cmbCategory.Text;
            bool wasLoading = _loadingEditor;
            _loadingEditor = true;
            cmbCategory.Items.Clear();
            foreach (string c in categories) cmbCategory.Items.Add(c);
            cmbCategory.Text = text;
            _loadingEditor = wasLoading;
        }

        private void LstNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressSelection) return;
            var note = lstNotes.SelectedItem as Note;
            if (note == null || note == _current) return;

            if (!ConfirmDiscardEditorChanges())
            {
                // Kullanıcı vazgeçti: seçimi eski nota geri al
                _suppressSelection = true;
                lstNotes.SelectedItem = _current;
                if (_current == null) lstNotes.ClearSelected();
                _suppressSelection = false;
                return;
            }
            ShowNote(note);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void CmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshList();
        }

        // ============================================================ düzenleyici

        private void ShowNote(Note note)
        {
            _loadingEditor = true;
            _current = note;
            txtTitle.Text = note.Title;
            cmbCategory.Text = note.Category;

            if (!string.IsNullOrEmpty(note.RichContent))
            {
                try { rtbContent.Rtf = note.RichContent; }
                catch (ArgumentException) { rtbContent.Text = note.Content; }   // RTF bozuksa düz metin
            }
            else
            {
                rtbContent.Text = note.Content;
            }

            lblDates.Text = "Oluşturma: " + note.CreatedAt.ToString("dd.MM.yyyy HH:mm") +
                            "     Son düzenleme: " + note.ModifiedAt.ToString("dd.MM.yyyy HH:mm");
            _loadingEditor = false;
            SetDirty(false);
        }

        private void StartNewNote()
        {
            _loadingEditor = true;
            _current = null;
            _suppressSelection = true;
            lstNotes.ClearSelected();
            _suppressSelection = false;
            txtTitle.Clear();
            cmbCategory.Text = "";
            rtbContent.Clear();
            lblDates.Text = "Yeni not (henüz kaydedilmedi)";
            _loadingEditor = false;
            SetDirty(false);
            txtTitle.Focus();
        }

        private void Editor_Changed(object sender, EventArgs e)
        {
            if (!_loadingEditor) SetDirty(true);
        }

        private void SetDirty(bool dirty)
        {
            _dirty = dirty;
            string name = _current != null ? _current.Title : "Yeni not";
            Text = "YMH219 Not Defteri - " + name + (dirty ? " *" : "");
            lblDirty.Text = dirty ? "● Kaydedilmemiş değişiklik" : "";
            UpdateButtons();
        }

        /// <summary>
        /// Düzenleyicide kaydedilmemiş değişiklik varsa kullanıcıya sorar.
        /// Devam edilebilirse true, kullanıcı vazgeçtiyse false döner.
        /// </summary>
        private bool ConfirmDiscardEditorChanges()
        {
            if (!_dirty) return true;

            DialogResult r = MessageBox.Show("Bu notta kaydedilmemiş değişiklikler var. Kaydedilsin mi?",
                "Kaydedilmemiş Değişiklik", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (r == DialogResult.Cancel) return false;
            if (r == DialogResult.Yes) return SaveCurrent();
            SetDirty(false);
            return true;
        }

        // ============================================================ komutlar

        private void BtnNew_Click(object sender, EventArgs e)
        {
            if (ConfirmDiscardEditorChanges()) StartNewNote();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveCurrent();
        }

        /// <summary>Düzenleyicideki notu ekler veya günceller. Başarılıysa true.</summary>
        private bool SaveCurrent()
        {
            try
            {
                string rtf = HasFormatting() ? rtbContent.Rtf : null;
                if (_current == null)
                {
                    _current = _repo.Add(txtTitle.Text, rtbContent.Text, rtf, cmbCategory.Text);
                    SetStatus("Not eklendi: " + _current.Title);
                }
                else
                {
                    _repo.Update(_current, txtTitle.Text, rtbContent.Text, rtf, cmbCategory.Text);
                    SetStatus("Not güncellendi: " + _current.Title);
                }

                ShowNote(_current);
                RefreshList();
                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTitle.Focus();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Not dosyaya kaydedilemedi:\n" + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_current == null) { StartNewNote(); return; }

            if (MessageBox.Show("'" + _current.Title + "' notu kalıcı olarak silinsin mi?", "Notu Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                string title = _current.Title;
                _dirty = false;
                _repo.Delete(_current);
                _current = null;
                SetStatus("Not silindi: " + title);

                if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
                else StartNewNote();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Silme işlemi dosyaya yazılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRevert_Click(object sender, EventArgs e)
        {
            if (_current != null) ShowNote(_current);
            else StartNewNote();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (_dirty || _current == null)
            {
                if (MessageBox.Show("Dışa aktarmadan önce not kaydedilmeli. Şimdi kaydedilsin mi?", "Dışa Aktar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (!SaveCurrent()) return;
            }

            exportDialog.FileName = TextExporter.SuggestFileName(_current);
            if (exportDialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                TextExporter.Export(_current, exportDialog.FileName);
                SetStatus("Dışa aktarıldı: " + exportDialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MnuSaveToDisk_Click(object sender, EventArgs e)
        {
            if (_dirty && !SaveCurrent()) return;
            if (TrySaveToDisk()) SetStatus("Tüm notlar diske kaydedildi.");
        }

        private bool TrySaveToDisk()
        {
            try
            {
                _repo.Save();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Notlar kaydedilemedi:\n" + ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void MnuBackup_Click(object sender, EventArgs e)
        {
            backupSaveDialog.FileName = "notlar-yedek-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".json";
            if (backupSaveDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                _repo.ExportAllTo(backupSaveDialog.FileName);
                SetStatus(_repo.Count + " not yedeklendi: " + backupSaveDialog.FileName);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Yedek alınamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MnuRestore_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscardEditorChanges()) return;
            if (backupOpenDialog.ShowDialog(this) != DialogResult.OK) return;

            if (MessageBox.Show("Mevcut notların yerini yedekteki notlar alacak. Devam edilsin mi?", "Yedekten Yükle",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                LoadResult result = _repo.ImportFrom(backupOpenDialog.FileName);
                if (result.Status != LoadStatus.Ok)
                {
                    MessageBox.Show(result.Message, "Yedek Okunamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _current = null;
                SetStatus(result.Message);
                if (lstNotes.Items.Count > 0) lstNotes.SelectedIndex = 0;
                else StartNewNote();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Yedek dosyası açılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MnuOpenFolder_Click(object sender, EventArgs e)
        {
            string folder = Path.GetDirectoryName(_repo.StoragePath);
            Directory.CreateDirectory(folder);
            Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true });
        }

        private void MnuAutoSave_Click(object sender, EventArgs e)
        {
            _repo.AutoSave = mnuAutoSave.Checked;
            SetStatus(_repo.AutoSave ? "Otomatik kaydetme açık." : "Otomatik kaydetme kapalı: diske yazmak için Ctrl+Shift+S.");
            if (_repo.AutoSave && _repo.HasUnsavedChanges) TrySaveToDisk();
        }

        private void MnuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ============================================================ biçimlendirme

        private void BtnBold_Click(object sender, EventArgs e) { ToggleStyle(FontStyle.Bold); }
        private void BtnItalic_Click(object sender, EventArgs e) { ToggleStyle(FontStyle.Italic); }
        private void BtnUnderline_Click(object sender, EventArgs e) { ToggleStyle(FontStyle.Underline); }

        private void ToggleStyle(FontStyle style)
        {
            Font font = rtbContent.SelectionFont ?? rtbContent.Font;
            FontStyle newStyle = font.Style ^ style;   // XOR: varsa kaldır, yoksa ekle
            rtbContent.SelectionFont = new Font(font, newStyle);
            rtbContent.Focus();
            SetDirty(true);
        }

        /// <summary>İçerikte kalın/italik/altı çizili metin var mı? Yoksa RTF saklamaya gerek yok.</summary>
        private bool HasFormatting()
        {
            string rtf = rtbContent.Rtf ?? "";
            return rtf.Contains("\\b") || rtf.Contains("\\i") || rtf.Contains("\\ul");
        }

        // ============================================================ yardımcılar

        private void UpdateButtons()
        {
            bool hasNote = _current != null;
            btnDelete.Enabled = hasNote;
            mnuDelete.Enabled = hasNote;
            btnRevert.Enabled = _dirty;
            btnSave.Font = new Font(btnSave.Font, _dirty ? FontStyle.Bold : FontStyle.Regular);
        }

        private void SetStatus(string text)
        {
            string saved = _repo.LastSavedAt.HasValue ? "  (son kayıt " + _repo.LastSavedAt.Value.ToString("HH:mm:ss") + ")" : "";
            lblStatus.Text = text + saved;
        }
    }
}
