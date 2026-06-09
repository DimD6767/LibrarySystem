using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Forms
{
    /// <summary>Диалог добавления и редактирования книги.</summary>
    public class BookForm : Form
    {
        private TextBox _title, _author, _isbn, _publisher, _description;
        private NumericUpDown _year, _pages, _total, _available;
        private ComboBox _genre;

        public Book Book { get; private set; }

        public BookForm(Book book = null)
        {
            Book = book?.Clone() ?? new Book
            {
                Year = DateTime.Today.Year,
                TotalCopies = 1,
                AvailableCopies = 1,
                Status = BookStatus.Available
            };
            BuildUi(book == null);
            LoadValues();
        }

        private void BuildUi(bool isNew)
        {
            Text = isNew ? "Добавление книги" : "Редактирование книги";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(460, 430);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            _title = AddField("Название:", ref y, out _);
            _author = AddField("Автор:", ref y, out _);
            _isbn = AddField("ISBN:", ref y, out _);
            _publisher = AddField("Издательство:", ref y, out _);

            AddLabel("Жанр:", y);
            _genre = new ComboBox { Location = new Point(150, y - 3), Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
            _genre.Items.AddRange(Enum.GetNames(typeof(Genre)));
            Controls.Add(_genre);
            y += 35;

            AddLabel("Год издания:", y);
            _year = new NumericUpDown { Location = new Point(150, y - 3), Width = 100, Minimum = 1, Maximum = DateTime.Today.Year + 1, Value = DateTime.Today.Year };
            Controls.Add(_year);
            y += 35;

            AddLabel("Страниц:", y);
            _pages = new NumericUpDown { Location = new Point(150, y - 3), Width = 100, Minimum = 0, Maximum = 100000 };
            Controls.Add(_pages);
            y += 35;

            AddLabel("Всего экз.:", y);
            _total = new NumericUpDown { Location = new Point(150, y - 3), Width = 100, Minimum = 0, Maximum = 1000, Value = 1 };
            Controls.Add(_total);

            AddLabel("Доступно:", y, 260);
            _available = new NumericUpDown { Location = new Point(360, y - 3), Width = 70, Minimum = 0, Maximum = 1000, Value = 1 };
            Controls.Add(_available);
            y += 35;

            AddLabel("Описание:", y);
            _description = new TextBox { Location = new Point(150, y - 3), Width = 280, Height = 60, Multiline = true };
            Controls.Add(_description);
            y += 75;

            var ok = new Button { Text = "Сохранить", Location = new Point(240, y), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(340, y), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private TextBox AddField(string caption, ref int y, out Label label)
        {
            label = AddLabel(caption, y);
            var box = new TextBox { Location = new Point(150, y - 3), Width = 280 };
            Controls.Add(box);
            y += 35;
            return box;
        }

        private Label AddLabel(string text, int y, int x = 20)
        {
            var label = new Label { Text = text, Location = new Point(x, y), AutoSize = true };
            Controls.Add(label);
            return label;
        }

        private void LoadValues()
        {
            _title.Text = Book.Title;
            _author.Text = Book.Author;
            _isbn.Text = Book.ISBN;
            _publisher.Text = Book.Publisher;
            _genre.SelectedItem = Book.Genre.ToString();
            if (_genre.SelectedIndex < 0) _genre.SelectedIndex = 0;
            _year.Value = Math.Clamp(Book.Year, (int)_year.Minimum, (int)_year.Maximum);
            _pages.Value = Math.Clamp(Book.Pages, 0, (int)_pages.Maximum);
            _total.Value = Math.Clamp(Book.TotalCopies, 0, (int)_total.Maximum);
            _available.Value = Math.Clamp(Book.AvailableCopies, 0, (int)_available.Maximum);
            _description.Text = Book.Description;
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            Book.Title = _title.Text.Trim();
            Book.Author = _author.Text.Trim();
            Book.ISBN = _isbn.Text.Trim();
            Book.Publisher = _publisher.Text.Trim();
            Book.Genre = Enum.Parse<Genre>((string)_genre.SelectedItem);
            Book.Year = (int)_year.Value;
            Book.Pages = (int)_pages.Value;
            Book.TotalCopies = (int)_total.Value;
            Book.AvailableCopies = (int)_available.Value;
            Book.Description = _description.Text.Trim();

            var errors = ValidationService.ValidateBook(Book);
            if (errors.Any())
            {
                MessageBox.Show(string.Join("\n", errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
