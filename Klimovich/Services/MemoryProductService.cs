using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using Microsoft.Extensions.Configuration;
using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;


namespace Klimovich.Services
{
    public class MemoryProductService : IProductService
    {
        private  IConfiguration _config;
        private  List<Dish> _dishes = new();
        private  List<Category> _categories = new();

        public MemoryProductService(IConfiguration config, ICategoryService categoryService)
        {
            _config = config;
            _categories = categoryService.GetCategoryListAsync().Result.Data!;
            SetupData();
        }

        private void SetupData()
        {
            _dishes = new List<Dish>
            {
                new Dish { Id = 1, Name = "Суп-харчо",
                    Description = "Очень острый, невкусный",
                    Calories = 200, Image = "Images/soup1.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "soups")!.Id },
                new Dish { Id = 2, Name = "Борщ",
                    Description = "Много сала, без сметаны",
                    Calories = 330, Image = "Images/soup2.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "soups")!.Id },
                new Dish { Id = 3, Name = "Цезарь",
                    Description = "С курицей и сухариками",
                    Calories = 250, Image = "Images/salad1.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "salads")!.Id },
                new Dish { Id = 4, Name = "Кола",
                    Description = "Холодная, 500 мл",
                    Calories = 150, Image = "Images/drink1.jpg",
                    CategoryId = _categories.Find(c => c.NormalizedName == "drinks")!.Id }
            };
        }


        public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            int? categoryId = null;
            if (categoryNormalizedName != null)
                categoryId = _categories
                    .Find(c => c.NormalizedName == categoryNormalizedName)?.Id;

            var data = _dishes
                .Where(d => categoryId == null || d.CategoryId == categoryId)
                .ToList();

            int pageSize = _config.GetSection("ItemsPerPage").Get<int>();
            if (pageSize < 1) pageSize = 3;

            int totalPages = data.Count == 0
                ? 1
                : (int)Math.Ceiling(data.Count / (double)pageSize);

            if (pageNo < 1) pageNo = 1;
            if (pageNo > totalPages) pageNo = totalPages;

            var listData = new ListModel<Dish>
            {
                Items = data.Skip((pageNo - 1) * pageSize).Take(pageSize).ToList(),
                CurrentPage = pageNo,
                TotalPages = totalPages
            };

            var result = new ResponseData<ListModel<Dish>> { Data = listData };

            if (data.Count == 0)
            {
                result.Success = false;
                result.ErrorMessage = "Нет объектов в выбранной категории";
            }
            return Task.FromResult(result);
        }

        public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
            => throw new NotImplementedException();
        public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
            => throw new NotImplementedException();
        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
            => throw new NotImplementedException();
        public Task DeleteProductAsync(int id)
            => throw new NotImplementedException();
    }
}