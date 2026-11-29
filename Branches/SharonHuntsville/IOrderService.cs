using System;
using System.Collections.Generic;
using OliveBranchBakesGroupProject.Branches.SharonHuntsville;

namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville
{
    public interface IOrderService
    {
        Order PlaceOrder(IList<OrderItem> items, DateTime pickupDate, string pickupNotes, int customerId);
        IList<Order> GetOrdersForCustomer(int customerId);
        string NextConfirmationNumber(DateTime orderDate);
    }
}
