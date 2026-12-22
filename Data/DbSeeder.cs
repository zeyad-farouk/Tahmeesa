using Microsoft.AspNetCore.Identity;
using Tahmeesa.Models;

namespace Tahmeesa.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Create Roles for (Admin و User)
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // insha2 hsab Admin tlqayy
            var adminEmail = "admin@tahmeesa.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "zoz1855");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
                else
                {
                    var errors = string.Join(" | ", result.Errors.Select(e => e.Description));
                    throw new Exception("فشل إنشاء الأدمن: " + errors);
                }
        }

            //إضافة منتجات مبدئية عشان الموقع يفتح فيه شغل جاهز
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product
                    {
                        Name = "بن برازيلي محوج مخصوص",
                        Category = "Coffee Beans",
                        Details = "تحميص وسط - طحنة ناعمة - عبوة 250 جرام",
                        Price = 185,
                        StockQuantity = 30
                    },
                    new Product
                    {
                        Name = "بن كولومبي سادة",
                        Category = "Coffee Beans",
                        Details = "تحميص فاتح - قوام متوازن - عبوة 250 جرام",
                        Price = 220,
                        StockQuantity = 20
                    },
                    new Product
                    {
                        Name = "بن حبشي غامق",
                        Category = "Coffee Beans",
                        Details = "تحميص غامق - طعم قوي - عبوة 250 جرام",
                        Price = 195,
                        StockQuantity = 25
                    },
                    new Product
                    {
                        Name = "قهوة تركي سادة / مظبوط",
                        Category = "Drinks",
                        Details = "فنجان سنجل أو دابل على السبرتاية",
                        Price = 35,
                        StockQuantity = 100
                    },
                    new Product
                    {
                        Name = "قهوة فرنساوي باللبن",
                        Category = "Drinks",
                        Details = "بن محوج فاتح مع لبن ساخن وكريمة خفيفة",
                        Price = 50,
                        StockQuantity = 100
                    },
                    new Product
                    {
                        Name = "أيس سبانيش لاتيه",
                        Category = "Drinks",
                        Details = "دابل شوت إسبريسو مع حليب مكثف وثلج",
                        Price = 75,
                        StockQuantity = 80
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}