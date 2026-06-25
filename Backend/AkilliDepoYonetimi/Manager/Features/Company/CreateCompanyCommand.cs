using Entity.Dtos;
using Entity.Entities;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Company;
public sealed record CreateCompanyCommand(CreateCompanyRequestDto Dto):IRequest<Result<string>>;



internal sealed class CreateCompanyCommandHandler(ICompanyRepository companyRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<CreateCompanyCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var isCheck = await companyRepository.AnyAsync(p => p.Name.ToLower() == request.Dto.CompanyName.ToLower() && !p.IsDeleted, cancellationToken);
        if (isCheck)
        {
            return Result<string>.Failure("Bu Şirket Zaten Mevcut.");
        }
        var company = new Entity.Entities.Company
        {
            Name = request.Dto.CompanyName
            
        };
        await companyRepository.AddAsync(company, cancellationToken);
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Şirket Başarıyla Oluşturuldu.");
    }
}


public sealed class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(p => p.Dto.CompanyName).NotNull().NotEmpty().WithMessage("Şirket Adı Boş Olmaz.");

        RuleFor(p => p.Dto.CompanyName).MinimumLength(3).WithMessage("Şirket Adı En Az 3 Karakter Olmalıdır.");
        RuleFor(p => p.Dto.CompanyName).MaximumLength(50).WithMessage("Şirket Adı En Fazla 50 Karakter Olmalıdır.");
    }

}
