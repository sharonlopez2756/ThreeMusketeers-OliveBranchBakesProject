using System;

namespace OliveBranchBakesGroupProject.Logins
{
    // Base class for every login in the app (the admin and each branch).
    // It keeps the username and password private and only lets other code
    // ask "do these credentials match?", so no form can read the password.
    public abstract class LoginAccount
    {
        private readonly string password;

        protected LoginAccount(string username, string password)
        {
            Username = username;
            this.password = password;
        }

        public string Username { get; private set; }

        // The name shown on the login screen, for example "Admin" or "Birmingham"
        public abstract string DisplayName { get; }

        // Usernames ignore upper/lower case and extra spaces, passwords must match exactly
        public virtual bool Matches(string username, string password)
        {
            string typedUser = (username ?? "").Trim();
            return string.Equals(typedUser, Username, StringComparison.OrdinalIgnoreCase)
                && (password ?? "") == this.password;
        }
    }
}
