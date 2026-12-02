using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Models
{
    public class OrderV3
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime PickupDate { get; set; }
        public string Status { get; set; } = "";
        public string SpecialInstructions { get; set; } = "";
    }
}
