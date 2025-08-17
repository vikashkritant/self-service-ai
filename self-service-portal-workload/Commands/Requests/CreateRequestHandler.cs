using MediatR;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using self_service_portal.Workload.Entities;

namespace self_service_portal.Workload.Commands.Requests;

public class CreateRequestHandler : IRequestHandler<CreateRequestCommand, int>
{
    
    private readonly TelemetryClient _telemetryClient;

    public CreateRequestHandler(TelemetryClient telemetryClient)
    {        
        _telemetryClient = telemetryClient;
    }

    public async Task<int> Handle(CreateRequestCommand request, CancellationToken cancellationToken)
    {
        var entity = new Request
        {
            RequestedBy = request.RequestedBy,
            RequestedDate = DateTime.UtcNow,
            RequestType = request.RequestType
        };

        // Log to Application Insights

        var telemetry = new EventTelemetry("CreateRequest");
        telemetry.Properties.Add("RequestedBy", request.RequestedBy);
        telemetry.Properties.Add("RequestType", request.RequestType.ToString());
        _telemetryClient.TrackEvent(telemetry);
        
        return entity.RequestId; // Return RequestId without saving to DB
    }
}
