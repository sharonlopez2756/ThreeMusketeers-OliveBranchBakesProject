using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace OliveBranchBakesGroupProject.Branches.JoaoMontgomery
{
    // saves and loads the orders in a json file
    public class OrderStore : IOrderStore
    {
        private string folderPath;
        private string filePath;

        public OrderStore()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            folderPath = Path.Combine(appData, "OliveBranchBakesMontgomery");
            filePath = Path.Combine(folderPath, "orders.json");
        }

        public void SaveOrders(List<Order> orders)
        {
            try
            {
                Directory.CreateDirectory(folderPath);
                JsonFile.Save(filePath, orders);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the orders: " + ex.Message);
            }
        }

        public List<Order> LoadOrders()
        {
            if (!File.Exists(filePath))
            {
                return new List<Order>();
            }

            try
            {
                List<Order> orders = JsonFile.Load<List<Order>>(filePath);
                if (orders == null)
                {
                    return new List<Order>();
                }
                return orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not read the orders file. " + ex.Message);
                return new List<Order>();
            }
        }
    }
}
