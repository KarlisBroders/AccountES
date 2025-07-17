namespace BankAccountES.Repos;

public static class Config
{
    static IConfiguration? Configuration { get; set; }

    public static void Initialize(IConfiguration config)
    {
        Configuration = config;
    }

    public static string BuildConnectionString()
    {
        if (Configuration == null)
            throw new InvalidOperationException("Store must be initialized with Config before use");

        var pgConfig = Configuration.GetSection("PostgreSQL");

        // Try environment variables first, fall back to appsettings.json, then default
        var host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? pgConfig["Host"] ?? "localhost";
        var port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? pgConfig["Port"] ?? "5432";
        var database = Environment.GetEnvironmentVariable("POSTGRES_DATABASE") ?? pgConfig["Database"] ?? "bankaccountdb";
        var username = Environment.GetEnvironmentVariable("POSTGRES_USERNAME") ?? pgConfig["Username"] ?? "postgres";
        var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? pgConfig["Password"] ?? "postgres";

        return $"Server={host};Port={port};Database={database};User Id={username};Password={password};SSL Mode=Prefer;";
    }
}