using EmployeeDirectory.Controllers;
using EmployeeDirectory.models;
using EmployeeDirectory.Services;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeDirectory.Forms
{
    public partial class EmployeeForm : Form
    {
        private readonly EmployeeController controller;
        private readonly Employee employee;
        private readonly ValidationService validator;
        private readonly bool isEditMode;

        private TextBox lastNameTextBox;
        private TextBox firstNameTextBox;
        private TextBox middleNameTextBox;
        private DateTimePicker birthDatePicker;
        private ComboBox genderComboBox;
        private ComboBox departmentComboBox;
        private ComboBox positionComboBox;
        private TextBox phoneTextBox;
        private TextBox emailTextBox;
        private DateTimePicker hireDatePicker;
        private CheckBox activeCheckBox;
        private DateTimePicker fireDatePicker;
        private NumericUpDown salaryNumeric;
        private ComboBox statusComboBox;
        private TextBox addressTextBox;
        private TextBox notesTextBox;

        public EmployeeForm(EmployeeController controller, Employee employee = null)
        {
            InitializeComponent();

            this.controller = controller ?? throw new ArgumentNullException(nameof(controller));
            this.employee = employee ?? CreateDefaultEmployee();
            isEditMode = employee != null;
            validator = new ValidationService();

            SetupForm();
            LoadData();
        }

        private Employee CreateDefaultEmployee()
        {
            var department = controller.Departments?.FirstOrDefault();
            var position = controller.Positions?.FirstOrDefault(p => department == null || p.DepartmentId == department.Id);

            return new Employee
            {
                BirthDate = DateTime.Today.AddYears(-25),
                HireDate = DateTime.Today,
                IsActive = true,
                Gender = Gender.Male,
                Status = EmploymentStatus.Active,
                DepartmentId = department?.Id ?? 0,
                PositionId = position?.Id ?? 0,
                Salary = position?.MinSalary ?? 30000
            };
        }

        private void SetupForm()
        {
            Text = isEditMode ? "Редактирование сотрудника" : "Добавление сотрудника";
            ClientSize = new Size(560, 640);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                AutoSize = true,
                Padding = new Padding(12)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            lastNameTextBox = new TextBox();
            firstNameTextBox = new TextBox();
            middleNameTextBox = new TextBox();
            birthDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short };
            genderComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            departmentComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            positionComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            phoneTextBox = new TextBox();
            emailTextBox = new TextBox();
            hireDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short };
            activeCheckBox = new CheckBox { Text = "Работает", AutoSize = true };
            fireDatePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true };
            salaryNumeric = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 10000000,
                DecimalPlaces = 2,
                Increment = 1000,
                ThousandsSeparator = true
            };
            statusComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            addressTextBox = new TextBox();
            notesTextBox = new TextBox { Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };

            genderComboBox.DataSource = Enum.GetValues(typeof(Gender));
            statusComboBox.DataSource = Enum.GetValues(typeof(EmploymentStatus));

            departmentComboBox.SelectedIndexChanged += (s, e) => RefreshPositions();
            activeCheckBox.CheckedChanged += (s, e) => UpdateFireDateState();

            AddRow(layout, "Фамилия:", lastNameTextBox);
            AddRow(layout, "Имя:", firstNameTextBox);
            AddRow(layout, "Отчество:", middleNameTextBox);
            AddRow(layout, "Дата рождения:", birthDatePicker);
            AddRow(layout, "Пол:", genderComboBox);
            AddRow(layout, "Отдел:", departmentComboBox);
            AddRow(layout, "Должность:", positionComboBox);
            AddRow(layout, "Телефон:", phoneTextBox);
            AddRow(layout, "Email:", emailTextBox);
            AddRow(layout, "Дата приема:", hireDatePicker);
            AddRow(layout, "Активен:", activeCheckBox);
            AddRow(layout, "Дата увольнения:", fireDatePicker);
            AddRow(layout, "Зарплата:", salaryNumeric);
            AddRow(layout, "Статус:", statusComboBox);
            AddRow(layout, "Адрес:", addressTextBox);
            AddRow(layout, "Заметки:", notesTextBox);

            var okButton = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Width = 90,
                Height = 32
            };
            var cancelButton = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Width = 90,
                Height = 32
            };

            okButton.Click += OkButton_Click;

            var buttonPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(10)
            };
            buttonPanel.Controls.Add(cancelButton);
            buttonPanel.Controls.Add(okButton);

            panel.Controls.Add(layout);
            Controls.Add(panel);
            Controls.Add(buttonPanel);

            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        private void AddRow(TableLayoutPanel layout, string labelText, Control editor)
        {
            var row = layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var label = new Label
            {
                Text = labelText,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 7, 8, 7)
            };

            editor.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            editor.Margin = new Padding(0, 4, 0, 4);
            editor.Width = 350;

            layout.Controls.Add(label, 0, row);
            layout.Controls.Add(editor, 1, row);
        }

        private void LoadData()
        {
            LoadDepartments();

            lastNameTextBox.Text = employee.LastName;
            firstNameTextBox.Text = employee.FirstName;
            middleNameTextBox.Text = employee.MiddleName;
            birthDatePicker.Value = NormalizeDate(employee.BirthDate, DateTime.Today.AddYears(-25));
            genderComboBox.SelectedItem = employee.Gender;
            SelectDepartment(employee.DepartmentId);
            RefreshPositions();
            SelectPosition(employee.PositionId);
            phoneTextBox.Text = employee.Phone;
            emailTextBox.Text = employee.Email;
            hireDatePicker.Value = NormalizeDate(employee.HireDate, DateTime.Today);
            statusComboBox.SelectedItem = employee.Status;
            activeCheckBox.Checked = employee.IsActive;
            fireDatePicker.Value = NormalizeDate(employee.FireDate ?? DateTime.Today, DateTime.Today);
            fireDatePicker.Checked = employee.FireDate.HasValue;
            salaryNumeric.Value = ClampSalary(employee.Salary);
            addressTextBox.Text = employee.Address;
            notesTextBox.Text = employee.Notes;

            UpdateFireDateState();
        }

        private void LoadDepartments()
        {
            departmentComboBox.Items.Clear();

            foreach (var department in controller.Departments ?? Enumerable.Empty<Department>())
            {
                departmentComboBox.Items.Add(new DepartmentItem(department));
            }

            if (departmentComboBox.Items.Count > 0 && departmentComboBox.SelectedIndex < 0)
                departmentComboBox.SelectedIndex = 0;
        }

        private void RefreshPositions()
        {
            var selectedDepartmentId = (departmentComboBox.SelectedItem as DepartmentItem)?.Department.Id ?? 0;
            var selectedPositionId = (positionComboBox.SelectedItem as PositionItem)?.Position.Id ?? employee.PositionId;

            positionComboBox.Items.Clear();

            foreach (var position in (controller.Positions ?? Enumerable.Empty<Position>())
                .Where(p => selectedDepartmentId == 0 || p.DepartmentId == selectedDepartmentId))
            {
                positionComboBox.Items.Add(new PositionItem(position));
            }

            SelectPosition(selectedPositionId);

            if (positionComboBox.SelectedIndex < 0 && positionComboBox.Items.Count > 0)
                positionComboBox.SelectedIndex = 0;
        }

        private void SelectDepartment(int departmentId)
        {
            foreach (DepartmentItem item in departmentComboBox.Items)
            {
                if (item.Department.Id == departmentId)
                {
                    departmentComboBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void SelectPosition(int positionId)
        {
            foreach (PositionItem item in positionComboBox.Items)
            {
                if (item.Position.Id == positionId)
                {
                    positionComboBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void UpdateFireDateState()
        {
            fireDatePicker.Enabled = !activeCheckBox.Checked;
            if (activeCheckBox.Checked)
                fireDatePicker.Checked = false;

            if (statusComboBox.SelectedItem == null)
                return;

            if (activeCheckBox.Checked && (EmploymentStatus)statusComboBox.SelectedItem == EmploymentStatus.Fired)
                statusComboBox.SelectedItem = EmploymentStatus.Active;
            else if (!activeCheckBox.Checked)
                statusComboBox.SelectedItem = EmploymentStatus.Fired;
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            var updatedEmployee = GetEmployeeFromForm();
            var validation = validator.ValidateEmployee(updatedEmployee);

            if (!validation.IsValid)
            {
                MessageBox.Show(string.Join(Environment.NewLine, validation.Errors), "Ошибки валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None;
                return;
            }

            if (validation.Warnings.Any())
            {
                var result = MessageBox.Show(
                    string.Join(Environment.NewLine, validation.Warnings) + Environment.NewLine + Environment.NewLine + "Продолжить?",
                    "Предупреждения",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    DialogResult = DialogResult.None;
                    return;
                }
            }

            if (isEditMode)
                controller.UpdateEmployee(employee.Id, updatedEmployee);
            else
                controller.AddEmployee(updatedEmployee);
        }

        private Employee GetEmployeeFromForm()
        {
            var selectedDepartment = departmentComboBox.SelectedItem as DepartmentItem;
            var selectedPosition = positionComboBox.SelectedItem as PositionItem;

            return new Employee
            {
                Id = employee.Id,
                LastName = lastNameTextBox.Text.Trim(),
                FirstName = firstNameTextBox.Text.Trim(),
                MiddleName = middleNameTextBox.Text.Trim(),
                BirthDate = birthDatePicker.Value.Date,
                Gender = (Gender)genderComboBox.SelectedItem,
                DepartmentId = selectedDepartment?.Department.Id ?? 0,
                PositionId = selectedPosition?.Position.Id ?? 0,
                Phone = phoneTextBox.Text.Trim(),
                Email = emailTextBox.Text.Trim(),
                HireDate = hireDatePicker.Value.Date,
                FireDate = activeCheckBox.Checked ? (DateTime?)null : fireDatePicker.Value.Date,
                Salary = salaryNumeric.Value,
                IsActive = activeCheckBox.Checked,
                Address = addressTextBox.Text.Trim(),
                Notes = notesTextBox.Text.Trim(),
                PhotoPath = employee.PhotoPath,
                Status = (EmploymentStatus)statusComboBox.SelectedItem
            };
        }

        private DateTime NormalizeDate(DateTime value, DateTime fallback)
        {
            if (value < birthDatePicker.MinDate || value > birthDatePicker.MaxDate)
                return fallback;

            return value;
        }

        private decimal ClampSalary(decimal value)
        {
            if (value < salaryNumeric.Minimum)
                return salaryNumeric.Minimum;
            if (value > salaryNumeric.Maximum)
                return salaryNumeric.Maximum;

            return value;
        }

        private sealed class DepartmentItem
        {
            public DepartmentItem(Department department)
            {
                Department = department;
            }

            public Department Department { get; }

            public override string ToString()
            {
                return Department.Name;
            }
        }

        private sealed class PositionItem
        {
            public PositionItem(Position position)
            {
                Position = position;
            }

            public Position Position { get; }

            public override string ToString()
            {
                return Position.Name;
            }
        }
    }
}
