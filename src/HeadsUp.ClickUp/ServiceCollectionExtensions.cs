using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HeadsUp.ClickUp;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddClickUp(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ClickUpOptions>(configuration.GetSection(ClickUpOptions.SectionName));

        services.AddHttpClient<ClickUpClient>((sp, client) =>
        {
            var options = configuration.GetSection(ClickUpOptions.SectionName).Get<ClickUpOptions>()!;
            var baseUrl = options.BaseUrl.TrimEnd('/') + "/";
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("Authorization", options.ApiToken);
        });

        return services;
    }
}
