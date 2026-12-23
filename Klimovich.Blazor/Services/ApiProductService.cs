using Klimovich.Domain.Entities;
using Klimovich.Domain.Models;
using System.Net.Http.Json;

namespace Klimovich.Blazor.Services
{
    public class ApiProductService : IProductService<Dish>
    {
        private readonly HttpClient _http;
        private List<Dish>? _dishes;
        private int _currentPage = 1;
        private int _totalPages = 1;

        public ApiProductService(HttpClient http)
        {
            _http = http;
        }

        public IEnumerable<Dish>? Products => _dishes;
        public int CurrentPage => _currentPage;
        public int TotalPages => _totalPages;

        public event Action? ListChanged;

        public async Task GetProducts(int pageNo = 1, int pageSize = 3)
        {
            var uri = _http.BaseAddress!.AbsoluteUri;
            var queryData = new Dictionary<string, string>
            {
                ["pageNo"] = pageNo.ToString(),
                ["pageSize"] = pageSize.ToString()
            };
            var query = QueryString.Create(queryData);

            var result = await _http.GetAsync(uri + query.Value);

            if (result.IsSuccessStatusCode)
            {
                var responseData = await result.Content
                    .ReadFromJsonAsync<ResponseData<ListModel<Dish>>>();

                _currentPage = responseData!.Data!.CurrentPage;
                _totalPages = responseData.Data.TotalPages;
                _dishes = responseData.Data.Items;
                ListChanged?.Invoke();
            }
            else
            {
                _dishes = null;
                _currentPage = 1;
                _totalPages = 1;
                ListChanged?.Invoke();
            }
        }
    }
}