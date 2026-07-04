using Microsoft.AspNetCore.Identity;

namespace BookStoreAPI.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
