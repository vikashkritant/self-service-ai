using System.Net.Http.Json;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.AzureOpenAI;

// Configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets(typeof(Program).Assembly, optional: true)
    .AddEnvironmentVariables()
    .Build();

string azureOpenAiEndpoint = configuration.GetValue<string>("AZURE_OPENAI_ENDPOINT") ?? throw new InvalidOperationException("AZURE_OPENAI_ENDPOINT not configured");
string azureOpenAiApiKey = configuration.GetValue<string>("AZURE_OPENAI_API_KEY") ?? throw new InvalidOperationException("AZURE_OPENAI_API_KEY not configured");
string azureOpenAiDeployment = configuration.GetValue<string>("AZURE_OPENAI_DEPLOYMENT") ?? throw new InvalidOperationException("AZURE_OPENAI_DEPLOYMENT not configured");

string apiBaseUrl = configuration.GetValue<string>("API_BASE_URL") ?? "https://localhost:7021"; // Matches https profile

// Telemetry
var telemetryConfig = TelemetryConfiguration.CreateDefault();
var aiConnectionString = configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");
if (!string.IsNullOrWhiteSpace(aiConnectionString))
{
    telemetryConfig.ConnectionString = aiConnectionString;
}
var telemetryClient = new TelemetryClient(telemetryConfig);

// Kernel with Azure OpenAI
var builder = Kernel.CreateBuilder();
builder.AddAzureOpenAIChatCompletion(
    deploymentName: azureOpenAiDeployment,
    endpoint: azureOpenAiEndpoint,
    apiKey: azureOpenAiApiKey
);
Kernel kernel = builder.Build();

// HTTP client
var http = new HttpClient { BaseAddress = new Uri(apiBaseUrl) };

// Define tools as functions
var requestTool = kernel.CreateFunctionFromMethod(async (string requestedBy, string requestType) =>
{
    var payload = new { requestedBy, requestType };
    var response = await http.PostAsJsonAsync("/api/requests", payload);
    var json = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
    return new
    {
        success = response.IsSuccessStatusCode,
        status = (int)response.StatusCode,
        body = json
    };
}, "create_request");

var approvalTool = kernel.CreateFunctionFromMethod(async (int requestId, string approvedBy) =>
{
    var payload = new { requestId, approvedBy };
    var response = await http.PostAsJsonAsync("/api/approvals", payload);
    var json = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
    return new
    {
        success = response.IsSuccessStatusCode,
        status = (int)response.StatusCode,
        body = json
    };
}, "create_approval");

// Orchestration flow (imperative and deterministic)
var random = new Random();
string randomRequester = $"user-{random.Next(1000, 9999)}";
string randomApprover = $"approver-{random.Next(1000, 9999)}";
// Match enum values defined in self_service_portal.Workload.Entities.RequestType
string requestType = "CrawlRequest";

var requestResult = await requestTool.InvokeAsync(kernel, new KernelArguments
{
    ["requestedBy"] = randomRequester,
    ["requestType"] = requestType
});
object? reqObj = requestResult.GetValue<object>();
bool reqSuccess = reqObj is not null;
int? requestId = null;
if (reqObj is not null)
{
    try
    {
        var dict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(System.Text.Json.JsonSerializer.Serialize(reqObj));
        if (dict != null && dict.TryGetValue("body", out var body) && body is not null)
        {
            var inner = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(body.ToString()!);
            if (inner != null && inner.TryGetValue("requestId", out var idVal) && idVal is not null)
            {
                if (int.TryParse(idVal.ToString(), out var rid)) requestId = rid;
            }
        }
    }
    catch { }
}

bool approvalSuccess = false;
if (requestId.HasValue)
{
    var approvalResult = await approvalTool.InvokeAsync(kernel, new KernelArguments
    {
        ["requestId"] = requestId.Value,
        ["approvedBy"] = randomApprover
    });
    approvalSuccess = approvalResult.GetValue<object>() is { };
}

// Log custom event
telemetryClient.TrackEvent("AgenticFlowResult", new Dictionary<string, string>
{
    ["requester"] = randomRequester,
    ["approver"] = randomApprover,
    ["request_success"] = reqSuccess.ToString(),
    ["approval_success"] = approvalSuccess.ToString(),
    ["request_id"] = requestId?.ToString() ?? string.Empty
});
telemetryClient.Flush();

Console.WriteLine($"Request success: {reqSuccess}, approval success: {approvalSuccess}, requestId: {requestId}");

