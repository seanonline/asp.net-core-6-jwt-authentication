namespace asp.net_core_6_jwt_authentication.Models
{
    public class User
    {
        public int Id {get; set;}
        public string UserName { get; set; } = string.Empty;
        public string Email {get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
