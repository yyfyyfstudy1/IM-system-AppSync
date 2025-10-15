using ClinicProfile.Api.Data;
using ClinicProfile.Api.Graph;
using MySqlConnector;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Secrets → 连接字符串工厂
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

// GraphQL
builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddFiltering()
    .AddSorting();

builder.Services.AddSingleton<PatientRepository>();

var app = builder.Build();

// 健康检查
app.MapGet("/", () => Results.Ok(new { status = "ok" }));

// GraphQL endpoint
app.MapGraphQL("/graphql");

// 检查是否在 Lambda 环境中运行
if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("AWS_LAMBDA_FUNCTION_NAME")))
{
    // 本地开发环境
    app.Run();
}
else
{
    // Lambda 环境，不调用 app.Run()
    // Lambda 运行时将处理请求
}

// Secrets 对象
record DbSecret(string username, string password, string database);
