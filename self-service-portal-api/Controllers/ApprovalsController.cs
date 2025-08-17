using MediatR;
using Microsoft.AspNetCore.Mvc;
using self_service_portal.Workload.Commands.Approvals;

namespace self_service_portal_api.Controllers;

[ApiController]
[Route("api/approvals")]
public class ApprovalsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ApprovalsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record CreateApprovalDto(int RequestId, string ApprovedBy);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateApprovalDto dto)
    {
        var id = await _mediator.Send(new CreateApprovalCommand(dto.RequestId, dto.ApprovedBy));
        return Ok(new { approvalId = id });
    }
}
