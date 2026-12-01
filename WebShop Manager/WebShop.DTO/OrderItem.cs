using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebShop_Manager.WebShop.DTO
{
    public class OrderItem
    {
        public int Order {  get; set; }
        public int Product {  get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
