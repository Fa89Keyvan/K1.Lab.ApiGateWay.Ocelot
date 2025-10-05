
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace K1.Lab.ApiGateWay;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Configuration.AddJsonFile("appsettings.json");
        var cfg = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();

        builder.Services.AddOcelot(cfg);
        var app = builder.Build();

        await app.UseOcelot().WaitAsync(CancellationToken.None);
        await app.RunAsync();
    }
}
