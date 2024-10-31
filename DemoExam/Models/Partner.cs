using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Partner
    {
        [Key]
        public int PartnerId { get; set; }
        public string Type { get; set; }
        public string CompanyName { get; set; }
        public string LegalAddress { get; set; }
        [Required, StringLength(12)]
        public string Inn { get; set; }
        public string DirectorName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public byte[] Logo { get; set; }
        public int Rating { get; set; } = 0;
        public string SalesHistory { get; set; } // JSON string
        public string SalesLocations { get; set; }
    }
}
