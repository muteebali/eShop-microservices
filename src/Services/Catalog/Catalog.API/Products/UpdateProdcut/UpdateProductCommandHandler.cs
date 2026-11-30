using Marten.Linq.SoftDeletes;

namespace Catalog.API.Products.GetProducts
{
    public record UpdateProductCommand(Guid Id, string Name, string Category, string Description, double Price) : ICommand<UpdateProductsResult>;

    public record UpdateProductsResult(Guid Id);

    internal class UpdateProductsQueryHandler(IDocumentSession session, ILogger<GetProductsQueryHandler> logger)
        : ICommandHandler<UpdateProductCommand, UpdateProductsResult>
    {
        public async Task<UpdateProductsResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            logger.LogInformation($"{0} started", nameof(UpdateProductsQueryHandler));

            var product = await session.LoadAsync<Product>(command.Id, cancellationToken);

            if (product is null)
            {
                throw new ProductNotFoundException();
            }

            product.Name = command.Name;
            product.Categories = [command.Category];
            product.Price = command.Price;
            product.Description = command.Description;

            session.Update(product);
            await session.SaveChangesAsync();

            return new UpdateProductsResult(product.Id);
        }
    }
}
