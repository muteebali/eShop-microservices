using BuildingBlocks.CQRS;
using Catalog.API.Models;
using Marten;

namespace Catalog.API.Products.CreateProduct
{
    public record CreateProductCommand(string Name, string Description, double Price, List<string> Categories)
        : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);

    internal class CreateProductHandler(IDocumentSession session)
        : ICommandHandler<CreateProductCommand, CreateProductResult>

    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {
            //create product entity from command object
            var product = new Product
            {
                Name=command.Name,
                Price=command.Price,
                Description = command.Description,
                Categories = command.Categories,
            };

            session.Store(product);
            await session.SaveChangesAsync();

            //return result
            return new CreateProductResult(product.Id);
        }
    }
}
