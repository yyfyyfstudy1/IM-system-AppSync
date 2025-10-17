using Amazon.Lambda.AspNetCoreServer;
using ClinicProfile.Api.Data;
using ClinicProfile.Api.Graph;
using ClinicProfile.Api.Services;
using MySqlConnector;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;
using OpenAI.Chat;

namespace ClinicProfile.Api;

// Lambda entry point for API Gateway HTTP API to invoke ASP.NET Core
public class LambdaEntryPoint : APIGatewayHttpApiV2ProxyFunction
{
    protected override void Init(IWebHostBuilder builder)
    {
        // Use the Startup class configuration
        builder.UseStartup<Startup>();
    }
}

// Startup class for Lambda environment
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // AWS Secrets Manager → Database connection factory
        services.AddSingleton<IDbConnectionFactory>(sp =>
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
            ?? throw new InvalidOperationException("OpenAI API Key is not configured");

        services.AddSingleton(new ChatClient("gpt-4o", openAiApiKey));
        services.AddSingleton<OpenAIPageGeneratorService>();

        // GraphQL with Query and Mutation types
        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddFiltering()
            .AddSorting();

        services.AddSingleton<PatientRepository>();
        services.AddSingleton<WidgetRepository>();
        services.AddSingleton<WidgetContentService>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Health check and routing
        app.UseRouting();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapGet("/", () => Results.Ok(new { status = "ok" }));
            endpoints.MapGraphQL("/graphql");
        });
    }
}

// Database secret model for AWS Secrets Manager
record DbSecret(string username, string password, string database);
