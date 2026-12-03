using System;

namespace OliveBranchBakesGroupProject.Logins
{
    public abstract class LoginAccount
    {
        private readonly string password;

        protected LoginAccount(string username, string password)
        {
            Username = username;
            this.password = password;
        }

        public string Username { get; private set; }

        public abstract string DisplayName { get; }

        public virtual bool Matches(string username, string password)
        {
            string typedUser = (username ?? "").Trim();
            return string.Equals(typedUser, Username, StringComparison.OrdinalIgnoreCase)
                && (password ?? "") == this.password;
        }
    }
}
