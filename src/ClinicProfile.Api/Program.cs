using ClinicProfile.Api.Data;
using ClinicProfile.Api.Graph;
using ClinicProfile.Api.Services;
using MySqlConnector;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

// AWS Secrets Manager → Database connection factory
builder.Services.AddSingleton<IDbConnectionFactory>(sp =>
{
    var secretName = Environment.GetEnvironmentVariable("SECRET_NAME") ?? "";
    var region     = Environment.GetEnvironmentVariable("REGION") ?? "ap-southeast-2";
    var auroraEndpoint = Environment.GetEnvironmentVariable("AURORA_ENDPOINT") ?? "";
    var client     = new AmazonSecretsManagerClient(Amazon.RegionEndpoint.GetBySystemName(region));
    var secret     = client.GetSecretValueAsync(new GetSecretValueRequest { SecretId = secretName }).GetAwaiter().GetResult();

    var obj = JsonSerializer.Deserialize<DbSecret>(secret.SecretString!)!;
    var connStr = new MySqlConnectionStringBuilder {
        Server = auroraEndpoint,
        Port = 3306,
        UserID = obj.username,
        Password = obj.password,
        Database = obj.database,
        SslMode = MySqlSslMode.Required,
        SslCa = "rds-ca-2019-root.pem"
    }.ConnectionString;

    return new MySqlConnectionFactory(connStr);
});

// OpenAI Service
var openAiApiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") 
    ?? builder.Configuration["OpenAI:ApiKey"] 
    ?? throw new InvalidOperationException("OpenAI API Key is not configured");

builder.Services.AddSingleton(new ChatClient("gpt-4o", openAiApiKey));
builder.Services.AddSingleton<OpenAIPageGeneratorService>();

// GraphQL with Query and Mutation types
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting();

builder.Services.AddSingleton<PatientRepository>();
builder.Services.AddSingleton<WidgetRepository>();
builder.Services.AddSingleton<WidgetContentService>();

var app = builder.Build();

// Health check endpoint
app.MapGet("/", () => Results.Ok(new { status = "ok" }));

// GraphQL endpoint
app.MapGraphQL("/graphql");

// Check if running in Lambda environment
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AWS_LAMBDA_FUNCTION_NAME")))
{
    // Local development environment
    app.Run();
}
else
{
    // Lambda environment - don't call app.Run()
    // Lambda runtime will handle the requests
}

// Database secret model for AWS Secrets Manager
record DbSecret(string username, string password, string database);
