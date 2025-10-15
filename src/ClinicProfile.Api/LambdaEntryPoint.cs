using Amazon.Lambda.AspNetCoreServer;
using ClinicProfile.Api.Data;
using ClinicProfile.Api.Graph;
using MySqlConnector;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;

namespace ClinicProfile.Api;

// 让 API Gateway HTTP API 调用 ASP.NET Core
public class LambdaEntryPoint : APIGatewayHttpApiV2ProxyFunction
{
    protected override void Init(IWebHostBuilder builder)
    {
        // 直接使用 Program.cs 中的配置
        builder.UseStartup<Startup>();
    }
}

// 完整的 Startup 类
public class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // Secrets → 连接字符串工厂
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

        // GraphQL
        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddFiltering()
            .AddSorting();

        services.AddSingleton<PatientRepository>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // 健康检查
        app.UseRouting();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapGet("/", () => Results.Ok(new { status = "ok" }));
            endpoints.MapGraphQL("/graphql");
        });
    }
}

// Secrets 对象
record DbSecret(string username, string password, string database);
