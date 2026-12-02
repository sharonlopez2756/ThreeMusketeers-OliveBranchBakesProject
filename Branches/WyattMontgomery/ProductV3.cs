using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Models
{
    public class ProductV3 : MenuItemV3
    {
        public DateTime SeasonStart { get; set; }
        public DateTime SeasonEnd { get; set; }
    }
}

