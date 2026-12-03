namespace OliveBranchBakesGroupProject.Logins
{
    // The one login that opens the admin console
    public class AdminAccount : LoginAccount
    {
        public AdminAccount(string username, string password)
            : base(username, password)
        {
        }

        public override string DisplayName
        {
            get { return "Admin"; }
        }
    }
}
