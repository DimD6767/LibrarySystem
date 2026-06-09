using LibrarySystem.Models;
using LibrarySystem.Services;

namespace LibrarySystem.Forms
{
    /// <summary>Диалог добавления и редактирования читателя.</summary>
    public class ReaderForm : Form
    {
        private TextBox _lastName, _firstName, _middleName, _phone, _email, _address, _passport;
        private DateTimePicker _birthDate;
        private CheckBox _isActive;

        public Reader Reader { get; private set; }

        public ReaderForm(Reader reader = null)
        {
            Reader = reader?.Clone() ?? new Reader { BirthDate = new DateTime(2000, 1, 1), IsActive = true };
            BuildUi(reader == null);
            LoadValues();
        }

        private void BuildUi(bool isNew)
        {
            Text = isNew ? "Регистрация читателя" : "Редактирование читателя";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(440, 400);
            Font = new Font("Segoe UI", 9f);

            int y = 20;
            _lastName = AddField("Фамилия:", ref y);
            _firstName = AddField("Имя:", ref y);
            _middleName = AddField("Отчество:", ref y);

            AddLabel("Дата рождения:", y);
            _birthDate = new DateTimePicker { Location = new Point(150, y - 3), Width = 260, Format = DateTimePickerFormat.Short };
            Controls.Add(_birthDate);
            y += 35;

            _phone = AddField("Телефон:", ref y);
            _email = AddField("Email:", ref y);
            _address = AddField("Адрес:", ref y);
            _passport = AddField("Паспорт:", ref y);

            _isActive = new CheckBox { Text = "Активен", Location = new Point(150, y), AutoSize = true, Checked = true };
            Controls.Add(_isActive);
            y += 40;

            var ok = new Button { Text = "Сохранить", Location = new Point(220, y), Width = 90 };
            ok.Click += Ok_Click;
            var cancel = new Button { Text = "Отмена", Location = new Point(320, y), Width = 90, DialogResult = DialogResult.Cancel };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { ok, cancel });
        }

        private TextBox AddField(string caption, ref int y)
        {
            AddLabel(caption, y);
            var box = new TextBox { Location = new Point(150, y - 3), Width = 260 };
            Controls.Add(box);
            y += 35;
            return box;
        }

        private void AddLabel(string text, int y)
            => Controls.Add(new Label { Text = text, Location = new Point(20, y), AutoSize = true });

        private void LoadValues()
        {
            _lastName.Text = Reader.LastName;
            _firstName.Text = Reader.FirstName;
            _middleName.Text = Reader.MiddleName;
            _birthDate.Value = Reader.BirthDate == default ? new DateTime(2000, 1, 1) : Reader.BirthDate;
            _phone.Text = Reader.Phone;
            _email.Text = Reader.Email;
            _address.Text = Reader.Address;
            _passport.Text = Reader.PassportNumber;
            _isActive.Checked = Reader.IsActive;
        }

        private void Ok_Click(object sender, EventArgs e)
        {
            Reader.LastName = _lastName.Text.Trim();
            Reader.FirstName = _firstName.Text.Trim();
            Reader.MiddleName = _middleName.Text.Trim();
            Reader.BirthDate = _birthDate.Value;
            Reader.Phone = _phone.Text.Trim();
            Reader.Email = _email.Text.Trim();
            Reader.Address = _address.Text.Trim();
            Reader.PassportNumber = _passport.Text.Trim();
            Reader.IsActive = _isActive.Checked;

            var errors = ValidationService.ValidateReader(Reader);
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
