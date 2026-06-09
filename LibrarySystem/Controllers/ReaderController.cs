using System.ComponentModel;
using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Controllers
{
    /// <summary>Контроллер читателей: CRUD-операции и уведомления представления.</summary>
    public class ReaderController
    {
        private readonly BindingList<Reader> _readers = new();
        private readonly DataService _dataService;
        private int _nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;

        public ReaderController(DataService dataService)
        {
            _dataService = dataService;
            LoadData();
        }

        public BindingList<Reader> Readers => _readers;

        private void LoadData()
        {
            var loaded = _dataService.LoadReaders();
            _readers.Clear();
            foreach (var reader in loaded) _readers.Add(reader);
            _nextId = _readers.Any() ? _readers.Max(r => r.Id) + 1 : 1;
        }

        public void AddReader(Reader reader)
        {
            reader.Id = _nextId++;
            reader.RegistrationDate = DateTime.Now;
            _readers.Add(reader);
            Save();
            OnStatusChanged($"Зарегистрирован читатель: {reader.FullName}");
            OnDataChanged();
        }

        public void UpdateReader(Reader reader)
        {
            var index = _readers.ToList().FindIndex(r => r.Id == reader.Id);
            if (index >= 0)
            {
                _readers[index] = reader;
                Save();
                OnStatusChanged($"Обновлён читатель: {reader.FullName}");
                OnDataChanged();
            }
        }

        public void DeleteReader(int id)
        {
            var reader = _readers.FirstOrDefault(r => r.Id == id);
            if (reader != null)
            {
                _readers.Remove(reader);
                Save();
                OnStatusChanged($"Удалён читатель: {reader.FullName}");
                OnDataChanged();
            }
        }

        public Reader GetById(int id) => _readers.FirstOrDefault(r => r.Id == id);

        public List<Reader> GetDebtors() => _readers.Where(r => r.TotalDebt > 0).ToList();

        public void ReplaceAll(IEnumerable<Reader> readers)
        {
            _readers.Clear();
            foreach (var reader in readers) _readers.Add(reader);
            _nextId = _readers.Any() ? _readers.Max(r => r.Id) + 1 : 1;
            Save();
            OnDataChanged();
        }

        private void Save() => _dataService.SaveReaders(_readers.ToList());

        protected virtual void OnDataChanged() => DataChanged?.Invoke(this, EventArgs.Empty);
        protected virtual void OnStatusChanged(string message) => StatusChanged?.Invoke(this, message);
    }
}
