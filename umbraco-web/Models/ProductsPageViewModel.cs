using Umbraco.Cms.Core.Models.PublishedContent;

namespace Umbraco.Models;

public class ProductsPageViewModel
{
    public IPublishedContent Content { get; set; } = default!;

    public List<ProductDto> Products { get; set; } = [];

    public bool ProductsApiError { get; set; }
}