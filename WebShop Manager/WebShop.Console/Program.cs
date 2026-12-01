using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebShop_Manager.WebShop.Logic;

namespace WebShop.Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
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
                CsvReader.OrderReader("order.csv");
            }
            if(userinput == "2")
            {

            }
            else
            {
                System.Console.WriteLine($"A {userinput} nem szerepel a valaszthato opciok kozott");
            }
        }
    }
}
