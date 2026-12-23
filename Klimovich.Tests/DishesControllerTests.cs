using Klimovich.API.Controllers;
using Klimovich.API.Data;            
using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NSubstitute;
using System.Data.Common;
using Xunit;

namespace Klimovich.Tests
{
    public class DishesControllerTests : IDisposable
    {


        private  DbConnection _connection;
        private DbContextOptions<AppDbContext> _contextOptions;
        private  IWebHostEnvironment _environment;

        public DishesControllerTests()
        {
            _environment = Substitute.For<IWebHostEnvironment>();

            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();



            using var context = new AppDbContext(_contextOptions);
            context.Database.EnsureCreated();

            var categories = new[]
            {
                new Category { Name = "Супы",           NormalizedName = "soups" },
                new Category { Name = "Основные блюда", NormalizedName = "main-dishes" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var soups = categories.First(c => c.NormalizedName == "soups");
            var mains = categories.First(c => c.NormalizedName == "main-dishes");

            context.Dishes.AddRange(
                new Dish { Name = "Суп 1", Description = "", Calories = 100, Category = soups },
                new Dish { Name = "Суп 2", Description = "", Calories = 100, Category = soups },
                new Dish { Name = "Блюдо 1", Description = "", Calories = 200, Category = mains },
                new Dish { Name = "Блюдо 2", Description = "", Calories = 200, Category = mains },
                new Dish { Name = "Блюдо 3", Description = "", Calories = 200, Category = mains }
            );
            context.SaveChanges();
        }

        public void Dispose() => _connection?.Dispose();

        private AppDbContext CreateContext() => new AppDbContext(_contextOptions);

        [Fact]
        public async Task ControllerFiltersCategory()
        {
            using var context = CreateContext();
            var category = context.Categories.First();
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(category.NormalizedName);

            var responseData = response.Value as ResponseData<ListModel<Dish>>;
            var dishesList = responseData!.Data!.Items;

            Assert.True(dishesList.All(d => d.CategoryId == category.Id));
        }

        [Theory]
        [InlineData(2, 3)]
        [InlineData(3, 2)]
        public async Task ControllerReturnsCorrectPagesCount(int size, int qty)
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);

            var response = await controller.GetDishes(null, 1, size);

            var responseData = response.Value as ResponseData<ListModel<Dish>>;
            Assert.Equal(qty, responseData!.Data!.TotalPages);
        }

        [Fact]
        public async Task ControllerReturnsCorrectPage()
        {
            using var context = CreateContext();
            var controller = new DishesController(context, _environment);
            var firstItem = context.Dishes.ToArray()[3];

            var response = await controller.GetDishes(null, 2);

            var responseData = response.Value as ResponseData<ListModel<Dish>>;
            var dishesList = responseData!.Data!.Items;
            var currentPage = responseData.Data.CurrentPage;

            Assert.Equal(2, currentPage);
            Assert.Equal(2, dishesList.Count);
            Assert.Equal(firstItem.Id, dishesList[0].Id);
        }
    }
}