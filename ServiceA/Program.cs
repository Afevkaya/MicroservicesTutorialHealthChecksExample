using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IMongoClient>(_=>new MongoClient(builder.Configuration.GetConnectionString("MongoDbConnection")));

#region Health Checks Sade
// builder.Services.AddHealthChecks()
//     .AddSqlServer(builder.Configuration.GetConnectionString("SqlConnection"))
//     .AddNpgSql(builder.Configuration.GetConnectionString("NpgSqlConnection"))
//     .AddMongoDb(sp=>sp.GetRequiredService<IMongoClient>().GetDatabase("ServiceA"));
#endregion

#region Health Checks Custom

builder.Services.AddHealthChecks()
    .AddSqlServer(
        connectionString: builder.Configuration.GetConnectionString("SqlConnection"),
        name: "SqlConnection",
        failureStatus: HealthStatus.Degraded | HealthStatus.Unhealthy,
        tags: ["sql"])
    .AddNpgSql(
        connectionString:builder.Configuration.GetConnectionString("NpgSqlConnection"),
        name: "NpgSqlConnection",
        failureStatus: HealthStatus.Degraded | HealthStatus.Unhealthy,
        tags: ["npgsql"])
    .AddMongoDb(
        clientFactory: sp => sp.GetRequiredService<IMongoClient>(),
        name: "MongoDbConnection",
        failureStatus: HealthStatus.Unhealthy,
        tags: ["mongodb"]);

#endregion

var app = builder.Build();
app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});
app.Run();
