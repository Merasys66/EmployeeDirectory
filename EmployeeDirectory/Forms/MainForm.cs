using EmployeeDirectory.Controllers;
using EmployeeDirectory.models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DataGenerator = EmployeeDirectory.Services.ValidationServices.DataGenerator;

namespace EmployeeDirectory.Forms
{
    public partial class MainForm : Form
    {
        private readonly EmployeeController employeeController;
        private readonly FileController fileController;
        private readonly BindingSource employeeBindingSource;

        private DataGridView employeesGrid;
        private TextBox searchTextBox;
        private ComboBox departmentFilterComboBox;
        private ComboBox statusFilterComboBox;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        public MainForm()
        {
            InitializeComponent();

            employeeController = new EmployeeController();
            fileController = new FileController(employeeController);
            employeeBindingSource = new BindingSource();

            BuildInterface();
            WireEvents();
            LoadInitialData();
            ApplyFilters();
        }

        private void BuildInterface()
        {
            Text = "Справочник сотрудников";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 560);

            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Открыть JSON...", null, async (s, e) => await LoadJson());
            fileMenu.DropDownItems.Add("Сохранить JSON...", null, async (s, e) => await SaveJson());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Импорт CSV...", null, async (s, e) => await ImportCsv());
            fileMenu.DropDownItems.Add("Экспорт CSV...", null, async (s, e) => await ExportCsv());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Выход", null, (s, e) => Close());

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => new AboutForm().ShowDialog(this));

            menuStrip.Items.Add(fileMenu);
            menuStrip.Items.Add(helpMenu);
            MainMenuStrip = menuStrip;

