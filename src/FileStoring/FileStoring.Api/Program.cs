using FileStoring.Api;
using FileStoring.Api.Endpoints;
using FileStoring.Application;
using FileStoring.Domain.Artifacts;
using FileStoring.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Storing")
                       ?? throw new InvalidOperationException("Connection string 'Storing' is not configured.");
var storageOptions = builder.Configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>()
                     ?? throw new InvalidOperationException("Section 'Storage' is not configured.");
ArgumentOutOfRangeException.ThrowIfNegativeOrZero(storageOptions.MaxFileSizeBytes, "Storage:MaxFileSizeBytes");

builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = storageOptions.MaxFileSizeBytes);

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<StoringDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddHealthChecks().AddDbContextCheck<StoringDbContext>();

builder.Services.AddSingleton<IFileStore>(new LocalFileStore(storageOptions.Root));
builder.Services.AddScoped<IArtifactRepository, EfArtifactRepository>();
builder.Services.AddScoped<ArtifactService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<StoringDbContext>().Database.Migrate();
}

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI();

app.MapArtifactEndpoints();
app.MapHealthChecks("/health");

app.Run();
