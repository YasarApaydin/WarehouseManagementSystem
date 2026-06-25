using Controller.Abstractions;
using Entity.Dtos;
using Manager.Features.StockMovements;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Repository.Repositories;

namespace Controller.Controllers;
public sealed class StockMovementController : ApiController
{
    private readonly IProductRepository productRepository;
        private readonly ICompanyRepository companyRepository;
    public StockMovementController(IMediator mediator, IProductRepository productRepository, ICompanyRepository companyRepository) : base(mediator)
    {
        this.productRepository = productRepository;
        this.companyRepository = companyRepository;
    }

    [HttpPost("stock-in")]
    public async Task<IActionResult> StockIn([FromBody] StockInRequestDto dto, CancellationToken cancellationToken)
    {
        if (dto.CompanyId == Guid.Empty)
        {
         return BadRequest("CompanyId zorunludur.");
        }
           

        var companyExists = await companyRepository.AnyAsync( x => x.Id == dto.CompanyId , cancellationToken);

        if (!companyExists)
        {
            return Forbid();
        }

        var product = await productRepository.GetByIdAsync( dto.ProductId, cancellationToken);

        if (product is null)
        {
         return NotFound();
        }
            

        if (product.CompanyId != dto.CompanyId)
        {
            return Forbid();
        }
          

        var result = await mediator.Send( new AddStockInCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
        {
            return BadRequest(result.ErrorMessages);
        }


        return Ok(result);
    }










    [HttpPost("stock-out")]
    public async Task<IActionResult> StockOut([FromBody] StockOutRequestDto dto,CancellationToken cancellationToken)
    {
        if (dto.CompanyId == Guid.Empty)
        {
     return BadRequest("CompanyId zorunludur.");
        }
        

        var companyExists = await companyRepository.AnyAsync(x => x.Id == dto.CompanyId ,cancellationToken);

        if (!companyExists)
        {
            return Forbid();
        }

        var product = await productRepository.GetByIdAsync(dto.ProductId,cancellationToken);

        if (product is null)
        {
          return NotFound();
        }
            

        if (product.CompanyId != dto.CompanyId)
        {
          return Forbid();
        }
           

        var result = await mediator.Send(new AddStockOutCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
        {
            return BadRequest(result.ErrorMessages);
        }
           

        return Ok(result);
    }
}














