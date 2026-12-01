using Gateway.Api;
using Gateway.Api.Clients;
using Gateway.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var storeBaseUrl = builder.Configuration["Store:BaseUrl"]
                   ?? throw new InvalidOperationException("Setting 'Store:BaseUrl' is not configured.");
var analysisBaseUrl = builder.Configuration["Analysis:BaseUrl"]
                      ?? throw new InvalidOperationException("Setting 'Analysis:BaseUrl' is not configured.");
var maxFileSizeBytes = builder.Configuration.GetValue<long>("MaxFileSizeBytes");
ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxFileSizeBytes, "MaxFileSizeBytes");

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxFileSizeBytes);

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DownstreamExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddHttpClient<StoreClient>(client => client.BaseAddress = new Uri(storeBaseUrl));
builder.Services.AddHttpClient<AnalysisClient>(client => client.BaseAddress = new Uri(analysisBaseUrl));

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapSubmissionEndpoints();
app.MapAssignmentEndpoints();
app.MapHealthChecks("/health");

app.Run();
