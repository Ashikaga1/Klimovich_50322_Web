using Klimovich.Controllers;
using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using Klimovich.Services;
using Microsoft.AspNetCore.Mvc;
using Klimovich.API.Data;
using NSubstitute;
using Xunit;
using Klimovich.API.Data;

namespace Klimovich.Tests
{
    public class ProductControllerTests
    {
        private  IProductService _productService;
        private  ICategoryService _categoryService;

        public ProductControllerTests()
        {
            SetupData();
        }

        [Fact]
        public async Task IndexPutsCategoriesToViewData()
        {
            var controller = new ProductController(_categoryService, _productService);

            var response = await controller.Index(null);

            var view = Assert.IsType<ViewResult>(response);
            var categories = Assert.IsType<List<Category>>(view.ViewData["categories"]);
            Assert.Equal(6, categories.Count);
            Assert.Equal("Все", view.ViewData["currentCategory"]);
        }

        [Fact]
        public async Task IndexSetsCorrectCurrentCategory()
        {
            var categories = await _categoryService.GetCategoryListAsync();
            var currentCategory = categories.Data![0];
            var controller = new ProductController(_categoryService, _productService);

            var response = await controller.Index(currentCategory.NormalizedName);

            var view = Assert.IsType<ViewResult>(response);
            Assert.Equal(currentCategory.Name, view.ViewData["currentCategory"]);
        }

        [Fact]
        public async Task IndexReturnsNotFound()
        {
            string errorMessage = "Test error";
            var categoriesResponse = new ResponseData<List<Category>>
            {
                Success = false,
                ErrorMessage = errorMessage
            };
            _categoryService.GetCategoryListAsync()
                .Returns(Task.FromResult(categoriesResponse));

            var controller = new ProductController(_categoryService, _productService);

            var response = await controller.Index(null);

            var result = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(errorMessage, result.Value!.ToString());
        }

        private void SetupData()
        {
            _categoryService = Substitute.For<ICategoryService>();
            var categoriesResponse = new ResponseData<List<Category>>
            {
                Data = new List<Category>
                {
                    new Category { Id = 1, Name = "Стартеры",       NormalizedName = "starters" },
                    new Category { Id = 2, Name = "Салаты",         NormalizedName = "salads" },
                    new Category { Id = 3, Name = "Супы",           NormalizedName = "soups" },
                    new Category { Id = 4, Name = "Основные блюда", NormalizedName = "main-dishes" },
                    new Category { Id = 5, Name = "Напитки",        NormalizedName = "drinks" },
                    new Category { Id = 6, Name = "Десерты",        NormalizedName = "desserts" }
                }
            };
            _categoryService.GetCategoryListAsync()
                .Returns(Task.FromResult(categoriesResponse));

            _productService = Substitute.For<IProductService>();

            var dishes = new List<Dish>
            {
                new Dish { Id = 1 }, new Dish { Id = 2 }, new Dish { Id = 3 },
                new Dish { Id = 4 }, new Dish { Id = 5 }
            };

            var productResponse = new ResponseData<ListModel<Dish>>
            {
                Data = new ListModel<Dish> { Items = dishes }
            };
            _productService
                .GetProductListAsync(Arg.Any<string?>(), Arg.Any<int>())
                .Returns(Task.FromResult(productResponse));
        }
    }
}