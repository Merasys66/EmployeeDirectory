using EmployeeDirectory.models;
using EmployeeDirectory.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;



namespace EmployeeDirectory.Controllers
{
    public class FileController
    {
        private EmployeeController employeeController;
        private ValidationService validator;

        public event EventHandler<string> OperationCompleted;
        public event EventHandler<string> OperationError;

        public FileController(EmployeeController controller)
        {
            employeeController = controller;
            validator = new ValidationService();
        }

        public async Task<bool> SaveToJson(string filePath)
        {
            try
            {
                var data = new
                {
                    Employees = employeeController.Employees.ToList(),
                    Departments = employeeController.Departments,
                    Positions = employeeController.Positions,
                    SavedAt = DateTime.Now,
                    Version = "1.0"
                };

                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    NullValueHandling = NullValueHandling.Ignore
                };

                string json = JsonConvert.SerializeObject(data, settings);
                 File.WriteAllText(filePath, json, Encoding.UTF8);

                OnOperationCompleted($"Данные сохранены в JSON: {Path.GetFileName(filePath)}");
                return true;
            }
            catch (Exception ex)
            {
                OnOperationError($"Ошибка сохранения JSON: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> LoadFromJson(string filePath)
        {
            try
            {
                string json =  File.ReadAllText(filePath, Encoding.UTF8);
                var data = JsonConvert.DeserializeObject<dynamic>(json);

                // Десериализуем списки
                var employees = JsonConvert.DeserializeObject<List<Employee>>(data.Employees.ToString());
                var departments = JsonConvert.DeserializeObject<List<Department>>(data.Departments.ToString());
                var positions = JsonConvert.DeserializeObject<List<Position>>(data.Positions.ToString());

                employeeController.InitializeData(departments, positions);
                employeeController.LoadEmployees(employees);

                OnOperationCompleted($"Загружено из JSON: {Path.GetFileName(filePath)}");
                return true;
            }
            catch (Exception ex)
            {
                OnOperationError($"Ошибка загрузки JSON: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SaveToXml(string filePath)
        {
            try
            {
                var data = new EmployeeDataContainer
                {
                    Employees = employeeController.Employees.ToList(),
                    Departments = employeeController.Departments,
                    Positions = employeeController.Positions
                };

                var serializer = new XmlSerializer(typeof(EmployeeDataContainer));
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    serializer.Serialize(writer, data);
                }

                OnOperationCompleted($"Данные сохранены в XML: {Path.GetFileName(filePath)}");
                return true;

            }
            catch (Exception ex)
            {
                OnOperationError($"Ошибка сохранения XML: {ex.Message}");
                return false;
            }

        }
        public async Task<bool> LoadFromXml(string filePath)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(EmployeeDataContainer));
                using (var reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    var data = (EmployeeDataContainer)serializer.Deserialize(reader);

                    employeeController.InitializeData(data.Departments, data.Positions);
                    employeeController.LoadEmployees(data.Employees);
                }

                OnOperationCompleted($"Загружено из XML: {Path.GetFileName(filePath)}");
                return true;
            }
            catch (Exception ex)
            {
                OnOperationError($"Ошибка загрузки XML: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> ExportToCsv(string filePath)
        {
            try
            {
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    // Заголовки
                    await writer.WriteLineAsync("ID,Фамилия,Имя,Отчество,Отдел,Должность, Телефон, Email, Зарплата, Активен");

                    // Данные
                    foreach (var emp in employeeController.Employees)
                    {
                        var line = $"{emp.Id},{emp.LastName},{emp.FirstName},{emp.MiddleName}," +
                        $"{employeeController.GetDepartmentName(emp.DepartmentId)}," +
                        $"{employeeController.GetPositionName(emp.PositionId)}," +
                        $"{emp.Phone},{emp.Email},{emp.Salary},{emp.IsActive}";
                        await writer.WriteLineAsync(line);
                    }
                }

                OnOperationCompleted($"Экспортировано в CSV: {Path.GetFileName(filePath)}");
                return true;
            }
            catch (Exception ex)
            {
                OnOperationError($"Ошибка экспорта CSV: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ImportFromCsv(string filePath)
        {
            try
            {
                var lines =  File.ReadAllLines(filePath, Encoding.UTF8);
                var employees = new List<Employee>();

                for (int i = 1; i < lines.Length; i++) // Пропускаем заголовок
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                        continue;

                    var parts = lines[i].Split(',');
                    if (parts.Length >= 10)
                    {
                        var emp = new Employee
                        {
                            Id = int.Parse(parts[0]),
                            LastName = parts[1],
                            FirstName = parts[2],
                            MiddleName = parts[3],
                            DepartmentId = FindDepartmentIdByName(parts[4]),
                            PositionId = FindPositionIdByName(parts[5], parts[4]),
                            Phone = parts[6],
                            Email = parts[7],
                            Salary = decimal.Parse(parts[8]),
                            IsActive = bool.Parse(parts[9]),
                            HireDate = DateTime.Today.AddYears(-1),
                            BirthDate = DateTime.Today.AddYears(-30)
                        };

                        // Валидация
                        var validation = validator.ValidateEmployee(emp);
                        if (validation.IsValid)
                        {
                            employees.Add(emp);
                        }
                    }
                }

                employeeController.LoadEmployees(employees);
                OnOperationCompleted($"Импортировано {employees.Count} записей из CSV");
                return true;
            }

            catch (Exception ex)
            {
                OnOperationError($"Ошибка импорта CSV: {ex.Message}");
                return false;
            }
        }
        private int FindDepartmentIdByName(string deptName)
        {
            var dept = employeeController.Departments.FirstOrDefault(d => d.Name == deptName);
            return dept?.Id ?? 1;
        }

        private int FindPositionIdByName(string posName, string deptName)
        {
            var deptId = FindDepartmentIdByName(deptName);
            var pos = employeeController.Positions
            .FirstOrDefault(p => p.Name == posName && p.DepartmentId == deptId);
            return pos?.Id ?? 1;
        }

        protected virtual void OnOperationCompleted(string message)
        {
            OperationCompleted?.Invoke(this, message);
        }

        protected virtual void OnOperationError(string message)
        {
            OperationError?.Invoke(this, message);
        }
    }

    [Serializable]
    public class EmployeeDataContainer
    {
        public List<Employee> Employees { get; set; }
        public List<Department> Departments { get; set; }
        public List<Position> Positions { get; set; }

    }
}
