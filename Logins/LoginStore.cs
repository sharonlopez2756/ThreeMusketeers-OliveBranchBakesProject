using System;
using System.Collections.Generic;

namespace OliveBranchBakesGroupProject.Logins
{
    public static class LoginStore
    {
        public const string Huntsville = "Huntsville";
        public const string Birmingham = "Birmingham";
        public const string Montgomery = "Montgomery";

        public static readonly AdminAccount Admin = new AdminAccount("oliveadmin", "oliveadmin123");

        private static readonly List<BranchAccount> branches = new List<BranchAccount>
        {
            new BranchAccount(Huntsville, "huntsville", "hsv123"),
            new BranchAccount(Birmingham, "birmingham", "bham123"),
            new BranchAccount(Montgomery, "montgomery", "mgm123")
        };

        public static BranchAccount FindBranch(string branchName)
        {
            foreach (BranchAccount branch in branches)
            {
                if (string.Equals(branch.BranchName, branchName, StringComparison.OrdinalIgnoreCase))
                {
                    return branch;
                }
            }

            throw new ArgumentException("There is no login for the branch " + branchName + ".");
        }
    }
}
