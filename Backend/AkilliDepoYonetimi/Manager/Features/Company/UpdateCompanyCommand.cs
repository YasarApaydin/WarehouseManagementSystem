using Entity.Dtos;
using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Company;
public sealed record UpdateCompanyCommand(UpdateCompanyRequestDto Dto): IRequest<Result<string>>;





internal sealed class UpdateCompanyCommandHandler(ICompanyRepository companyRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<UpdateCompanyCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        var company = await companyRepository.GetByIdWithTrackingAsync(dto.Id, cancellationToken);
        if (company is null)
        {
            return Result<string>.Failure("Şirket bulunamadı.");
        }
        company.Name = dto.CompanyName;
        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Şirket başarıyla güncellendi.");
    }
}


public sealed class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(c => c.Dto.Id).NotNull().NotEmpty().WithMessage("Şirket Id Boş Olamaz.");
        RuleFor(x => x.Dto.CompanyName).NotEmpty().NotNull().WithMessage("Şirket Adı Boş Olamaz.");
        RuleFor(p => p.Dto.CompanyName).MinimumLength(3).WithMessage("Şirket Adı En Az 3 Karakter Olmalıdır.");
        RuleFor(p => p.Dto.CompanyName).MaximumLength(50).WithMessage("Şirket Adı En Fazla 50 Karakter Olmalıdır.");
    }
}

