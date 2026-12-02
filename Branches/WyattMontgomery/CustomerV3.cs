using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakesProject.Branches.WyattMontgomery.Models
{
    public class CustomerV3
    {
        public string CustomerId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public int PreviousOrderCount { get; set; }

        // Parameterless constructor for JSON
        public CustomerV3()
        {
        }

        // Constructor for creating customers
        public CustomerV3(string customerId, string name, string email, string phone)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            Phone = phone;
            PreviousOrderCount = 0;
        }
    }
}
