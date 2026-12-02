using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using OliveBranchBakesProject.Branches.WyattMontgomery.Models;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Services
{
    public class DataStoreV3
    {
        public List<CustomerV3> Customers { get; set; }
        public List<ProductV3> Products { get; set; }
        public List<OrderV3> Orders { get; set; }
        public List<OrderItemV3> OrderItems { get; set; }

        private static readonly string DataFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "WyattMontgomery");

        private static readonly string StoreFile =
            Path.Combine(DataFolder, "store.xml");

        public DataStoreV3()
        {
            Customers = new List<CustomerV3>();
            Products = new List<ProductV3>();
            Orders = new List<OrderV3>();
            OrderItems = new List<OrderItemV3>();
        }

        public void Save()
        {
            if (!Directory.Exists(DataFolder))
            {
                Directory.CreateDirectory(DataFolder);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(DataStoreV3));
            using (StreamWriter writer = new StreamWriter(StoreFile))
            {
                serializer.Serialize(writer, this);
            }
        }

        public static DataStoreV3 Load()
        {
            DataStoreV3 data;

            if (!File.Exists(StoreFile))
            {
                data = new DataStoreV3();
                data.AddSeedData();
                data.Save();
                return data;
            }

            XmlSerializer serializer = new XmlSerializer(typeof(DataStoreV3));
            using (StreamReader reader = new StreamReader(StoreFile))
            {
                data = serializer.Deserialize(reader) as DataStoreV3;
            }

            if (data == null)
                data = new DataStoreV3();

            if (data.Customers == null) data.Customers = new List<CustomerV3>();
            if (data.Products == null) data.Products = new List<ProductV3>();
            if (data.Orders == null) data.Orders = new List<OrderV3>();
            if (data.OrderItems == null) data.OrderItems = new List<OrderItemV3>();

            if (data.Products.Count == 0)
            {
                data.AddSeedData();
                data.Save();
            }

            return data;
        }
        public List<ProductV3> GetMenuProducts()
        {
            if (Products == null)
            {
                Products = new List<ProductV3>();
            }

            List<ProductV3> menu = new List<ProductV3>();
            foreach (ProductV3 p in Products)
            {
                if (p != null)
                {
                    menu.Add(p);
                }
            }
            return menu;
        }

        public List<ProductV3> GetProductsByCategory(string category)
        {
            List<ProductV3> result = new List<ProductV3>();
            if (Products == null)
            {
                return result;
            }

            if (string.IsNullOrWhiteSpace(category) ||
                category.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                return GetMenuProducts();
            }

            foreach (ProductV3 p in Products)
            {
                if (p != null &&
                    p.Category != null &&
                    p.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(p);
                }
            }
            return result;
        }

        public void AddSeedData()
        {
            Products = new List<ProductV3>();
            Customers = new List<CustomerV3>();
            Orders = new List<OrderV3>();
            OrderItems = new List<OrderItemV3>();

            Products.Add(new ProductV3 { ProductId = 1, ProductName = "Sourdough Loaf", Description = "Fresh sourdough bread", Price = 7.50m, Category = "Breads", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 2, ProductName = "Chocolate Chip Cookie", Description = "Chocolate chip cookie", Price = 2.25m, Category = "Cookies", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 3, ProductName = "Blueberry Muffin", Description = "Fresh blueberry muffin", Price = 3.00m, Category = "Muffins", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 4, ProductName = "Cinnamon Roll", Description = "Homemade cinnamon roll", Price = 3.75m, Category = "Pastries", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 5, ProductName = "Apple Pie", Description = "Nine-inch apple pie", Price = 22.00m, Category = "Pies", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 6, ProductName = "Decorated Cake", Description = "Custom decorated cake", Price = 45.00m, Category = "Cakes", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 7, ProductName = "Honey Butter", Description = "Jar of honey butter", Price = 5.00m, Category = "Extras", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 8, ProductName = "Whole Wheat Bread", Description = "Whole wheat loaf", Price = 6.50m, Category = "Breads", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 9, ProductName = "Dinner Rolls", Description = "Package of dinner rolls", Price = 5.00m, Category = "Breads", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 10, ProductName = "Sugar Cookie", Description = "Classic sugar cookie", Price = 2.00m, Category = "Cookies", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 11, ProductName = "Oatmeal Cookie", Description = "Oatmeal raisin cookie", Price = 2.25m, Category = "Cookies", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 12, ProductName = "Banana Muffin", Description = "Fresh banana muffin", Price = 3.00m, Category = "Muffins", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 13, ProductName = "Blueberry Scone", Description = "Homemade blueberry scone", Price = 3.50m, Category = "Pastries", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 14, ProductName = "Peach Pie", Description = "Nine-inch peach pie", Price = 22.00m, Category = "Pies", IsAvailable = true });
            Products.Add(new ProductV3 { ProductId = 15, ProductName = "Vanilla Cupcakes", Description = "Package of vanilla cupcakes", Price = 18.00m, Category = "Cakes", IsAvailable = true });
            Products.Add(new ProductV3
            {
                ProductId = 16,
                ProductName = "Sweet Potato Pie",
                Description = "Nine-inch seasonal sweet potato pie",
                Price = 21.00m,
                Category = "Pies",
                IsAvailable = true,
                SeasonStart = new DateTime(DateTime.Today.Year, 11, 1),
                SeasonEnd = new DateTime(DateTime.Today.Year, 12, 31)
            });

            Customers.Add(new CustomerV3("1", "Olivia Smith", "olivia@example.com", "555-123-4567"));
            Customers.Add(new CustomerV3("2", "James Brown", "james@example.com", "555-234-5678"));
            Customers.Add(new CustomerV3("3", "Sarah Johnson", "sarah@example.com", "555-345-6789"));
            Customers[0].PreviousOrderCount = 3;
            Customers[1].PreviousOrderCount = 5;
            Customers[2].PreviousOrderCount = 2;
        }

    }
}