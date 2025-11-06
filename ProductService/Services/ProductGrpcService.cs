using Grpc.Core;
using ProductService;

namespace ProductService.Services
{
    public class ProductGrpcService : ProductGrpc.ProductGrpcBase
    {
        private static readonly List<Product> _products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 80000 },
            new Product { Id = 2, Name = "Keyboard", Price = 1500 },
            new Product { Id = 3, Name = "Mouse", Price = 999 }
        };

        public override Task<ProductResponse> GetProductById(ProductRequest request, ServerCallContext context)
        {
            var product = _products.FirstOrDefault(p => p.Id == request.Id);

            if (product == null)
                throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));

            return Task.FromResult(new ProductResponse { Product = product });
        }
    }
}
