using Paperwire.Server;
using Paperwire.Server.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddPaperwireCore(builder.Configuration, builder.Environment);

var app = builder.Build();

await app.Services.MigrateDatabaseAsync();

app.UsePaperwireCoreMiddleware();
app.MapPaperwireCoreEndpoints();
app.MapPaperwireFallback();

await app.RunAsync();

public partial class Program;
