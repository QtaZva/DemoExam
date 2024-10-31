using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Manager
    {
        [Key]
        public int ManagerId { get; set; }
        public string FullName { get; set; }
        public string RatingChangesHistory { get; set; } // JSON string
        public string PartnerRequests { get; set; }      // JSON string
    }
}
