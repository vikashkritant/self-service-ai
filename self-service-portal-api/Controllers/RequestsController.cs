using MediatR;
using Microsoft.AspNetCore.Mvc;
using self_service_portal.Workload.Commands.Requests;
using self_service_portal.Workload.Entities;

namespace self_service_portal_api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RequestsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record CreateRequestDto(string RequestedBy, string RequestType);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRequestDto dto)
    {
        if (!Enum.TryParse<RequestType>(dto.RequestType, true, out var requestType))
        {
            return BadRequest("Invalid RequestType");
        }

        var id = await _mediator.Send(new CreateRequestCommand(dto.RequestedBy, requestType));
        return Ok(new { requestId = id });
    }
}
