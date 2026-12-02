using System.Collections.Generic;
using OliveBranchBakesProject.Branches.WyattMontgomery.Models;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Services
{
    public class CartV3
    {
        public List<OrderItemV3> Items { get; set; }

        public CartV3()
        {
            Items = new List<OrderItemV3>();
        }

        public void AddItem(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                return;
            }

            foreach (OrderItemV3 item in Items)
            {
                if (item.ProductId == productId)
                {
                    item.Quantity += quantity;
                    return;
                }
            }

            Items.Add(new OrderItemV3
            {
                ProductId = productId,
                Quantity = quantity
            });
        }

        public void ChangeQuantity(int productId, int quantity)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (Items[i].ProductId == productId)
                {
                    if (quantity <= 0)
                    {
                        Items.RemoveAt(i);
                    }
                    else
                    {
                        Items[i].Quantity = quantity;
                    }

                    return;
                }
            }
        }

        public void RemoveItem(int productId)
        {
            ChangeQuantity(productId, 0);
        }

        public decimal GetSubtotal(List<ProductV3> products)
        {
            decimal subtotal = 0;

            foreach (OrderItemV3 item in Items)
            {
                foreach (ProductV3 product in products)
                {
                    if (item.ProductId == product.ProductId)
                    {
                        subtotal += product.Price * item.Quantity;
                    }
                }
            }

            return subtotal;
        }
    }
}