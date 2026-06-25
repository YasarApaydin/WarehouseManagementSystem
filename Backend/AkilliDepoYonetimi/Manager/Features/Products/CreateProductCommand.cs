using Entity.Dtos;
using Entity.Entities;
using Entity.Events;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Products;
public sealed record CreateProductCommand(CreateProductRequestDto Dto) :IRequest<Result<string>>;


internal sealed class CreateProductCommandHandler(IProductRepository productRepository, IMediator mediator, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<CreateProductCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var isCheck = await productRepository.AnyAsync(p => p.ProductName.ToLower() == request.Dto.ProductName.ToLower() && !p.IsDeleted, cancellationToken);

        if (isCheck)
        {
            return Result<string>.Failure("Bu Ürün Zaten Mevcut.");
        }




        var product = new Product
        {
            ProductName = request.Dto.ProductName,
            Description = request.Dto.Description,
            Barcode = request.Dto.Barcode,
            Price = request.Dto.Price,
            CategoryId = request.Dto.CategoryId,
            CompanyId = request.Dto.CompanyId,
            StockQuantity = 0

        };

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        await mediator.Publish(new ProductCreatedEvent(product.Id, product.CompanyId, request.Dto.StockQuantity),cancellationToken);
        return Result<string>.Succeed("Ürün Başarıyla Oluşturuldu.");
    }
}





public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(p => p.Dto.ProductName).NotNull().NotEmpty().WithMessage("Ürün Adı Boş Olamaz.");

        RuleFor(p => p.Dto.ProductName).MinimumLength(3).WithMessage("Ürün Adı En az 3 Karakter Olmalıdır.");
        RuleFor(p => p.Dto.ProductName).MaximumLength(50).WithMessage("Ürün Adı En Fazla 50 Karakter Olmalıdır.");
        RuleFor(p => p.Dto.Price).NotNull().NotEmpty().WithMessage("Ürün Fiyatı Boş Olamaz.");

        RuleFor(p => p.Dto.Barcode).NotNull().NotEmpty().WithMessage("Ürün Barcodu Boş Olamaz.");

        RuleFor(p => p.Dto.Price).GreaterThan(0).WithMessage("Ürün Fiyatı 0 Olamaz.");

        RuleFor(p => p.Dto.StockQuantity).NotNull().NotEmpty().WithMessage("Ürün Stock Boş Olamaz.");

        RuleFor(p => p.Dto.StockQuantity).GreaterThan(0).WithMessage("Ürün Miktarı 0 Olamaz.");

        
        RuleFor(p => p.Dto.Description).NotNull().NotEmpty().WithMessage("Ürün Acıklaması Boş Olamaz.");
        RuleFor(p => p.Dto.Description).MinimumLength(5).WithMessage("Ürün Acıklaması 5 Karakterden Az Olamaz.");
        RuleFor(p => p.Dto.Description).MaximumLength(100).WithMessage("Ürün Acıklaması En Fazla 100 Karakter olmalıdır.");
    }
}