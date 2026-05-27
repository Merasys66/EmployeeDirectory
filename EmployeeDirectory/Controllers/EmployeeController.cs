using EmployeeDirectory.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDirectory.Controllers
{
    public class EmployeeController
    {
        private BindingList<Employee> employees;
        private List<Department> departments;
        private List<Position> positions;
        private int nextId = 1;

        public event EventHandler DataChanged;
        public event EventHandler<string> StatusChanged;


        public EmployeeController()
        {
            employees = new BindingList<Employee>();
        }

        public BindingList<Employee> Employees => employees;
        public List<Department> Departments => departments;
        public List<Position> Positions => positions;

        public void InitializeData(List<Department> depts, List<Position> pos)
        {
            departments = depts;
            positions = pos;
            nextId = employees.Count > 0 ? employees.Max(e => e.Id) + 1 : 1;
        }

        public void LoadEmployees(List<Employee> loadedEmployees)
        {
            employees.Clear();
            foreach (var emp in loadedEmployees)
            {
                employees.Add(emp);
            }
            nextId = employees.Count > 0 ? employees.Max(e => e.Id) + 1 : 1;
            OnDataChanged();
        }

        public void AddEmployee(Employee employee)
        {
            employee.Id = nextId++;
            employees.Add(employee);
            OnDataChanged();
            OnStatusChanged($"Добавлен сотрудник: {employee.FullName}");
        }

        public bool UpdateEmployee(int id, Employee updatedEmployee)
        {
            var existing = employees.FirstOrDefault(e => e.Id == id);
            if (existing != null)
            {
                var index = employees.IndexOf(existing);
                updatedEmployee.Id = id;
                employees[index] = updatedEmployee;
                OnDataChanged();
                OnStatusChanged($"Обновлен сотрудник: {updatedEmployee.FullName}");
                return true;
            }
            return false;
        }

        public bool DeleteEmployee(int id)
        {
            var employee = employees.FirstOrDefault(e => e.Id == id);
            if (employee != null)
            {
                employees.Remove(employee);
                OnDataChanged();
                OnStatusChanged($"Удален сотрудник: {employee.FullName}");
                return true;
            }
            return false;
        }

        public List<Employee> FilterEmployees(string searchText = null, int? departmentId = null, bool? isActive = null)
        {
            var query = employees.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(e =>
                (e.LastName?.ToLower().Contains(searchText) ?? false) ||
                (e.FirstName?.ToLower().Contains(searchText) ?? false) ||
                (e.MiddleName?.ToLower().Contains(searchText) ?? false) ||
                (e.Email?.ToLower().Contains(searchText) ?? false) ||
                (e.Phone?.Contains(searchText) ?? false));
            }

            if (departmentId.HasValue && departmentId.Value > 0)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(e => e.IsActive == isActive.Value);
            }

            return query.ToList();
        }

        public string GetDepartmentName(int departmentId)
        {
            return departments.FirstOrDefault(d => d.Id == departmentId)?.Name ?? "Неизвестно";
        }

        public string GetPositionName(int positionId)
        {
            return positions.FirstOrDefault(p => p.Id == positionId)?.Name ?? "Неизвестно";
        }

        public Department GetDepartment(int id) => departments.FirstOrDefault(d => d.
       Id == id);
        public Position GetPosition(int id) => positions.FirstOrDefault(p => p.Id ==
       id);

        protected virtual void OnDataChanged()
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnStatusChanged(string status)
        {
            StatusChanged?.Invoke(this, status);

        }
    }
}
