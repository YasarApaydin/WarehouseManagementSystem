using Entity.Dtos;
using Entity.Events;
using Entity.Mappings;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;
namespace Manager.Features.Products;
public sealed record UpdateProductCommand(UpdateProductRequestDto Dto):IRequest<Result<string>>;


internal sealed class UpdateProductCommandHandler(IProductRepository productRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<UpdateProductCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var product = await productRepository.GetByIdWithTrackingAsync(dto.Id, cancellationToken);

        if (product is null )
        {
            return Result<string>.Failure("Ürün bulunamadı.");
        }

      
        product.ApplyUpdate(dto);


        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);
      

        return Result<string>.Succeed("Ürün başarıyla güncellendi.");
    }
}


public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(p => p.Dto.Id).NotNull().NotEmpty().WithMessage("Ürün Id Boş Olamaz.");
        RuleFor(p => p.Dto.CompanyId).NotNull().NotEmpty().WithMessage("Şirket Id Boş Olamaz.");
       
    }
}