using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using System.Net.Http.Json;

namespace Klimovich.Services
{
    public class ApiCategoryService : ICategoryService
    {
        private readonly HttpClient _httpClient;

        public ApiCategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var result = await _httpClient.GetAsync(_httpClient.BaseAddress);
            if (result.IsSuccessStatusCode)
            {
                var data = await result.Content
                    .ReadFromJsonAsync<ResponseData<List<Category>>>();
                return data ?? new ResponseData<List<Category>>
                { Success = false, ErrorMessage = "Ошибка чтения API" };
            }

            return new ResponseData<List<Category>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
        }
    }
}