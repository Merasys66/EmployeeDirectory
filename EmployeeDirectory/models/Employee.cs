using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace EmployeeDirectory.models
{
    [Serializable]

    public class Employee
    {
        public int Id { get; set; }

        public string LastName { get; set; }
        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public DateTime BirthDate { get; set; }

        public Gender Gender { get; set; }

        public int DepartmentId { get; set; }

        public int PositionId { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public DateTime HireDate { get; set; }

        public DateTime? FireDate { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public string PhotoPath { get; set; }
        public EmploymentStatus Status { get; set; }


        [XmlIgnore]
        [JsonIgnore]

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();

        [XmlIgnore]
        [JsonIgnore]
        public string ShortName =>
            $"{LastName} {FirstName?[0]}. {MiddleName?[0]}.".Trim();

        [XmlIgnore]
        [JsonIgnore]

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
        [XmlIgnore]
        [JsonIgnore]
        public int WorkExperience
        {
            get
            {   if(!IsActive) return 0;
                var endDate = FireDate ?? DateTime.Today;
                var years = endDate.Year - HireDate.Year;
                if (HireDate.Date > endDate.AddYears(-years)) years--;
                return years;
            }
        }

        public override string ToString()
        {
            return $"{Id}: {FullName}";
        }

    }; 

}
