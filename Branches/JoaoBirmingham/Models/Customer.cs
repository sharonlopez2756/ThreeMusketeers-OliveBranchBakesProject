using System.Runtime.Serialization;

namespace OliveBranchBakesGroupProject.Branches.JoaoBirmingham
{
    // base class with the data guest and account customers share. The json file needs to know which child class to load.
    [KnownType(typeof(AccountCustomer))]
    [KnownType(typeof(GuestCustomer))]
    public abstract class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
    }
}
