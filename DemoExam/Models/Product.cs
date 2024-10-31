using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExam.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte[] Image { get; set; }
        public decimal MinPrice { get; set; }
        public string PackageDimensions { get; set; } // JSON string
        public double WeightWithoutPackage { get; set; }
        public double WeightWithPackage { get; set; }
        public byte[] QualityCertificate { get; set; }
        public string StandardNumber { get; set; }
        public string PriceHistory { get; set; } // JSON string
        public int ProductionTime { get; set; }
        public decimal CostPrice { get; set; }
        public int ProductionShopNum { get; set; }
        public int ProductionPeopleNeeded { get; set; }
        public string RequiredMaterials { get; set; } // JSON string
    }
}
