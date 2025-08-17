using MediatR;
using self_service_portal.Workload.Entities;

namespace self_service_portal.Workload.Commands.Requests;

public record CreateRequestCommand(string RequestedBy, RequestType RequestType) : IRequest<int>;
