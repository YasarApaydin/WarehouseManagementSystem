using Entity.Dtos;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Categories;
public sealed record UpdateCategoryCommand(UpdateCategoryRequestDto Dto) : IRequest<Result<string>>;


internal sealed class UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<UpdateCategoryCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var category = await categoryRepository.GetByIdWithTrackingAsync(dto.Id, cancellationToken);
        if (category is null)
        {
            return Result<string>.Failure("Kategori bulunamadı.");
        }
        category.Name = dto.Name;
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Kategori başarıyla güncellendi.");
    }
}

public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Dto.Id).NotEmpty().WithMessage("Kategori Id boş olamaz.");
        RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Kategori adı boş olamaz.");

        RuleFor(x => x.Dto.Name).MinimumLength(3).WithMessage("Kategori Adı En Az 3 Karakter olmalıdır.");
        RuleFor(x => x.Dto.Name).MaximumLength(50).WithMessage("Kategori Adı En Fazla 50 Karakter olmalıdır.");
        RuleFor(x => x.Dto.Name).NotEmpty().NotNull().WithMessage("Kategori Adı Boş Olamaz.");

     
    }
}