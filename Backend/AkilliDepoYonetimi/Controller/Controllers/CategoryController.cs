using Controller.Abstractions;
using Entity.Dtos;
using Manager.Features.Categories;
using Manager.Features.Products;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Repository.Repositories;

namespace Controller.Controllers;
public sealed class CategoryController : ApiController
{
    private readonly ICompanyRepository companyRepository;
    private readonly ICategoryRepository categoryRepository;
    
    public CategoryController(IMediator mediator, ICompanyRepository companyRepository, ICategoryRepository categoryRepository) : base(mediator)
    {
        this.companyRepository = companyRepository;
        this.categoryRepository = categoryRepository;
    
    }


    [HttpPost()]
    public async Task<IActionResult> Create([FromBody] CreateCategoryRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddCategoryCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
            return BadRequest(result.ErrorMessages);

        return Ok(result);
    }

    [HttpPost()]
    public async Task<IActionResult> Update([FromBody] UpdateCategoryRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateCategoryCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
            return BadRequest(result.ErrorMessages);

        return Ok(result);
    }

    [HttpPost()]
    public async Task<IActionResult> Delete([FromBody] SoftDeleteCategoryCommand dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(dto, cancellationToken);

        if (!result.IsSuccessful)
            return BadRequest(result.ErrorMessages);

        return Ok(result);
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll( CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
        return Ok(result);
    }



  





}
