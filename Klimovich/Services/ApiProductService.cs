using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;

namespace Klimovich.Services
{
    public class ApiProductService : IProductService
    {
        private readonly HttpClient _httpClient;

        public ApiProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(
            string? categoryNormalizedName, int pageNo = 1)
        {
            var queryData = new Dictionary<string, string>
            {
                ["pageNo"] = pageNo.ToString()
            };
            if (!string.IsNullOrEmpty(categoryNormalizedName))
                queryData["category"] = categoryNormalizedName;

            var query = QueryString.Create(queryData);
            var result = await _httpClient.GetAsync(_httpClient.BaseAddress + query.Value);

            if (result.IsSuccessStatusCode)
            {
                var data = await result.Content
                    .ReadFromJsonAsync<ResponseData<ListModel<Dish>>>();
                return data ?? new ResponseData<ListModel<Dish>>
                { Success = false, ErrorMessage = "Ошибка чтения API" };
            }

            return new ResponseData<ListModel<Dish>>
            { Success = false, ErrorMessage = "Ошибка чтения API" };
        }

        public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
        {
            var url = _httpClient.BaseAddress!.ToString().TrimEnd('/') + "/" + id;
            var result = await _httpClient.GetAsync(url);
            if (result.IsSuccessStatusCode)
            {
                var data = await result.Content.ReadFromJsonAsync<ResponseData<Dish>>();
                return data ?? new ResponseData<Dish>
                { Success = false, ErrorMessage = "Ошибка чтения API" };
            }
            return new ResponseData<Dish>
            { Success = false, ErrorMessage = $"Ошибка чтения API: {result.StatusCode}" };
        }

        public Task UpdateProductAsync(int id, Dish product, IFormFile? formFile)
            => throw new NotImplementedException();
        public Task DeleteProductAsync(int id)
            => throw new NotImplementedException();

        public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
        {
            var responseData = new ResponseData<Dish>();


            var response = await _httpClient.PostAsJsonAsync(_httpClient.BaseAddress, product);
            if (!response.IsSuccessStatusCode)
            {
                responseData.Success = false;
                responseData.ErrorMessage = $"Не удалось создать объект: {response.StatusCode}";
                return responseData;
            }


            if (formFile != null)
            {
                var dish = await response.Content.ReadFromJsonAsync<Dish>();
                var request = new HttpRequestMessage
                {
                    Method = HttpMethod.Post,
                    RequestUri = new Uri($"{_httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')}/{dish!.Id}")
                };

                var content = new MultipartFormDataContent();
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "image", formFile.FileName);
                request.Content = content;

                response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    responseData.Success = false;
                    responseData.ErrorMessage = $"Не удалось сохранить изображение: {response.StatusCode}";
                }
            }


            return responseData;
        }
    }
}