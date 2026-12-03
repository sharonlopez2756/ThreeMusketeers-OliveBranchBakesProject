using System;
using System.Collections.Generic;

namespace OliveBranchBakesGroupProject.Logins
{
    // Keeps every login of the app in one place.
    // Real apps never keep passwords in code: they store hashed passwords in a database.
    // Hard-coded logins are allowed for this class project.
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

        public static IReadOnlyList<BranchAccount> Branches
        {
            get { return branches; }
        }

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
