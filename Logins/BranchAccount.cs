namespace OliveBranchBakesGroupProject.Logins
{
    public class BranchAccount : LoginAccount
    {
        public BranchAccount(string branchName, string username, string password)
            : base(username, password)
        {
            BranchName = branchName;
        }

        public string BranchName { get; private set; }

        public override string DisplayName
        {
            get { return BranchName; }
        }
    }
}
