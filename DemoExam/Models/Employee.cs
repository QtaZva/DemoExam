using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string PassportData { get; set; }  // JSON string
        public string BankDetails { get; set; }   // JSON string
        public bool FamilyStatus { get; set; }    // true if family, false otherwise
        public string HealthStatus { get; set; }
    }
}
