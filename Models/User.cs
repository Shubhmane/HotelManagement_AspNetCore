namespace HotelManagement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!; // For demo only: store hashed passwords in production
        public string Role { get; set; } = "User";
        public string? FullName { get; set; }
    }
}
