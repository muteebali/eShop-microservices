namespace Catalog.API.Products.GetProducts
{
    public record UpdateProductsRequest(Guid Id, string Name, string Category, double Price) : ICommand<UpdateProductsResult>;

    public record UpdateProductResponse(Guid Id);

    public class UpdateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/prodcuts", async (UpdateProductsRequest request, ISender sender) =>
            {
                var command = request.Adapt<UpdateProductCommand>();

                var result = await sender.Send(command);

                var response = result.Adapt<UpdateProductResponse>();

                return response;
            })
            .WithName("UpdateProduct")
            .Produces<UpdateProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Update Prodcut")
            .WithDescription("Update Prodcut Description");
        }
    }
}
