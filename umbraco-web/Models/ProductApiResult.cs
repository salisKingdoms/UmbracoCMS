namespace Umbraco.Models;

public class ProductApiResult
{
    public List<ProductDto> Products { get; set; } = [];

    public bool Success { get; set; }
}