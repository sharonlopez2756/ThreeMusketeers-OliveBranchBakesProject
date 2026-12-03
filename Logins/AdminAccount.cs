namespace OliveBranchBakesGroupProject.Logins
{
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
