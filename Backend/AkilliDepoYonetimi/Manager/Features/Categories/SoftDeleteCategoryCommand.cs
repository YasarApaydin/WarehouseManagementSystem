using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Categories;
public sealed record SoftDeleteCategoryCommand(Guid Id):IRequest<Result<string>>;


internal sealed class SoftDeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<SoftDeleteCategoryCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await categoryRepository.GetByIdWithTrackingAsync(request.Id, cancellationToken);

        if(category is null)
        {
            return Result<string>.Failure("Ürün bulunamadı.");
        }

        category.IsDeleted = true;
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("KategoriBaşarıyla Silindi.");
    }
}

public sealed class SoftDeleteCategoryCommandValidator: AbstractValidator<SoftDeleteCategoryCommand>
{
    public SoftDeleteCategoryCommandValidator()
    {
        RuleFor(p => p.Id).NotEmpty().NotNull().WithMessage("Kategori Id Boş Olamaz.");
    }
}
