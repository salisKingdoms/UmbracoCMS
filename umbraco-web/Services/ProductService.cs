using System.Net.Http.Json;
using Umbraco.Models;

namespace Umbraco.Services;

public class ProductService
{
    private readonly HttpClient _httpClient;

    public ProductService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProductApiResult> GetProductsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Products");

            if (!response.IsSuccessStatusCode)
            {
                return new ProductApiResult
                {
                    Success = false
                };
            }

            var products = await response.Content
                .ReadFromJsonAsync<List<ProductDto>>();

            return new ProductApiResult
            {
                Success = true,
                Products = products ?? []
            };
        }
        catch (HttpRequestException)
        {
            return new ProductApiResult
            {
                Success = false
            };
        }
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.GetAsync($"api/Products/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<ProductDto>();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}