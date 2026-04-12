using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Net_Netwise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatFactController :ControllerBase
{
    private readonly IMediator _mediator;

    public CatFactController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("fetch")]
    public async Task<IActionResult> FetchCatFactAsync(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new Application.Requests.FetchCatFactRequest(), cancellationToken);

        if(result.Fact is not null)
        {
            return Ok(new {fact = result.Fact});
        }

        return BadRequest(result.ErrorMessage);
    }
}
