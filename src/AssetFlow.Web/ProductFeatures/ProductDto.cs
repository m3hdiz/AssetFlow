using AssetFlow.Web.Domain.ProductAggregate;

namespace AssetFlow.Web.ProductFeatures;
public record ProductDto(ProductId Id, string Name, decimal UnitPrice);
