using System;
using System.Collections.Generic;
using OliveBranchBakesGroupProject.Branches.SharonHuntsville;

namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville
{
   

    public interface IProductService
    {
        IList<Product> GetAvailableProducts(DateTime asOfDate);
        IList<Product> GetAvailableProducts(DateTime asOfDate, string category);
        IList<string> GetCategories(DateTime asOfDate);
        Product GetById(int productId);
    }
}
