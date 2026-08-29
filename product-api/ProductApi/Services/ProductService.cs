using ProductApi.DTOs;
using ProductApi.Models;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Product> CreateAsync(CreateProductRequest request)
    {
        var existing = await _repository.GetBySkuAsync(request.Sku);

        if (existing is not null)
        {
            throw new InvalidOperationException(
                $"SKU '{request.Sku}' already exists."
            );
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Sku = request.Sku,
            Description = request.Description,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };


        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        return product;
    }

    public async Task<bool> UpdateAsync(Guid id, Product product)
    {
        var existingProduct = await _repository.GetByIdAsync(id);

        if (existingProduct is null)
        {
            return false;
        }

        // Check SKU kalau SKU diubah
        if (!string.Equals(
                existingProduct.Sku,
                product.Sku,
                StringComparison.OrdinalIgnoreCase))
        {
            var skuExists = await _repository.GetBySkuAsync(product.Sku);

            if (skuExists is not null && skuExists.Id != id)
            {
                throw new InvalidOperationException(
                    $"Product with SKU '{product.Sku}' already exists."
                );
            }
        }

        existingProduct.Name = product.Name;
        existingProduct.Sku = product.Sku;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(existingProduct);
        await _repository.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existingProduct = await _repository.GetByIdAsync(id);

        if (existingProduct is null)
        {
            return false;
        }

        await _repository.DeleteAsync(existingProduct);
        await _repository.SaveChangesAsync();

        return true;
    }

    // update/delete nanti kita lengkapi
}