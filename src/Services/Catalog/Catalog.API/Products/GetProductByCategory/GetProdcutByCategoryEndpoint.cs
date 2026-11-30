namespace Catalog.API.Products.GetProductByCategory
{
    public record GetProductByCategoryResponse(IEnumerable<Product> Product); 
    public class GetProdcutByCategoryEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products/catergory/{category}",
                async (string category, ISender sender) =>
                {
                    var result =await sender.Send(new GetProductByCategoryQuery(category));

                    var response = result.Adapt<GetProductByCategoryResponse>();

                    return Results.Ok(response);
                }).WithName("GetProductByCategory")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Product By Category")
            .WithDescription("Get Prodcut By Category"); 
        }
    }
}
