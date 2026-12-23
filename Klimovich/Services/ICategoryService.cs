using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;

namespace Klimovich.Services
{
    public interface ICategoryService
    {
        Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}