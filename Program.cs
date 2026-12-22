using BankAccountES.Handlers;
using BankAccountES.Repos;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Initialize the Store with configuration
Config.Initialize(builder.Configuration);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Bank Account Event Sourcing API";
        document.Info.Version = "v1";
        document.Info.Description = "A functional event-sourced bank account API using Marten and LaYumba";
        return Task.CompletedTask;
    });
});


var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference(options =>
{
    options.WithTitle("Bank Account API")
            .WithTheme(ScalarTheme.Mars)
            .WithDefaultHttpClient(ScalarTarget.JavaScript, ScalarClient.Axios);
});

// Map API endpoints
app.MapGroup("/api/accounts")
    .MapBankAccountApi()
    .WithTags("Bank Accounts")
    .WithOpenApi();

app.MapGet("/", () => Results.Redirect("/scalar/v1"))
    .ExcludeFromDescription();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTimeOffset.UtcNow }))
    .WithSummary("Health check")
    .WithTags("Health")
    .ExcludeFromDescription();


app.Run();
