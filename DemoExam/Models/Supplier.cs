using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        [Required, StringLength(12)]
        public string Inn { get; set; }
        public string SupplyHistory { get; set; } // JSON string
    }
}
