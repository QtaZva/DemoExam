using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Material
    {
        [Key]
        public int MaterialId { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public int SupplierId { get; set; }
        public double QuantityPerPackage { get; set; }
        public string UnitOfMeasurement { get; set; }
        public string Description { get; set; }
        public byte[] Image { get; set; }
        public decimal Cost { get; set; }
        public double StockQuantity { get; set; }
        public double MinQuantity { get; set; }
        public string QuantityChangeHistory { get; set; } // JSON string

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; }
    }
}
