using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeDirectory.models;

namespace EmployeeDirectory.Services
{
    public class ValidationResult
    {
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
    
        public void AddError(string error)
        {
            IsValid = false;
            Errors.Add(error);
        }

        public void AddWarning(string warning) 
        {
            Warnings.Add(warning);
        }
    }

    public class ValidationService
    {
        public ValidationResult ValidateEmployee(Employee employee)
        {
            var result = new ValidationResult();

            //Проверка ФИО
            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                result.AddError("Фамилия не может быть пустой");
            }
            else if (employee.LastName.Length < 2)
            {
                result.AddWarning("Фамилия слишком короткая");
            }

            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                result.AddError("Имя не может быть пустым");
            }

            //Проверка даты рождения
            if (employee.BirthDate > DateTime.Today.AddDays(-16))
            {
                result.AddError("Сотрудник должен быть старше 16 лет");
            }
            else if (employee.BirthDate < DateTime.Today.AddYears(-100))
            {
                result.AddWarning("Проверьте дату рождения - сотруднику больше 100 лет");
            }


            //Проверка даты приема
            if (employee.HireDate > DateTime.Today)
            {
                result.AddError("Дата приема не может быть в будущем");
            }
            else if (employee.HireDate < employee.BirthDate.AddYears(14))
            {
                result.AddError("Некорректная дата приема");
            }

            // Проверка увольнения
            if (!employee.IsActive && !employee.FireDate.HasValue)
            {
                result.AddError("Для неактивного сотрудника укажите дату увольнения");
            }
        if (employee.FireDate.HasValue && employee.FireDate > DateTime.Today)
            {
                result.AddWarning("Дата увольнения в будущем");
            }
           

            // Проверка email
            if (!string.IsNullOrWhiteSpace(employee.Email))
            {
                if (!IsValidEmail(employee.Email))
                    result.AddError("Некорректный формат email");
            }

            // Проверка телефона
            if (!string.IsNullOrWhiteSpace(employee.Phone))
            {
                if (!IsValidPhone(employee.Phone))
                    result.AddWarning("Некорректный формат телефона");
            }

            // Проверка зарплаты
            if (employee.Salary < 0)
                result.AddError("Зарплата не может быть отрицательной");
            else if (employee.Salary < 10000)
                result.AddWarning("Низкая зарплата");

            return result;

        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            //Очищаем от лишних символов

            var cleaned = new string(phone.Where(c => char.IsDigit(c)).ToArray());
            return cleaned.Length >= 10 && cleaned.Length <= 11;
        }
    }
}
