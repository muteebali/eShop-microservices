namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductRequest(string Name, string Description, double Price, List<string> Categories);
    public record CreateProductResponse(Guid Id);
    public class CreateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/products",
                async (CreateProductRequest request, ISender sender) =>
            {
                var command = request.Adapt<CreateProductCommand>();

                var response = await sender.Send(command);

                return Results.Created($"/products/{response.Id}", response.Adapt<CreateProductResult>());
            })
            .WithName("CreateProduct")
            .Produces<CreateProductResult>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithDescription("Creates a new product");
        }
    }
}
