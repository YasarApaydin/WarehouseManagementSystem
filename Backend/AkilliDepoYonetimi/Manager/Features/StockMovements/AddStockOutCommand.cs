using Entity.Dtos;
using Entity.Enum;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.StockMovements;
public sealed record AddStockOutCommand(StockOutRequestDto Dto) : IRequest<Result<string>>;



internal sealed class AddStockOutCommandHandler(IStockMovementRepository stockMovementRepository,IProductRepository productRepository  , IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<AddStockOutCommand, Result<string>>
{
    public async Task<Result<string>> Handle(AddStockOutCommand request, CancellationToken cancellationToken)
    {
        var product =
          await productRepository.GetByIdWithTrackingAsync(request.Dto.ProductId,cancellationToken);

        if (product is null)
        {
            return Result<string>.Failure("Ürün bulunamadı.");
        }

        if (product.StockQuantity < request.Dto.Quantity)
        {
            return Result<string>.Failure("Yetersiz stok.");
        }

        product.StockQuantity -= request.Dto.Quantity;

        var movement = new Entity.Entities.StockMovement
        {
            ProductId = product.Id,
            CompanyId = product.CompanyId,
            Quantity = request.Dto.Quantity,
            MovementType = StockMovementType.Out
        };

        await stockMovementRepository.AddAsync( movement, cancellationToken);

        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("Stok çıkışı yapıldı.");
    }
}




public sealed class AddStockOutCommandValidator : AbstractValidator<AddStockOutCommand>
{
    public AddStockOutCommandValidator()
    {
        RuleFor(x => x.Dto.ProductId).NotEmpty().NotNull().WithMessage("Geçerli bir ürün ID'si giriniz.");
        RuleFor(x => x.Dto.Quantity).GreaterThan(0).WithMessage("Miktar sıfırdan büyük olmalıdır.");
    }
}
