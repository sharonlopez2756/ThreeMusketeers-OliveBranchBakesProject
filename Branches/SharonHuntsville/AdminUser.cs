namespace OliveBranchBakesGroupProject.Branches.SharonHuntsville 
{
    public class AdminUser
    {
        public int AdminId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string DisplayName { get; set; }

        public AdminUser()
        {
            Username = string.Empty;
            PasswordHash = string.Empty;
            PasswordSalt = string.Empty;
            DisplayName = string.Empty;
        }
    }
}
