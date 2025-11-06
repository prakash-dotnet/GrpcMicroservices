+------------------+        gRPC Call       +------------------+
|  OrderService    | ---------------------> |  ProductService  |
|  (Web API + gRPC client) |                |  (gRPC Server)   |
|  Places orders using     |                | Provides product |
|  Product data            |                |  information     |
+------------------+       <--------------- +------------------+

This example demonstrates a simple interaction between an OrderService
and a ProductService using gRPC. The OrderService acts as a client that 
makes gRPC calls to the ProductService, which serves as the server
providing product information.

To run this example, follow these steps:

1. Start the ProductService gRPC server:
   - Navigate to the ProductService project directory.
   - Run the server using your preferred method (e.g., `dotnet run`).

2. Start the OrderService Web API:
   - Navigate to the OrderService project directory.
   - Run the Web API using your preferred method (e.g., `dotnet run`).

3. Use a tool like Postman or curl to place an order via the OrderService API.
   - Example endpoint: `POST http://localhost:5008/api/orders/1`
   - Include product IDs in the request body to fetch product details from the ProductService.

4. Observe the gRPC calls being made from the OrderService to 
   the ProductService and the responses returned.

5. Review the logs/output in both services to see the interaction details.

