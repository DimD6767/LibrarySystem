using LibrarySystem.Controllers;
using LibrarySystem.Models;

namespace LibrarySystem.Forms
{
    /// <summary>Диалог выдачи книги читателю.</summary>
    public class LoanForm : Form
    {
        private readonly BookController _bookController;
        private readonly ReaderController _readerController;
        private ComboBox _bookBox, _readerBox;
        private NumericUpDown _days;

        public int BookId { get; private set; }
        public int ReaderId { get; private set; }
        public int Days { get; private set; }

        public LoanForm(BookController bookController, ReaderController readerController)
        {
            _bookController = bookController;
            _readerController = readerController;
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Выдача книги";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 200);
            Font = new Font("Segoe UI", 9f);

            Controls.Add(new Label { Text = "Книга:", Location = new Point(20, 25), AutoSize = true });
            _bookBox = new ComboBox { Location = new Point(120, 22), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var book in _bookController.Books.Where(b => b.IsAvailable))
                _bookBox.Items.Add(new Item(book.Id, $"{book.Title} — {book.Author}"));
            if (_bookBox.Items.Count > 0) _bookBox.SelectedIndex = 0;
            Controls.Add(_bookBox);

            Controls.Add(new Label { Text = "Читатель:", Location = new Point(20, 65), AutoSize = true });
            _readerBox = new ComboBox { Location = new Point(120, 62), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var reader in _readerController.Readers.Where(r => r.IsActive))
                _readerBox.Items.Add(new Item(reader.Id, reader.FullName));
            if (_readerBox.Items.Count > 0) _readerBox.SelectedIndex = 0;
            Controls.Add(_readerBox);

            Controls.Add(new Label { Text = "Срок (дней):", Location = new Point(20, 105), AutoSize = true });
            _days = new NumericUpDown { Location = new Point(120, 102), Width = 80, Minimum = 1, Maximum = 90, Value = 14 };
            Controls.Add(_days);

            var ok = new Button { Text = "Выдать", Location = new Point(230, 150), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(330, 150), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            if (_bookBox.SelectedItem is not Item book || _readerBox.SelectedItem is not Item reader)
            {
                MessageBox.Show("Выберите книгу и читателя.", "Выдача книги",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BookId = book.Id;
            ReaderId = reader.Id;
            Days = (int)_days.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private sealed class Item
        {
            public int Id { get; }
            private readonly string _text;
            public Item(int id, string text) { Id = id; _text = text; }
            public override string ToString() => _text;
        }
    }
}
