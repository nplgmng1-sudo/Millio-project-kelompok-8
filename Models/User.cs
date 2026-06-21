namespace Millio.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string NamaLengkap { get; set; }
        public string Role { get; set; }
        public string NoTelp { get; set; }
    }
}
