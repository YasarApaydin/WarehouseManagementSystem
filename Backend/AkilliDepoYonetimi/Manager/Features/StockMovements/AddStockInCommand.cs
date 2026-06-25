using Entity.Dtos;
using MediatR;
using Repository.Repositories;
using TS.Result;
using Entity.Enum;
using FluentValidation;


namespace Manager.Features.StockMovements;
public sealed record AddStockInCommand(StockInRequestDto Dto) : IRequest<Result<string>>;



internal sealed class AddStockInCommandHandler(IStockMovementRepository stockRepository,IProductRepository productRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<AddStockInCommand, Result<string>>
{
    public async Task<Result<string>> Handle(AddStockInCommand request, CancellationToken cancellationToken)
    {
        var product =
             await productRepository.GetByIdWithTrackingAsync(request.Dto.ProductId, cancellationToken);

        if (product is null)
        {
            return Result<string>.Failure("Ürün bulunamadı.");
        }

        product.StockQuantity += request.Dto.Quantity;

        var movement = new Entity.Entities.StockMovement
        {
            ProductId = product.Id,
            CompanyId = product.CompanyId,
            Quantity = request.Dto.Quantity,
            MovementType = StockMovementType.In
        };

        await stockRepository.AddAsync(movement, cancellationToken);

        await unitOfWorkRepository.SaveChangesAsync( cancellationToken);

        return Result<string>.Succeed("Stok girişi yapıldı.");

    }
}



public sealed class AddStockInCommandValidator : AbstractValidator<AddStockInCommand>
{
    public AddStockInCommandValidator()
    {
        RuleFor(x => x.Dto.ProductId).NotEmpty().NotNull().WithMessage("Geçerli bir ürün ID'si giriniz.");
        RuleFor(x => x.Dto.Quantity).GreaterThan(0).WithMessage("Miktar sıfırdan büyük olmalıdır.");
    }
}