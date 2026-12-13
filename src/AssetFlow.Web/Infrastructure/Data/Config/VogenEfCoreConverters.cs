using AssetFlow.Web.Domain.CartAggregate;
using AssetFlow.Web.Domain.GuestUserAggregate;
using AssetFlow.Web.Domain.OrderAggregate;
using AssetFlow.Web.Domain.ProductAggregate;
using Vogen;

namespace AssetFlow.Web.Infrastructure.Data.Config;

[EfCoreConverter<ProductId>]
[EfCoreConverter<CartId>]
[EfCoreConverter<CartItemId>]
[EfCoreConverter<GuestUserId>]
[EfCoreConverter<OrderId>]
[EfCoreConverter<OrderItemId>]
[EfCoreConverter<Quantity>]
[EfCoreConverter<Price>]
internal partial class VogenEfCoreConverters;
