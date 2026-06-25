using FluentValidation;
using MediatR;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Company;
public sealed record SoftDeleteCompanyCommand(Guid Id):IRequest<Result<string>>;



internal sealed class SoftDeleteCompanyCommandHandler(ICompanyRepository companyRepository, IUnitOfWorkRepository unitOfWorkRepository) : IRequestHandler<SoftDeleteCompanyCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await companyRepository.GetByIdWithTrackingAsync(request.Id, cancellationToken);

        if (company is null)
        {
            return Result<string>.Failure("Şirket bulunamadı.");
        }

        company.IsDeleted = true;


        await unitOfWorkRepository.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("Şirket başarıyla silindi.");
    }
}


public sealed class SoftDeleteCompanyCommandValidator: AbstractValidator<SoftDeleteCompanyCommand>
{
    public SoftDeleteCompanyCommandValidator()
    {
        RuleFor(p => p.Id).NotEmpty().NotNull().WithMessage("Şirket Id Boş Olamaz.");
    }
}