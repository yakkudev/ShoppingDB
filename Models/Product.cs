using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingDB.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Unit { get; set; } = "pcs";
        public double Quantity { get; set; }
        public bool IsTicked { get; set; }
        public bool IsOptional { get; set; }
        public int CategoryId { get; set; }
        public string StoreName { get; set; } = "";
    }
}
