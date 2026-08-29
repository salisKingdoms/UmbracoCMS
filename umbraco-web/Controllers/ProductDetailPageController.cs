using Microsoft.AspNetCore.Mvc;
using Umbraco.Models;
using Umbraco.Services;

namespace Umbraco.Controllers;

public class ProductDetailPageController : Controller
{
    private readonly ProductService _productService;

    public ProductDetailPageController(ProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("/products-page/{id:guid}")]
    public IActionResult Detail(Guid id)
    {
        var product = _productService
            .GetProductByIdAsync(id)
            .GetAwaiter()
            .GetResult();

        if (product == null)
        {
            return NotFound();
        }

        var viewModel = new ProductDetailPageViewModel
        {
            Product = product,
            ProductApiError = false,
            ProductsPageUrl = "/"
        };

        return View("ProductDetailPage", viewModel);
    }
}