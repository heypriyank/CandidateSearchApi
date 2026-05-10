using System.Threading.RateLimiting;
using CandidateSearchApi.Data;
using CandidateSearchApi.Middleware;
using CandidateSearchApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddSingleton<ICandidateDataStore, CandidateDataStore>();
builder.Services.AddSingleton<ICandidateSearchService, CandidateSearchService>();
builder.Services.AddControllers();

// Rate limiting — fixed window: 100 requests per 60 seconds per client IP
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromSeconds(60),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});

var app = builder.Build();

// Middleware pipeline
app.UseRateLimiter();
app.UseMiddleware<ApiKeyAuthMiddleware>();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
