using Controller.Abstractions;
using Entity.Dtos;
using Manager.Features.Products;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Repository.Repositories;

namespace Controller.Controllers;
public sealed class ProductController : ApiController
{
    private readonly ICompanyRepository companyRepository;
    private readonly IProductRepository productRepository;
    public ProductController(IMediator mediator, ICompanyRepository companyRepository,IProductRepository productRepository) : base(mediator)
    {
        this.companyRepository = companyRepository;
        this.productRepository = productRepository;
    }


    [HttpPost()]
    public async Task<IActionResult> Create([FromBody] CreateProductRequestDto dto, CancellationToken cancellationToken)
    {

        if (dto.CompanyId == Guid.Empty)
        {
            return BadRequest("CompanyId zorunludur.");
        }


        var companyExists =await companyRepository.AnyAsync(x => x.Id == dto.CompanyId &&!x.IsDeleted,cancellationToken);

      
        if (!companyExists)
        {
            return Forbid();
        }

        var result =await mediator.Send(new CreateProductCommand(dto),cancellationToken);

        if (!result.IsSuccessful)
        {
            return BadRequest(result.ErrorMessages);
        }

        return Ok(result);


    }


    [HttpPost()]
    public async Task<IActionResult> Update([FromBody] UpdateProductRequestDto dto, CancellationToken cancellationToken)
    {
        if (dto.CompanyId == Guid.Empty)
        {
            return BadRequest("CompanyId zorunludur.");
        }

        var companyExists = await companyRepository.AnyAsync(x => x.Id == dto.CompanyId && !x.IsDeleted, cancellationToken);


        if (!companyExists)
        {
            return Forbid();
        }


        var product = await productRepository.Where(x => x.Id == dto.Id && x.CompanyId == dto.CompanyId ).FirstOrDefaultAsync(cancellationToken);



        if (product?.CompanyId != dto.CompanyId)
        {
            return Forbid();
        }



        var result = await mediator.Send(new UpdateProductCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
        {
            return BadRequest(result.ErrorMessages);
        }

        return Ok(result);

    }







    [HttpPost()]
    public async Task<IActionResult> Delete([FromBody] DeleteProductRequestDto dto,CancellationToken cancellationToken)
      {
        if (dto.CompanyId == Guid.Empty)
        {
            return BadRequest("CompanyId zorunludur.");
        }

        var companyExists = await companyRepository.AnyAsync(x => x.Id == dto.CompanyId && !x.IsDeleted,cancellationToken);

        if (!companyExists)
        {
            return Forbid();
        }

        var product = await productRepository.GetByIdAsync(dto.Id,cancellationToken);

     

        if (product?.CompanyId != dto.CompanyId)
        {
            return Forbid();
        }

        var result = await mediator.Send(new SoftDeleteProductCommand(dto.Id,dto.CompanyId),cancellationToken);

        if (!result.IsSuccessful)
        {
            return BadRequest(result.ErrorMessages);
        }

        return Ok(result);
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetAll([FromQuery] GetAllProductQuery query, CancellationToken cancellationToken)
    {
        if (query.CompanyId == Guid.Empty)
        {
            return BadRequest("CompanyId zorunludur.");
        }

        var companyExists = await companyRepository.AnyAsync( x => x.Id == query.CompanyId,cancellationToken);

        if (!companyExists)
        {
            return Forbid();
        }

        var result = await mediator.Send(query,cancellationToken);

        if (!result.IsSuccessful)
        {
            return NotFound(result.ErrorMessages);
        }

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id,[FromQuery] Guid companyId, CancellationToken cancellationToken)
    {
        if (companyId == Guid.Empty)
        {
            return BadRequest("CompanyId zorunludur.");
        }

        var companyExists = await companyRepository.AnyAsync( x => x.Id == companyId && !x.IsDeleted, cancellationToken);

        if (!companyExists)
        {
            return Forbid();
        }

        var product = await productRepository.GetByIdAsync( id, cancellationToken);

        if (product is null)
        {
            return NotFound("Ürün bulunamadı.");
        }

        if (product.CompanyId != companyId)
        {
            return Forbid();
        }

        var result = await mediator.Send(  new GetProductQuery(id, companyId), cancellationToken);

        if (!result.IsSuccessful)
        {
            return NotFound(result.ErrorMessages);
        }

        return Ok(result);
    }










}
