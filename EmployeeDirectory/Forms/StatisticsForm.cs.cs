using EmployeeDirectory.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace EmployeeDirectory.Forms
{
    public partial class StatisticsForm : Form
    {
        private readonly StatisticsController statisticsController;
        private readonly EmployeeController employeeController;

        private Label summaryLabel;
        private DataGridView departmentGrid;
        private ListBox birthdaysListBox;

        public StatisticsForm(EmployeeController employeeController)
        {
            InitializeComponent();
            this.employeeController = employeeController ?? throw new ArgumentNullException(nameof(employeeController));
            statisticsController = new StatisticsController(employeeController);

            BuildInterface();
            LoadStatistics();
        }

        public StatisticsForm()
            : this(new EmployeeController())
        {
        }

        private void BuildInterface()
        {
            Text = "Статистика";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 520);

            var tabs = new TabControl { Dock = DockStyle.Fill };
            var summaryPage = new TabPage("Общая");
            var departmentsPage = new TabPage("По отделам");
            var birthdaysPage = new TabPage("Дни рождения");

            summaryLabel = new Label
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                Padding = new Padding(16),
                Font = new Font(Font.FontFamily, 11F),
                TextAlign = ContentAlignment.TopLeft
            };
            summaryPage.Controls.Add(summaryLabel);

            departmentGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            departmentsPage.Controls.Add(departmentGrid);

            birthdaysListBox = new ListBox { Dock = DockStyle.Fill, Font = new Font(Font.FontFamily, 10F) };
            birthdaysPage.Controls.Add(birthdaysListBox);

            tabs.TabPages.Add(summaryPage);
            tabs.TabPages.Add(departmentsPage);
            tabs.TabPages.Add(birthdaysPage);

            var closeButton = new Button
            {
                Text = "Закрыть",
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Bottom,
                Height = 36
            };

            Controls.Add(tabs);
            Controls.Add(closeButton);
            AcceptButton = closeButton;
            CancelButton = closeButton;
        }

        private void LoadStatistics()
        {
            if (employeeController.Departments == null)
            {
                summaryLabel.Text = "Нет данных для отображения.";
                departmentGrid.DataSource = null;
                birthdaysListBox.Items.Clear();
                return;
            }

            var statistics = statisticsController.Calculate();

            summaryLabel.Text =
                $"Всего сотрудников: {statistics.TotalEmployees}{Environment.NewLine}" +
                $"Активных: {statistics.ActiveEmployees}{Environment.NewLine}" +
                $"Неактивных: {statistics.InactiveEmployees}{Environment.NewLine}" +
                $"Средняя зарплата: {statistics.AverageSalary:N2}{Environment.NewLine}" +
                $"Фонд оплаты труда: {statistics.TotalSalary:N2}{Environment.NewLine}" +
                $"Средний возраст: {statistics.AverageAge:N1}{Environment.NewLine}" +
                $"Средний стаж активных сотрудников: {statistics.AverageExperience:N1}{Environment.NewLine}" +
                $"Мужчин: {statistics.MaleCount}{Environment.NewLine}" +
                $"Женщин: {statistics.FemaleCount}";

            departmentGrid.DataSource = new BindingList<StatisticsController.DepartmentStatistics>(
                statistics.ByDepartment ?? new List<StatisticsController.DepartmentStatistics>());

            birthdaysListBox.Items.Clear();
            var upcomingBirthdays = statisticsController.GetUpcomingBirthdays();
            if (!upcomingBirthdays.Any())
            {
                birthdaysListBox.Items.Add("В ближайшие 30 дней дней рождения нет.");
                return;
            }

            foreach (var employee in upcomingBirthdays)
            {
                birthdaysListBox.Items.Add($"{employee.BirthDate:dd.MM} - {employee.FullName}");
            }
        }
    }
}
