using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Web.Common.Controllers;
using Umbraco.Models;
using Umbraco.Services;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Umbraco.Cms.Core.Web;

namespace Umbraco.Controllers;

public class ProductsPageController : RenderController
{
    private readonly ProductService _productService;

    public ProductsPageController(
        ILogger<ProductsPageController> logger,
        ICompositeViewEngine compositeViewEngine,
        IUmbracoContextAccessor umbracoContextAccessor,
        ProductService productService)
        : base(logger, compositeViewEngine, umbracoContextAccessor)
    {
        _productService = productService;
    }

    public override IActionResult Index()
    {
        var result  = _productService
            .GetProductsAsync()
            .GetAwaiter()
            .GetResult();

        var viewModel = new ProductsPageViewModel
        {
            Content = CurrentPage,
            Products = result.Products,
            ProductsApiError = !result.Success
        };

        return CurrentTemplate(viewModel);
    }
}