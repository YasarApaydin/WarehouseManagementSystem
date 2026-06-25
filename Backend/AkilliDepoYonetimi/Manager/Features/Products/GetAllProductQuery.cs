using Entity.Dtos;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;
using TS.Result;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Manager.Features.Products;
public sealed record GetAllProductQuery(Guid CompanyId, int Page = 1,int PageSize = 25,string? Search = null, Guid? CategoryId = null) :IRequest<Result<PagedResult<ProductListDto>>>;


internal sealed class GetAllProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetAllProductQuery, Result<PagedResult<ProductListDto>>>
{
    public async Task<Result<PagedResult<ProductListDto>>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        var query = productRepository.Where(x => x.CompanyId == request.CompanyId ).Include(x => x.Category) .AsQueryable();

        

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(x => x.ProductName.Contains(request.Search));
        }

     

        if (request.CategoryId.HasValue)
        {
            query = query.Where(x =>x.CategoryId == request.CategoryId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var products = await query
            .OrderBy(x => x.ProductName)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new ProductListDto(
                x.Id,
                x.CategoryId,
                x.Category.Name,
                x.ProductName,
                x.Barcode,
                x.Price,
                x.StockQuantity,
                x.Description
            ))
            .ToListAsync(cancellationToken);

        var response = new PagedResult<ProductListDto>
        {
            Data = products,
            TotalCount = totalCount,
            
            Page = request.Page,
            PageSize = request.PageSize,
            TotalPages = (int)Math.Ceiling(
                totalCount / (double)request.PageSize)
        };

        return Result<PagedResult<ProductListDto>>.Succeed(response);
    }
}








public sealed class GetAllProductQueryValidator : AbstractValidator<GetAllProductQuery>
{
    public GetAllProductQueryValidator()
    {
        RuleFor(p => p.CompanyId).NotNull().NotEmpty().WithMessage("Şirket Id Boş Olamaz.");
        RuleFor(x => x.Page).GreaterThan(0).WithMessage("Sayfa numarası 1'den küçük olamaz.");

        RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("Sayfa boyutu 1'den küçük olamaz.");

        RuleFor(x => x.PageSize).LessThanOrEqualTo(25).WithMessage("En fazla 25 kayıt getirilebilir.");
    }
}