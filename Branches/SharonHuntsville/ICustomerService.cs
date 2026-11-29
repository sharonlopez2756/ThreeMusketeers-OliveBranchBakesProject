using OliveBranchBakesGroupProject.Branches.SharonHuntsville;

namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville
{
    public interface ICustomerService
    {
        Customer Register(string firstName, string lastName, string email, string phone, string password);
        Customer Login(string email, string password);
        Customer FindByEmail(string email);
    }
}
