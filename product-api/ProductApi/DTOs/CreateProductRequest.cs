namespace ProductApi.DTOs;

public class CreateProductRequest
{
    public string Name { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }
}