using Umbraco.Cms.Core.Models.PublishedContent;

namespace Umbraco.Models;

public class ProductDetailPageViewModel
{
    public ProductDto? Product { get; set; }

    public bool ProductApiError { get; set; }
    
    public string ProductsPageUrl { get; set; } = "/";
}