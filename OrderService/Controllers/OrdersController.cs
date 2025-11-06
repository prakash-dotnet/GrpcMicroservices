using Grpc.Net.Client;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductService;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet("{productId}")]
        public async Task<IActionResult> PlaceOrder(int productId)
        {
            using var channel = GrpcChannel.ForAddress("https://localhost:7069"); // ProductService URL
            var client = new ProductGrpc.ProductGrpcClient(channel);

            try
            {
                var response = await client.GetProductByIdAsync(new ProductRequest { Id = productId });
                var product = response.Product;

                var orderDetails = new
                {
                    OrderId = Guid.NewGuid(),
                    ProductName = product.Name,
                    ProductPrice = product.Price,
                    Status = "Order Placed Successfully"
                };

                return Ok(orderDetails);
            }
            catch (Grpc.Core.RpcException ex)
            {
                return NotFound($"Error fetching product: {ex.Status.Detail}");
            }
        }
    }
}
