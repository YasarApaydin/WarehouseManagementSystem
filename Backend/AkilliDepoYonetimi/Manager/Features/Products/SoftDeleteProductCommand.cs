using Entity.Dtos;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Products;
public sealed record SoftDeleteProductCommand(Guid Id, Guid CompanyId):IRequest<Result<string>>;


internal sealed class SoftDeleteProductCommandHandler(IProductRepository productRepository,IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<SoftDeleteProductCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdWithTrackingAsync(request.Id, cancellationToken);

        if (product is null)
        {
            return Result<string>.Failure("Ürün bulunamadı.");
        }

        product.IsDeleted = true;


        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("Ürün başarıyla silindi.");
    }
}



public sealed class SoftDeleteProductCommandValidator : AbstractValidator<SoftDeleteProductCommand>
{
    public SoftDeleteProductCommandValidator()
    {
        RuleFor(p => p.Id).NotNull().NotEmpty().WithMessage("Ürün Id Boş Olamaz.");
    }
}