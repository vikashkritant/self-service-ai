using MediatR;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace self_service_portal.Workload.Commands.Approvals
{
    public class CreateApprovalCommandHandler : IRequestHandler<CreateApprovalCommand, Guid>
    {
        private readonly TelemetryClient _telemetryClient;

        public CreateApprovalCommandHandler(TelemetryClient telemetryClient)
        {
            _telemetryClient = telemetryClient;
        }

        public Task<Guid> Handle(CreateApprovalCommand request, CancellationToken cancellationToken)
        {
            // Log the command in Application Insights
            var telemetry = new EventTelemetry("CreateApproval");
            telemetry.Properties.Add("ApprovedBy", request.ApprovedBy);
            telemetry.Properties.Add("ReuqestId", request.RequestId.ToString());
            _telemetryClient.TrackEvent(telemetry);

            Guid approvalId = Guid.NewGuid(); // Simulating approval creation
            return Task.FromResult(approvalId);
        }
    }
}
