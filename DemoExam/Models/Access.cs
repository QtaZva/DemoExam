using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Access
    {
        [Key]
        public int AccessId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AccessTime { get; set; } = DateTime.Now;
        public string AccessLocation { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee Employee { get; set; }
    }
}
