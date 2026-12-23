using Klimovich.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Klimovich.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            var uri = "https://localhost:7002/";

            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();

            if (!context.Categories.Any() && !context.Dishes.Any())
            {
                var categories = new Category[]
                {
                    new Category { Name = "Стартеры",      NormalizedName = "starters"    },
                    new Category { Name = "Салаты",        NormalizedName = "salads"      },
                    new Category { Name = "Супы",          NormalizedName = "soups"       },
                    new Category { Name = "Основные блюда", NormalizedName = "main-dishes" },
                    new Category { Name = "Напитки",       NormalizedName = "drinks"      },
                    new Category { Name = "Десерты",       NormalizedName = "desserts"    }
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();

                var dishes = new List<Dish>
                {
                    new Dish { Name = "Суп-харчо",
                        Description = "Очень острый, невкусный",
                        Calories = 200,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/soup1.jpg" },
                    new Dish { Name = "Борщ",
                        Description = "Много сала, без сметаны",
                        Calories = 330,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "soups"),
                        Image = uri + "Images/soup2.jpg" },
                    new Dish { Name = "Цезарь",
                        Description = "С курицей и сухариками",
                        Calories = 250,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "salads"),
                        Image = uri + "Images/salad1.jpg" },
                    new Dish { Name = "Кола",
                        Description = "Холодная, 500 мл",
                        Calories = 150,
                        Category = categories.FirstOrDefault(c => c.NormalizedName == "drinks"),
                        Image = uri + "Images/drink1.jpg" }
                };
                await context.AddRangeAsync(dishes);
                await context.SaveChangesAsync();
            }
        }
    }
}