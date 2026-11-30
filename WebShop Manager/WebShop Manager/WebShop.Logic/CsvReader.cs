using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using WebShop_Manager.WebShop.DTO;

namespace WebShop_Manager.WebShop.Logic
{
    public class ProductsCsvReader
    {
        public static (List<Product>, List<Category>) ProductReader(string path)
        {
            List<Product> ProductList = new List<Product>();
            List<Category> CategoryList = new List<Category>();

            Dictionary<string, Category> CategoryDictionary = new Dictionary<string, Category>();

            using (StreamReader sr = new StreamReader(path))
            {
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] datas = line.Split(';');

                    string categoryName = datas[2];
                    // idaig ertem mi tortenik a kodban bar a dictionary kicsit homalyos innentol viszont hogy mi ez a sok category es hogy mukodik otletem sincs 
                    // csak annyit tudok hogy azt nezi meg letezik e mar ilyen kategoria es ha nem letrehozza mer a feladat keri hogy ne szerepeljen tobb belole
                    if (!CategoryDictionary.ContainsKey(categoryName))
                    {
                        Category category = new Category();

                        category.CategoryName = categoryName;

                        CategoryDictionary.Add(categoryName, category);
                        CategoryList.Add(category);
                    }

                    // itt letrehozzuk a productlistat aztan belepakoljuk a beolvasott adatokat, innentol megint ertem es oke minden, a cultureinfot ahogy egyik oran megbeszeltuk
                    // azert hasznaljuk hogy a . meg a , mindegy legyen mert ez a gepen beallitott nyelv miatt baj lehet
                    Product product = new Product();

                    product.ProductCode = datas[0];
                    product.ProductName = datas[1];
                    product.Category = CategoryDictionary[categoryName];
                    product.Unit = datas[3];
                    product.ListPrice = decimal.Parse(datas[4],CultureInfo.InvariantCulture);

                    ProductList.Add(product);
                }
            }
            return (ProductList, CategoryList);
        }

        public static (List<Customer>, List<Order>, List<OrderItem>) OrderReader(string path, List<Product> ProductList)
        {
            List<Customer> CustomerList = new List<Customer>();
            List<Order> OrderList = new List<Order>();
            List<OrderItem> OrderItemList = new List<OrderItem>();

            Dictionary<string, Customer> CustomerDictionary = new Dictionary<string, Customer>();

            Dictionary<string, Order> OrderDictionary = new Dictionary<string, Order>();

            Dictionary<string, Product> ProductDictionary = ProductList.ToDictionary(p => p.ProductCode);

            int customerId = 1;
            int orderId = 1;

            using (StreamReader sr = new StreamReader(path))
            {
                sr.ReadLine();
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    string[] datas = line.Split(';');
                    string email = datas[2];
                    if (!CustomerDictionary.ContainsKey(email)) // itt ez megint nemtudom mi csak a kodbol latom hogy feltoltjuk a listat
                    {
                        Customer customer = new Customer();
                        customer.CustomerId = customerId++;
                        customer.Email = email;
                        customer.CustomerName = datas[3];
                        customer.City = datas[4];
                        CustomerDictionary.Add(email, customer);
                        CustomerList.Add(customer);
                    }
                    Customer currentCustomer = CustomerDictionary[email];

                    string orderNumber = datas[0];
                    if (!OrderDictionary.ContainsKey(orderNumber)) //szinten
                    {
                        Order order = new Order();
                        order.OrderId = orderId++;
                        order.OrderNumber = orderNumber;
                        order.OrderDate = DateTime.ParseExact(datas[1],"yyyy-MM-dd",CultureInfo.InvariantCulture);
                        order.Customer = currentCustomer.CustomerId;
                        OrderDictionary.Add(orderNumber, order);
                        OrderList.Add(order);
                    }

                    Order currentOrder = OrderDictionary[orderNumber];

                    OrderItem orderItem = new OrderItem();

                    orderItem.Order = currentOrder.OrderId;

                    Product currentProduct = ProductDictionary[datas[5]];

                    orderItem.Product = currentProduct.ProductId;

                    orderItem.Quantity = int.Parse(datas[6]);

                    orderItem.UnitPrice = decimal.Parse(datas[7],CultureInfo.InvariantCulture);

                    OrderItemList.Add(orderItem);
                }
            }
            return (CustomerList, OrderList, OrderItemList);
        }

    }
}