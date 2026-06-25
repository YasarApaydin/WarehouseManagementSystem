using Controller.Abstractions;
using Entity.Dtos;
using Manager.Features.Company;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Controller.Controllers;
public sealed class CompanyController : ApiController
{
    public CompanyController(IMediator mediator) : base(mediator)
    {

    }





    [HttpPost()]
    public async Task<IActionResult> Create( [FromBody] CreateCompanyRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateCompanyCommand(dto), cancellationToken);

        if (!result.IsSuccessful)
        { 
            return BadRequest(result.ErrorMessages);

        }
        return Ok(result);
    }




    [HttpGet("companyies")]
    public async Task<IActionResult> GetAll( CancellationToken cancellationToken)
    {
        var result = await mediator.Send( new GetAllCompanyQuery(), cancellationToken);

        return Ok(result);
    }




    [HttpPost()]
    public async Task<IActionResult> Update( [FromBody] UpdateCompanyRequestDto dto, CancellationToken cancellationToken)
    {
        var result = await mediator.Send( new UpdateCompanyCommand(dto),cancellationToken);

        if (!result.IsSuccessful)
        {
              return BadRequest(result.ErrorMessages);
        }
        return Ok(result);
    }




    [HttpPost()]
    public async Task<IActionResult> Delete( [FromBody] SoftDeleteCompanyCommand command,
    CancellationToken cancellationToken)
    {
      

        var result = await mediator.Send(command, cancellationToken);

        if (!result.IsSuccessful)
        {
           return BadRequest(result.ErrorMessages);
        }
           

        return Ok(result);
    }
}








