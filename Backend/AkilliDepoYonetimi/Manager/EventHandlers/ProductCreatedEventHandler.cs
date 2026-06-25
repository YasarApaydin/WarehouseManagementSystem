using Entity.Entities;
using Entity.Events;
using MediatR;
using Repository.Repositories;
using Entity.Enum;

namespace Manager.EventHandlers;
public sealed class ProductCreatedEventHandler(IStockMovementRepository stockMovementRepository,IProductRepository productRepository, IUnitOfWorkRepository unitOfWorkRepository) : INotificationHandler<ProductCreatedEvent>
{
    public async Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
       
        if (notification.InitialStock <= 0)
        {
           return;
        }
        var product = await productRepository.GetByIdWithTrackingAsync( notification.ProductId, cancellationToken);

        if (product is null)
        {
            return;
        }

        product.StockQuantity += notification.InitialStock;

        var stockMovement = new StockMovement
        {
            ProductId = notification.ProductId,
           CompanyId = notification.CompanyId,
            Quantity = notification.InitialStock,
            MovementType = StockMovementType.In
        };

        await stockMovementRepository.AddAsync(stockMovement, cancellationToken);
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);
    }
}