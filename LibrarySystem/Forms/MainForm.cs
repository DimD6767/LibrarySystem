using LibrarySystem.Controllers;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Forms
{
    /// <summary>
    /// Главная форма приложения. Объединяет каталог книг, читателей и журнал выдач,
    /// связывает представление с контроллерами (паттерн «Наблюдатель»), обеспечивает
    /// автосохранение и отмену операций (паттерн «Снимок»).
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly DataService _dataService;
        private readonly BookController _bookController;
        private readonly ReaderController _readerController;
        private readonly LoanController _loanController;
        private readonly ExportService _exportService;
        private readonly UndoManager _undoManager;

        private TabControl _tabControl;
        private DataGridView _booksGrid, _readersGrid, _loansGrid;
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusLabel, _userLabel;
        private TextBox _searchBox;
        private ComboBox _genreFilter;
        private CheckBox _availableOnly;
        private ToolStripMenuItem _undoItem, _redoItem;

        private System.Windows.Forms.Timer _autoSaveTimer;
        private bool _isDirty;

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            _dataService = new DataService();
            _bookController = new BookController(_dataService);
            _readerController = new ReaderController(_dataService);
            _loanController = new LoanController(_dataService, _bookController, _readerController);
            _exportService = new ExportService(_bookController, _readerController, _loanController);

            var state = new LibraryState(_bookController, _readerController, _loanController);
            _undoManager = new UndoManager(state);

            SetupUi();
            SetupObservers();
            SetupAutoSave();
            UpdateUiForRole(currentUser.Role);
            UpdateUndoRedoState();
        }

        private void SetupUi()
        {
            Text = "Библиотечная система";
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9f);

            _tabControl = new TabControl { Dock = DockStyle.Fill };

            var booksTab = new TabPage("Книги");
            _booksGrid = CreateGrid();
            _booksGrid.DataSource = _bookController.Books;
            ConfigureBooksGrid();
            booksTab.Controls.Add(_booksGrid);

            var readersTab = new TabPage("Читатели");
            _readersGrid = CreateGrid();
            _readersGrid.DataSource = _readerController.Readers;
            ConfigureReadersGrid();
            readersTab.Controls.Add(_readersGrid);

            var loansTab = new TabPage("Выдача");
            _loansGrid = CreateGrid();
            _loansGrid.DataSource = _loanController.Loans;
            ConfigureLoansGrid();
            loansTab.Controls.Add(_loansGrid);

            _tabControl.TabPages.AddRange(new[] { booksTab, readersTab, loansTab });

            _statusStrip = new StatusStrip();
            _statusLabel = new ToolStripStatusLabel("Готов") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            _userLabel = new ToolStripStatusLabel();
            _statusStrip.Items.AddRange(new ToolStripItem[] { _statusLabel, _userLabel });

            // Порядок добавления важен для стыковки (docking): элемент с Dock=Fill
            // добавляется первым, иначе он перекрывает панель меню и инструментов,
            // скрывая полосу вкладок («Книги», «Читатели», «Выдача»).
            Controls.Add(_tabControl);
            Controls.Add(_statusStrip);
            BuildToolbar();
            BuildMenu();
        }

        private void BuildMenu()
        {
            var menu = new MenuStrip();

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Сохранить", null, (s, e) => SaveAll());
            fileMenu.DropDownItems.Add("Обновить", null, (s, e) => RefreshAll());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            var editMenu = new ToolStripMenuItem("Правка");
            _undoItem = new ToolStripMenuItem("Отменить", null, (s, e) => Undo()) { ShortcutKeys = Keys.Control | Keys.Z };
            _redoItem = new ToolStripMenuItem("Повторить", null, (s, e) => Redo()) { ShortcutKeys = Keys.Control | Keys.Y };
            editMenu.DropDownItems.Add(_undoItem);
            editMenu.DropDownItems.Add(_redoItem);

            var reportMenu = new ToolStripMenuItem("Отчёты");
            reportMenu.DropDownItems.Add("Сформировать отчёт...", null, (s, e) => OpenReports());
            reportMenu.DropDownItems.Add("Статистика по жанрам...", null, (s, e) => OpenStatistics());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => { using var f = new AboutForm(); f.ShowDialog(this); });

            menu.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, reportMenu, helpMenu });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void BuildToolbar()
        {
            var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };

            toolbar.Items.Add(new ToolStripButton("Добавить", null, (s, e) => AddCurrent()));
            toolbar.Items.Add(new ToolStripButton("Изменить", null, (s, e) => EditCurrent()));
            toolbar.Items.Add(new ToolStripButton("Удалить", null, (s, e) => DeleteCurrent()));
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripButton("Выдать книгу", null, (s, e) => IssueBook()));
            toolbar.Items.Add(new ToolStripButton("Принять возврат", null, (s, e) => ReturnBook()));
            toolbar.Items.Add(new ToolStripSeparator());

            toolbar.Items.Add(new ToolStripLabel("Поиск:"));
            var searchHost = new ToolStripControlHost(_searchBox = new TextBox { Width = 160 });
            toolbar.Items.Add(searchHost);

            _genreFilter = new ComboBox { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            _genreFilter.Items.Add("Все жанры");
            _genreFilter.Items.AddRange(Enum.GetNames(typeof(Genre)));
            _genreFilter.SelectedIndex = 0;
            toolbar.Items.Add(new ToolStripControlHost(_genreFilter));

            _availableOnly = new CheckBox { Text = "Только доступные", BackColor = Color.Transparent };
            toolbar.Items.Add(new ToolStripControlHost(_availableOnly));

            _searchBox.TextChanged += (s, e) => RefreshBooksView();
            _genreFilter.SelectedIndexChanged += (s, e) => RefreshBooksView();
            _availableOnly.CheckedChanged += (s, e) => RefreshBooksView();

            Controls.Add(toolbar);
        }

        private DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };

        private void ConfigureBooksGrid()
        {
            SetHeader(_booksGrid, "Id", "ID");
            SetHeader(_booksGrid, "Title", "Название");
            SetHeader(_booksGrid, "Author", "Автор");
            SetHeader(_booksGrid, "Year", "Год");
            SetHeader(_booksGrid, "Genre", "Жанр");
            SetHeader(_booksGrid, "AvailableCopies", "В наличии");
            SetHeader(_booksGrid, "TotalCopies", "Всего");
            SetHeader(_booksGrid, "Status", "Статус");
            HideColumns(_booksGrid, "Publisher", "Pages", "Description", "AddedDate", "IsAvailable");

            _booksGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null) return;
                if (_booksGrid.Columns[e.ColumnIndex].DataPropertyName == "Status" && e.Value is BookStatus status)
                {
                    e.CellStyle.ForeColor = status == BookStatus.Available ? Color.Green : Color.Red;
                    e.CellStyle.Font = new Font(_booksGrid.Font, FontStyle.Bold);
                }
            };
            _booksGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCurrent(); };
        }

        private void ConfigureReadersGrid()
        {
            SetHeader(_readersGrid, "Id", "ID");
            SetHeader(_readersGrid, "FullName", "ФИО");
            SetHeader(_readersGrid, "Phone", "Телефон");
            SetHeader(_readersGrid, "Email", "Email");
            SetHeader(_readersGrid, "TotalDebt", "Задолженность");
            SetHeader(_readersGrid, "IsActive", "Активен");
            HideColumns(_readersGrid, "FirstName", "LastName", "MiddleName", "BirthDate",
                "Address", "PassportNumber", "RegistrationDate", "Age");

            if (_readersGrid.Columns.Contains("TotalDebt"))
                _readersGrid.Columns["TotalDebt"].DefaultCellStyle.Format = "C2";

            _readersGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditCurrent(); };
        }

        private void ConfigureLoansGrid()
        {
            SetHeader(_loansGrid, "Id", "ID");
            SetHeader(_loansGrid, "BookTitle", "Книга");
            SetHeader(_loansGrid, "ReaderName", "Читатель");
            SetHeader(_loansGrid, "LoanDate", "Дата выдачи");
            SetHeader(_loansGrid, "DueDate", "Срок возврата");
            SetHeader(_loansGrid, "IsReturned", "Возвращена");
            SetHeader(_loansGrid, "Fine", "Штраф");
            HideColumns(_loansGrid, "BookId", "ReaderId", "ReturnDate", "Notes", "IsOverdue", "DaysOverdue");

            if (_loansGrid.Columns.Contains("LoanDate")) _loansGrid.Columns["LoanDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (_loansGrid.Columns.Contains("DueDate")) _loansGrid.Columns["DueDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            if (_loansGrid.Columns.Contains("Fine")) _loansGrid.Columns["Fine"].DefaultCellStyle.Format = "C2";

            _loansGrid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex < 0 || e.Value == null) return;
                if (_loansGrid.Columns[e.ColumnIndex].DataPropertyName == "DueDate" && e.Value is DateTime due && due < DateTime.Today)
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(_loansGrid.Font, FontStyle.Bold);
                }
            };
        }

        private static void SetHeader(DataGridView grid, string column, string header)
        {
            if (grid.Columns.Contains(column)) grid.Columns[column].HeaderText = header;
        }

        private static void HideColumns(DataGridView grid, params string[] columns)
        {
            foreach (var column in columns)
                if (grid.Columns.Contains(column)) grid.Columns[column].Visible = false;
        }

        // ----- Паттерн «Наблюдатель»: подписка представления на события контроллеров -----
        private void SetupObservers()
        {
            EventHandler markDirty = (s, e) => MarkDirty();
            EventHandler<string> updateStatus = (s, msg) => UpdateStatus(msg);

            _bookController.DataChanged += markDirty;
            _readerController.DataChanged += markDirty;
            _loanController.DataChanged += markDirty;

            _bookController.StatusChanged += updateStatus;
            _readerController.StatusChanged += updateStatus;
            _loanController.StatusChanged += updateStatus;
        }

        private void SetupAutoSave()
        {
            _autoSaveTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _autoSaveTimer.Tick += (s, e) => { if (_isDirty) SaveAll(); };
            _autoSaveTimer.Start();
        }

        private void UpdateUiForRole(UserRole role)
        {
            _userLabel.Text = $"Пользователь: {_currentUser.Login} ({role})";
        }

        private void MarkDirty()
        {
            _isDirty = true;
            RefreshGrids();
        }

        private void RefreshGrids()
        {
            _booksGrid.Refresh();
            _readersGrid.Refresh();
            _loansGrid.Refresh();
        }

        private void UpdateStatus(string message) => _statusLabel.Text = message;

        // ----- Операции CRUD (с сохранением состояния для отмены) -----
        private void AddCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    using (var form = new BookForm())
                        if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _bookController.AddBook(form.Book); UpdateUndoRedoState(); }
                    break;
                case 1:
                    using (var form = new ReaderForm())
                        if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _readerController.AddReader(form.Reader); UpdateUndoRedoState(); }
                    break;
                case 2:
                    IssueBook();
                    break;
            }
        }

        private void EditCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    if (_booksGrid.CurrentRow?.DataBoundItem is Book book)
                        using (var form = new BookForm(book))
                            if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _bookController.UpdateBook(form.Book); UpdateUndoRedoState(); }
                    break;
                case 1:
                    if (_readersGrid.CurrentRow?.DataBoundItem is Reader reader)
                        using (var form = new ReaderForm(reader))
                            if (form.ShowDialog(this) == DialogResult.OK) { _undoManager.SaveState(); _readerController.UpdateReader(form.Reader); UpdateUndoRedoState(); }
                    break;
            }
        }

        private void DeleteCurrent()
        {
            switch (_tabControl.SelectedIndex)
            {
                case 0:
                    if (_booksGrid.CurrentRow?.DataBoundItem is Book book && Confirm($"Удалить книгу «{book.Title}»?"))
                    { _undoManager.SaveState(); _bookController.DeleteBook(book.Id); UpdateUndoRedoState(); }
                    break;
                case 1:
                    if (_readersGrid.CurrentRow?.DataBoundItem is Reader reader && Confirm($"Удалить читателя «{reader.FullName}»?"))
                    { _undoManager.SaveState(); _readerController.DeleteReader(reader.Id); UpdateUndoRedoState(); }
                    break;
            }
        }

        private void IssueBook()
        {
            using var form = new LoanForm(_bookController, _readerController);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _undoManager.SaveState();
                _loanController.IssueBook(form.BookId, form.ReaderId, form.Days);
                UpdateUndoRedoState();
            }
        }

        private void ReturnBook()
        {
            if (_loansGrid.CurrentRow?.DataBoundItem is Loan loan)
            {
                if (loan.IsReturned) { MessageBox.Show("Книга уже возвращена.", "Возврат"); return; }
                _undoManager.SaveState();
                _loanController.ReturnBook(loan.Id);
                UpdateUndoRedoState();
            }
            else
            {
                _tabControl.SelectedIndex = 2;
                MessageBox.Show("Выберите запись о выдаче на вкладке «Выдача».", "Возврат");
            }
        }

        private void Undo()
        {
            if (_undoManager.Undo()) UpdateStatus("Операция отменена.");
            UpdateUndoRedoState();
        }

        private void Redo()
        {
            if (_undoManager.Redo()) UpdateStatus("Операция повторена.");
            UpdateUndoRedoState();
        }

        private void UpdateUndoRedoState()
        {
            _undoItem.Enabled = _undoManager.CanUndo;
            _redoItem.Enabled = _undoManager.CanRedo;
        }

        private void RefreshBooksView()
        {
            var genre = _genreFilter.SelectedIndex > 0 ? Enum.Parse<Genre>((string)_genreFilter.SelectedItem) : (Genre?)null;
            var hasFilter = !string.IsNullOrWhiteSpace(_searchBox.Text) || genre.HasValue || _availableOnly.Checked;

            if (!hasFilter)
            {
                _booksGrid.DataSource = _bookController.Books;
            }
            else
            {
                var results = _bookController.SearchBooks(_searchBox.Text, genre, _availableOnly.Checked);
                _booksGrid.DataSource = new System.ComponentModel.BindingList<Book>(results);
            }
            ConfigureBooksGrid();
            UpdateStatus($"Отображается книг: {_booksGrid.RowCount}");
        }

        private void OpenReports()
        {
            using var form = new ReportForm(_exportService);
            form.ShowDialog(this);
        }

        private void OpenStatistics()
        {
            using var form = new StatisticsForm(_bookController);
            form.ShowDialog(this);
        }

        private void SaveAll()
        {
            _dataService.SaveBooks(_bookController.Books.ToList());
            _dataService.SaveReaders(_readerController.Readers.ToList());
            _dataService.SaveLoans(_loanController.Loans.ToList());
            _isDirty = false;
            UpdateStatus($"Данные сохранены ({DateTime.Now:HH:mm:ss}).");
        }

        private void RefreshAll()
        {
            RefreshGrids();
            UpdateStatus("Данные обновлены.");
        }

        private static bool Confirm(string message)
            => MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isDirty) SaveAll();
            _autoSaveTimer?.Stop();
            base.OnFormClosing(e);
        }
    }
}
