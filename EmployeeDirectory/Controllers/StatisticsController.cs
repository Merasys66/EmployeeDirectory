using EmployeeDirectory.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.AxHost;

namespace EmployeeDirectory.Controllers
{
    public class StatisticsController
    {
        private EmployeeController employeeController;

        public StatisticsController(EmployeeController controller)
        {
            employeeController = controller;
        }

        public class DepartmentStatistics
        {
            public string DepartmentName { get; set; }
            public int EmployeeCount { get; set; }
            public decimal AverageSalary { get; set; }
            public decimal MinSalary { get; set; }
            public decimal MaxSalary { get; set; }
            public decimal TotalSalary { get; set; }
        }

        public class GeneralStatistics
        {
            public int TotalEmployees { get; set; }
            public int ActiveEmployees { get; set; }
            public int InactiveEmployees { get; set; }
            public decimal AverageSalary { get; set; }
            public decimal TotalSalary { get; set; }
            public double AverageAge { get; set; }
            public double AverageExperience { get; set; }
            public int MaleCount { get; set; }
            public int FemaleCount { get; set; }
            public List<DepartmentStatistics> ByDepartment { get; set; }
        }

        public GeneralStatistics Calculate()
        {
            var employees = employeeController.Employees;
            var stats = new GeneralStatistics();

            stats.TotalEmployees = employees.Count;

            stats.ActiveEmployees = employees.Count(e => e.IsActive);
            stats.InactiveEmployees = employees.Count(e => !e.IsActive);

            if (employees.Any())
            {
                var activeEmployees = employees.Where(e => e.IsActive).ToList();

                stats.AverageSalary = employees.Average(e => e.Salary);
                stats.TotalSalary = employees.Sum(e => e.Salary);
                stats.AverageAge = employees.Average(e => e.Age);
                stats.AverageExperience = activeEmployees.Any()
                    ? activeEmployees.Average(e => e.WorkExperience)
                    : 0;
                stats.MaleCount = employees.Count(e => e.Gender == Gender.Male);
                stats.FemaleCount = employees.Count(e => e.Gender == Gender.Female);

                stats.ByDepartment = employeeController.Departments
                .Select(d => new DepartmentStatistics
                {
                    DepartmentName = d.Name,
                    EmployeeCount = employees.Count(e => e.DepartmentId == d.Id && e.IsActive),
                    AverageSalary = employees.Where(e => e.DepartmentId == d.Id && e.IsActive).Select(e => e.Salary).DefaultIfEmpty(0).Average(),
                    MinSalary = employees.Where(e => e.DepartmentId == d.Id && e.IsActive).Select(e => e.Salary).DefaultIfEmpty(0).Min(),
                    MaxSalary = employees.Where(e => e.DepartmentId == d.Id && e.IsActive).Select(e => e.Salary).DefaultIfEmpty(0).Max(),
                    TotalSalary = employees.Where(e => e.DepartmentId == d.Id && e.IsActive).Sum(e => e.Salary)
                }).Where(d => d.EmployeeCount > 0).ToList();

            }

            return stats;

        }
        public Dictionary<string, int> GetBirthdayMonths()
        {
            return employeeController.Employees
                .Where(e => e.IsActive)
                .GroupBy(e => e.BirthDate.Month)
                .ToDictionary(g => System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat
                .GetMonthName(g.Key), g => g.Count());
        }
        public List<Employee> GetUpcomingBirthdays(int days = 30)
        {
            var today = DateTime.Today;
            var endDate = today.AddDays(days);

            return employeeController.Employees
            .Where(e => e.IsActive)
            .Where(e =>
            {
                var birthday = new DateTime(today.Year, e.BirthDate.Month, e.BirthDate.Day);
                if (birthday < today)
                    birthday = birthday.AddYears(1);
                return birthday <= endDate;
            })
            .OrderBy(e => new DateTime(today.Year, e.BirthDate.Month, e.BirthDate
           .Day))
            .ToList();

        }

    }
}