            var toolStrip = new ToolStrip();
            toolStrip.Items.Add("Добавить", null, (s, e) => AddEmployee());
            toolStrip.Items.Add("Редактировать", null, (s, e) => EditSelectedEmployee());
            toolStrip.Items.Add("Удалить", null, (s, e) => DeleteSelectedEmployee());
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add("Статистика", null, (s, e) => ShowStatistics());
            toolStrip.Items.Add("Обновить", null, (s, e) => ApplyFilters());

            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(8),
                WrapContents = false
            };

            searchTextBox = new TextBox { Width = 260 };
            searchTextBox.TextChanged += (s, e) => ApplyFilters();

            departmentFilterComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 220
            };
            departmentFilterComboBox.SelectedIndexChanged += (s, e) => ApplyFilters();

            statusFilterComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 140
            };
            statusFilterComboBox.Items.AddRange(new object[] { "Все", "Активные", "Неактивные" });
            statusFilterComboBox.SelectedIndex = 0;
            statusFilterComboBox.SelectedIndexChanged += (s, e) => ApplyFilters();

            filterPanel.Controls.Add(new Label { Text = "Поиск:", AutoSize = true, Padding = new Padding(0, 6, 0, 0) });
            filterPanel.Controls.Add(searchTextBox);
            filterPanel.Controls.Add(new Label { Text = "Отдел:", AutoSize = true, Padding = new Padding(12, 6, 0, 0) });
            filterPanel.Controls.Add(departmentFilterComboBox);
            filterPanel.Controls.Add(new Label { Text = "Статус:", AutoSize = true, Padding = new Padding(12, 6, 0, 0) });
            filterPanel.Controls.Add(statusFilterComboBox);

            employeesGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            employeesGrid.CellDoubleClick += (s, e) => EditSelectedEmployee();

            AddGridColumn("Id", "ID", 50);
            AddGridColumn("FullName", "ФИО", 220);
            AddGridColumn("DepartmentName", "Отдел", 150);
            AddGridColumn("PositionName", "Должность", 170);
            AddGridColumn("Phone", "Телефон", 120);
            AddGridColumn("Email", "Email", 160);
            AddGridColumn("Salary", "Зарплата", 100, "N2");
            AddGridColumn("IsActive", "Активен", 70);

            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Готово");
            statusStrip.Items.Add(statusLabel);

            Controls.Add(employeesGrid);
            Controls.Add(filterPanel);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip);
            Controls.Add(statusStrip);
        }

        private void WireEvents()
        {
            employeeController.DataChanged += (s, e) => ApplyFilters();
            employeeController.StatusChanged += (s, message) => SetStatus(message);
            fileController.OperationCompleted += (s, message) => SetStatus(message);
            fileController.OperationError += (s, message) => ShowError(message);
        }

        private void LoadInitialData()
        {
            var departments = DataGenerator.GenerateDepartments();
            var positions = DataGenerator.GenerateEmployees(departments);
            var employees = DataGenerator.GenerateEmployees(25, departments, positions);

            employeeController.InitializeData(departments, positions);
            employeeController.LoadEmployees(employees);
            RefreshDepartmentFilter();
        }

        private void RefreshDepartmentFilter()
        {
            var selectedId = (departmentFilterComboBox.SelectedItem as DepartmentFilterItem)?.Id ?? 0;
            departmentFilterComboBox.Items.Clear();
            departmentFilterComboBox.Items.Add(new DepartmentFilterItem(0, "Все отделы"));

            foreach (var department in employeeController.Departments.OrderBy(d => d.Name))
            {
                departmentFilterComboBox.Items.Add(new DepartmentFilterItem(department.Id, department.Name));
            }

            departmentFilterComboBox.SelectedItem = departmentFilterComboBox.Items
                .Cast<DepartmentFilterItem>()
                .FirstOrDefault(item => item.Id == selectedId)
                ?? departmentFilterComboBox.Items[0];
        }

        private void ApplyFilters()
        {
            if (employeeController.Departments == null)
                return;

            int? departmentId = null;
            if (departmentFilterComboBox.SelectedItem is DepartmentFilterItem selectedDepartment && selectedDepartment.Id > 0)
                departmentId = selectedDepartment.Id;

            bool? isActive = null;
            if (statusFilterComboBox.SelectedIndex == 1)
                isActive = true;
            else if (statusFilterComboBox.SelectedIndex == 2)
                isActive = false;

            var rows = employeeController
                .FilterEmployees(searchTextBox.Text, departmentId, isActive)
                .Select(e => new EmployeeGridRow(e, employeeController.GetDepartmentName(e.DepartmentId), employeeController.GetPositionName(e.PositionId)))
                .ToList();

            employeeBindingSource.DataSource = new BindingList<EmployeeGridRow>(rows);
            employeesGrid.DataSource = employeeBindingSource;
            SetStatus($"Показано сотрудников: {rows.Count}");
        }

        private void AddGridColumn(string propertyName, string headerText, int width, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                DataPropertyName = propertyName,
                HeaderText = headerText,
                MinimumWidth = width,
                FillWeight = width
            };

            if (!string.IsNullOrEmpty(format))
                column.DefaultCellStyle.Format = format;

            employeesGrid.Columns.Add(column);
        }

        private Employee GetSelectedEmployee()
        {
            return (employeeBindingSource.Current as EmployeeGridRow)?.Employee;
        }

        private void AddEmployee()
        {
            using (var form = new EmployeeForm(employeeController))
            {
                form.ShowDialog(this);
            }
        }

        private void EditSelectedEmployee()
        {
            var employee = GetSelectedEmployee();
            if (employee == null)
                return;

            using (var form = new EmployeeForm(employeeController, employee))
            {
                form.ShowDialog(this);
            }
        }

        private void DeleteSelectedEmployee()
        {
            var employee = GetSelectedEmployee();
            if (employee == null)
                return;

            var result = MessageBox.Show(
                $"Удалить сотрудника {employee.FullName}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                employeeController.DeleteEmployee(employee.Id);
        }

        private void ShowStatistics()
        {
            using (var form = new StatisticsForm(employeeController))
            {
                form.ShowDialog(this);
            }
        }

        private async System.Threading.Tasks.Task LoadJson()
        {
            using (var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && await fileController.LoadFromJson(dialog.FileName))
                    RefreshDepartmentFilter();
            }
        }

        private async System.Threading.Tasks.Task SaveJson()
        {
            using (var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*", DefaultExt = "json" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    await fileController.SaveToJson(dialog.FileName);
            }
        }

        private async System.Threading.Tasks.Task ImportCsv()
        {
            using (var dialog = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    await fileController.ImportFromCsv(dialog.FileName);
            }
        }

        private async System.Threading.Tasks.Task ExportCsv()
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*", DefaultExt = "csv" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    await fileController.ExportToCsv(dialog.FileName);
            }
        }

        private void SetStatus(string message)
        {
            if (statusLabel != null)
                statusLabel.Text = message;
        }

        private void ShowError(string message)
        {
            SetStatus(message);
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private sealed class DepartmentFilterItem
        {
            public DepartmentFilterItem(int id, string name)
            {
                Id = id;
                Name = name;
            }

            public int Id { get; }
            public string Name { get; }

            public override string ToString() => Name;
        }

        private sealed class EmployeeGridRow
        {
            public EmployeeGridRow(Employee employee, string departmentName, string positionName)
            {
                Employee = employee;
                DepartmentName = departmentName;
                PositionName = positionName;
            }

            public Employee Employee { get; }
            public int Id => Employee.Id;
            public string FullName => Employee.FullName;
            public string DepartmentName { get; }
            public string PositionName { get; }
            public string Phone => Employee.Phone;
            public string Email => Employee.Email;
            public decimal Salary => Employee.Salary;
            public bool IsActive => Employee.IsActive;
        }
    }
}
