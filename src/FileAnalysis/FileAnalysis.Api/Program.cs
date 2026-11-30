using FileAnalysis.Api;
using FileAnalysis.Api.Endpoints;
using FileAnalysis.Application;
using FileAnalysis.Domain.Submissions;
using FileAnalysis.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Analysis")
                       ?? throw new InvalidOperationException("Connection string 'Analysis' is not configured.");
var storeBaseUrl = builder.Configuration["Store:BaseUrl"]
                   ?? throw new InvalidOperationException("Setting 'Store:BaseUrl' is not configured.");
var analysisOptions = builder.Configuration.GetSection(AnalysisOptions.SectionName).Get<AnalysisOptions>()
                      ?? throw new InvalidOperationException("Section 'Analysis' is not configured.");

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AnalysisDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHealthChecks().AddDbContextCheck<AnalysisDbContext>();

builder.Services.AddHttpClient<IArtifactClient, StoreArtifactClient>(client =>
    client.BaseAddress = new Uri(storeBaseUrl));
builder.Services.AddSingleton(new BuildAnalyzer(analysisOptions.SourceExtensions));
builder.Services.AddScoped<ISubmissionRepository, EfSubmissionRepository>();
builder.Services.AddScoped<SubmissionService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AnalysisDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapSubmissionEndpoints();
app.MapHealthChecks("/health");

app.Run();
