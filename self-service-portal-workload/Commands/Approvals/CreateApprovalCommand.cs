using MediatR;

namespace self_service_portal.Workload.Commands.Approvals;

public record CreateApprovalCommand(int RequestId, string ApprovedBy) : IRequest<Guid>;
