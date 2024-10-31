using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }
        public int MaterialId { get; set; }
        public string StockIncoming { get; set; }
        public string StockReserved { get; set; }
        public string StockIssued { get; set; }
        public string ProductIncoming { get; set; }
        public string ProductOutgoing { get; set; }
        public string StockMovements { get; set; } // JSON string

        [ForeignKey("MaterialId")]
        public Material Material { get; set; }
    }
}
