namespace UserService.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // for now, keep raw
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
