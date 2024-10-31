using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        public int PartnerId { get; set; }
        public int ManagerId { get; set; }
        public string Status { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.Now;
        public DateTime? ProductionDate { get; set; }
        public string PaymentStatus { get; set; }
        public decimal? TotalCost { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? CancellationDate { get; set; }

        [ForeignKey("PartnerId")]
        public Partner Partner { get; set; }

        [ForeignKey("ManagerId")]
        public Manager Manager { get; set; }
    }
}
