using Entity.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Products;
public sealed record GetProductQuery(Guid Id, Guid CompanyId):IRequest<Result<ProductDto>>;


internal sealed class GetProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetProductQuery, Result<ProductDto>>
{
    public async Task<Result<ProductDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await productRepository.Where(p => p.Id == request.Id && p.CompanyId == request.CompanyId).Include(p => p.Category).FirstOrDefaultAsync(cancellationToken);

        if (product is null)
        {
       return Result<ProductDto>.Failure("Ürün bulunamadı.");
        }
     

        var dto = new ProductDto(
          product.Id,
          product.ProductName,         
          product.Barcode,
          product.Description,
          product.Price,
          product.StockQuantity,
          product.Category.Name
        );

        return Result<ProductDto>.Succeed(dto);
    }
}


public sealed class GetProductQueryValidator : AbstractValidator<GetProductQuery>
{
    public GetProductQueryValidator()
    {
        RuleFor(p => p.Id).NotNull().NotEmpty().WithMessage("Ürün Id Boş Olamaz.");
      
    }
}