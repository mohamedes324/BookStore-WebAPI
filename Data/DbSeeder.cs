using BookStoreAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace BookStoreAPI.Data;

public static class DbSeeder
{
    public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<AppUser>>();
        var db = services.GetRequiredService<AppDbContext>();

        string[] roles = ["Admin", "Customer"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var adminEmail = "admin@bookstore.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new AppUser
            {
                FullName = "Admin User",
                Email = adminEmail,
                UserName = adminEmail
            };
            var result = await userManager.CreateAsync(admin, "Admin@123456");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!db.Categories.Any())
        {
            var fiction = new Category { Name = "Fiction" };
            var tech = new Category { Name = "Technology" };
            var science = new Category { Name = "Science" };
            db.Categories.AddRange(fiction, tech, science);

            var orwell = new Author { Name = "George Orwell" };
            var martin = new Author { Name = "Robert C. Martin" };
            var hawking = new Author { Name = "Stephen Hawking" };
            db.Authors.AddRange(orwell, martin, hawking);

            await db.SaveChangesAsync();

            db.Books.AddRange(
                new Book { Title = "1984", Price = 12.99m, Description = "A dystopian novel.", Category = fiction, Author = orwell },
                new Book { Title = "Animal Farm", Price = 9.99m, Description = "A political allegory.", Category = fiction, Author = orwell },
                new Book { Title = "Clean Code", Price = 34.99m, Description = "A guide to writing clean code.", Category = tech, Author = martin },
                new Book { Title = "Clean Architecture", Price = 39.99m, Description = "Software architecture principles.", Category = tech, Author = martin },
                new Book { Title = "A Brief History of Time", Price = 14.99m, Description = "Cosmology for everyone.", Category = science, Author = hawking }
            );

            await db.SaveChangesAsync();
        }
    }
}
