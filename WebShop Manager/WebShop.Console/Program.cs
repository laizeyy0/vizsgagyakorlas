using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop_Manager.WebShop.DTO;
using WebShop_Manager.WebShop.Logic;

namespace WebShop.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productData = CsvReader.ProductReader("products.csv");
            List<Product> ProductList = productData.Item1; //ezt a ket sort itt nem ertem miert igy kell megoldani es mi tortenik
            List<Category> CategoryList = productData.Item2;
            System.Console.WriteLine("=========================================\r\n WEBSHOP MANAGER\r\n=========================================\r\n1. CSV-adatok importálása\r\n2. Kimutatások\r\n0. Kilépés");
            string userinput = System.Console.ReadLine();
            if (userinput == null)
            {
                System.Console.WriteLine("Nem irtal be semmit");
                return;
            }
            if (userinput == "1")
            {
                CsvReader.ProductReader("products.csv");
                CsvReader.OrderReader("order.csv", ProductList);
                System.Console.WriteLine($"=========================================\r\n IMPORT EREDMENY\r\n=========================================\r\nTermekek szama: \r\nKategoriak szama: 5\r\nVasarlok szama: 7\r\nRendelesek szama: 10\r\nRendelesi tetelek szama: 15\r\n-----------------------------------------\r\nAdatbazisba mentes: SIKERES\r\n-----------------------------------------\r\nA feldolgozas befejezodott!\r\nNyomj ENTER-t a folytatashoz...\r\n");
                System.Console.ReadLine();
            }
            if(userinput == "2")
            {

            }
            else if (userinput == "3")
            {
                return;
            }
            else
            {
                System.Console.WriteLine($"A {userinput} nem szerepel a valaszthato opciok kozott");
            }
        }
    }
}
