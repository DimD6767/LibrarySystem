# Библиотечная система (Library Management System)

Итоговый проект по производственной практике ПП.02.01, ПМ.02 «Осуществление
интеграции программных модулей». Настольное приложение для автоматизации
учёта книг, читателей и выдач в библиотеке.

## Технологии

- C# 12, .NET 9
- Windows Forms
- System.Text.Json (хранение данных в JSON)
- [QuestPDF](https://www.questpdf.com/) (экспорт отчётов в PDF)

## Архитектура

Приложение построено по схеме **Model–View–Controller (MVC)** с соблюдением
принципов SOLID:

- **Models** — модели предметной области: `Book`, `Reader`, `Loan`, `User`.
- **Controllers** — бизнес-логика и CRUD: `BookController`, `ReaderController`,
  `LoanController`, `AuthController`.
- **Services** — инфраструктурные сервисы: `DataService` (JSON),
  `ExportService`, `ReportFactory`, `BookFilterStrategy`, `UndoManager`,
  `ValidationService`, `AuthService`, `Logger`.
- **Forms** — представление: `LoginForm`, `MainForm`, `BookForm`, `ReaderForm`,
  `LoanForm`, `ReportForm`, `StatisticsForm`, `AboutForm`.

### Применённые паттерны проектирования

| Паттерн          | Где реализован                                   | Назначение                                   |
|------------------|--------------------------------------------------|----------------------------------------------|
| Наблюдатель      | события `DataChanged` / `StatusChanged`          | обновление UI при изменении данных           |
| Фабричный метод  | `ReportFactory` → `IReport` (PDF/Excel/CSV)      | создание генератора отчёта нужного формата   |
| Стратегия        | `IBookFilter` + `BookFilterContext`              | гибкая фильтрация каталога книг              |
| Снимок (Memento) | `LibraryMemento`, `LibraryState`, `UndoManager`  | отмена и повтор операций (Ctrl+Z / Ctrl+Y)   |

## Запуск

1. Открыть `LibrarySystem.sln` в Visual Studio 2022 (с рабочей нагрузкой
   «.NET Desktop Development») или выполнить `dotnet run` из каталога проекта.
2. При первом запуске автоматически создаются демонстрационные данные.
3. Окно входа — демо-доступ:
   - `admin` / `admin`
   - `librarian` / `123456`

## Возможности

- Каталог книг: добавление, редактирование, удаление, поиск и фильтрация по
  жанру и доступности.
- Читатели: регистрация, редактирование, учёт задолженности.
- Выдача и возврат книг с автоматическим расчётом штрафа за просрочку.
- Отчёты в форматах **PDF, Excel и CSV** (паттерн «Фабрика»).
- Статистика по жанрам (отрисовка средствами GDI+).
- Автосохранение каждые 30 секунд и сохранение при закрытии.
- Отмена и повтор операций.
