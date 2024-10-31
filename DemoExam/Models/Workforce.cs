using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Workforce
    {
        [Key]
        public int WorkforceId { get; set; }
        public int EmployeeId { get; set; }
        public string EquipmentAccess { get; set; } // JSON string

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
    }
}
