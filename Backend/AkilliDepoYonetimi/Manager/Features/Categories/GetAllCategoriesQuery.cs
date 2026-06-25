using Entity.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Categories;
public sealed record GetAllCategoriesQuery(): IRequest<Result<List<CategoryDto>>>;


internal sealed class GetAllCategoriesQueryHandler(ICategoryRepository categoryRepository) : IRequestHandler<GetAllCategoriesQuery, Result<List<CategoryDto>>>
{
    public async Task<Result<List<CategoryDto>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await categoryRepository.GetAll().ToListAsync(cancellationToken);

        var categoryDto = categories.Select(c => new CategoryDto(
                c.Id,
                c.Name)).ToList();

        return Result<List<CategoryDto>>.Succeed(categoryDto);
    }
}
