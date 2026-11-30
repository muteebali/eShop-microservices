namespace Catalog.API.Products.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResult>;

    public record DeleteProductResult(bool IsSuccess);

    internal class DeleteProductCommandHandler
        (IDocumentSession sesion, ILogger<DeleteProductCommandHandler> logger)
        : ICommandHandler<DeleteProductCommand, DeleteProductResult>
    {
        public async Task<DeleteProductResult> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            logger.LogInformation("{Handler} started", nameof(DeleteProductCommandHandler));

            sesion.Delete<Product>(command.Id);
            await sesion.SaveChangesAsync();

            return new DeleteProductResult(true);
        }
    }
}
