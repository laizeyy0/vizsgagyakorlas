using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop_Manager.WebShop.DTO
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public Category Category {  get; set; }
        public string Unit {  get; set; }
        public decimal ListPrice { get; set; }
    }
}
