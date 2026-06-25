using Entity.Dtos;
using Entity.Entities;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;


namespace Manager.Features.Categories;
public sealed record AddCategoryCommand(CreateCategoryRequestDto Dto):IRequest<Result<string>>;



internal sealed class AddCategoryCommandHandler(ICategoryRepository categoryRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<AddCategoryCommand, Result<string>>
{
    public async Task<Result<string>> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
    {
        var isExist = await categoryRepository.AnyAsync(x => x.Name.ToLower() == request.Dto.Name.ToLower(),cancellationToken);

        if (isExist)
        {
            return Result<string>.Failure("Bu kategori zaten mevcut.");
        }

        var category = new Entity.Entities.Category
        {
            Name = request.Dto.Name
        };

        await categoryRepository.AddAsync(category, cancellationToken);
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("Kategori başarıyla oluşturuldu.");
    }
}


public sealed class AddCategoryCommandValidator: AbstractValidator<AddCategoryCommand>
{
    public AddCategoryCommandValidator()
    {
 RuleFor(x => x.Dto.Name).NotEmpty().WithMessage("Kategori adı boş olamaz.").MaximumLength(100).WithMessage("Kategori adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Dto.Name).MinimumLength(3).WithMessage("En Az 3 Karekterden Oluşmalıdır.");
        RuleFor(x => x.Dto.Name).MaximumLength(50).WithMessage("En fazla 50 Karekterden Oluşmalıdır.");
    }
}