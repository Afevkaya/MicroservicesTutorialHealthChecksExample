var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecksUI(
//     settings =>
// {
//     settings.AddHealthCheckEndpoint("ServiceA", "https://localhost:7272/health");
//     settings.AddHealthCheckEndpoint("ServiceB", "https://localhost:7126/health");
//     settings.SetEvaluationTimeInSeconds(5);
//     settings.SetApiMaxActiveRequests(10);
// }
    ).AddSqlServerStorage(builder.Configuration.GetConnectionString("SqlConnection"));

var app = builder.Build();
app.UseHealthChecksUI(options => options.UIPath = "/healthchecks-ui");
app.Run();
