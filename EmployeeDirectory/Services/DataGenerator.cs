using EmployeeDirectory.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeDirectory.models;

namespace EmployeeDirectory.Services
{
    public class ValidationServices
    {
        public class DataGenerator
        {
            private static Random random = new Random();

            public static List<Department> GenerateDepartments()
            {
                return new List<Department>
                {
                    new Department { Id = 1, Name = "ИТ", Description = "Информационные технологии", Location = "2 этаж", Phone = "101"},
                    new Department { Id = 2, Name = "Бухгалтер", Description = "Финансовый учет", Location = "1 этаж", Phone = "102"},
                    new Department { Id = 3, Name = "HR", Description = "Управление персоналом", Location = "3 этаж", Phone = "103"},
                    new Department { Id = 4, Name = "Продажи", Description = "Отдел продаж", Location = "2 этаж", Phone = "104"},
                    new Department { Id = 5, Name = "Маркетинг", Description = "Реклама и маркетинг", Location = "3 этаж", Phone = "105" },
                    new Department { Id = 6, Name = "Производство", Description = "Производственный отдел", Location = "1 этаж", Phone = "106" },
                    new Department { Id = 7, Name = "Логистика", Description = "Доставка и склад", Location = "Цокольный этаж", Phone = "107"},
                    new Department { Id = 8, Name = "Администрация", Description = "Руководство", Location = "3 этаж", Phone = "100"}


                };


            }

            public static List<Position> GenerateEmployees(List<Department> departments)
            {
                var positions = new List<Position>();
                int id = 1;

                foreach (var dept in departments)
                {
                    positions.AddRange(new[]
                    {
                        new Position { Id = id++, Name = "Руководитель отдела", DepartmentId = dept.Id, MinSalary = 80000, MaxSalary = 150000},
                        new Position { Id = id++, Name = "Заместитель отдела", DepartmentId = dept.Id, MinSalary = 60000, MaxSalary = 100000 },
                        new Position { Id = id++, Name = "Специалист", DepartmentId = dept.Id, MinSalary = 40000, MaxSalary = 70000 },
                        new Position { Id = id++, Name = "Младший специалист", DepartmentId = dept.Id, MinSalary = 25000, MaxSalary = 45000 }

                    });
                }
                return positions;
            }

            public static List<Employee> GenerateEmployees(int count, List<Department> departments, List<Position> positions)
            {
                var employees = new List<Employee>();
                var firstNames = new[] { "Иван", "Петр", "Сидор", "Алексей", "Дмитрий", "Анна", "Мария", "Елена", "Ольга", "Наталья" };
                var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Кузнецов", "Попов", "Смирнов", "Козлов", "Морозов", "Волков", "Новиков" };
                var middleNames = new[] { "Иванович", "Петрович", "Сергеевич", "Алексеевич", "Дмитриевич", "Андреевич", "Павлович", "Михайлович" };


                for (int i = 1; i <= count; i++)
                {
                    var dept = departments[random.Next(departments.Count)];
                    var pos = positions.Where(p => p.DepartmentId == dept.Id).ToList()[random.Next(4)];



                    var employee = new Employee
                    {
                        Id = i,
                        LastName = lastNames[random.Next(lastNames.Length)],
                        FirstName = firstNames[random.Next(firstNames.Length)],
                        MiddleName = random.Next(3) == 0 ? "" : middleNames[random.Next(middleNames.Length)],
                        BirthDate = DateTime.Today.AddYears(-random.Next(18, 65)).AddDays(-random.Next(0, 365)),
                        Gender = random.Next(2) == 0 ? Gender.Male : Gender.Female,
                        DepartmentId = dept.Id,
                        PositionId = pos.Id,
                        Phone = $"+7 ({random.Next(900, 999)}) {random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}",
                        Email = $"user{i}@company.ru",
                        HireDate = DateTime.Today.AddYears(-random.Next(0, 10)).AddDays(-random.Next(0, 365)),
                        Salary = random.Next(30000, 150000),
                        IsActive = random.Next(10) > 1, // 80% активных
                        Address = $"ул. {GetRandomStreet()}, д. {random.Next(1, 100)}",
                        Status = random.Next(10) > 2 ? EmploymentStatus.Active : EmploymentStatus.OnVacation

                    };

                    employees.Add(employee);

                }
                return employees;
            }
            private static string GetRandomStreet()
            {
                var streets = new[] { "Ленина", "Пушкина", "Гагарина", "Советская", "Мира", "Кирова", "Победы", "Трудовая" };
                return streets[random.Next(streets.Length)];
            }
        }
    }
}



