using System.Collections.Generic;

namespace OliveBranchBakesGroupProject.Branches.JoaoBirmingham
{
    // anything that can save and load the orders
    public interface IOrderStore
    {
        void SaveOrders(List<Order> orders);
        List<Order> LoadOrders();
    }
}
