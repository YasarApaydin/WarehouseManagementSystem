using Entity.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;
using TS.Result;

namespace Manager.Features.Company;
public sealed record GetAllCompanyQuery(): IRequest<Result<List<CompanyDto>>>;



internal sealed class GetAllCompanyQueryHandler(ICompanyRepository companyRepository) : IRequestHandler<GetAllCompanyQuery, Result<List<CompanyDto>>>
{
    public async Task<Result<List<CompanyDto>>> Handle(GetAllCompanyQuery request, CancellationToken cancellationToken)
    {
        var companies = await companyRepository.GetAll().ToListAsync(cancellationToken);


        var companyDtos = companies.Select(c => new CompanyDto(
            c.Id,
            c.Name
        )).ToList();


        return Result<List<CompanyDto>>.Succeed(companyDtos);
    }
}