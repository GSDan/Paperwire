using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using MudBlazor.Services;
using Paperwire.Client.Auth;
using Paperwire.Client.Extensions;
using Paperwire.Client.Feeds;
using Paperwire.Client.Http;
using Paperwire.Client.Provisioning;

namespace Paperwire.Client;

/// <summary>Blazor WASM client library registration helpers (specs/07-extensibility.md §5.1).</summary>
public static class ClientServiceCollectionExtensions
{
    public static IServiceCollection AddPaperwireClient(this IServiceCollection services, Uri baseAddress)
    {
        // API client pipeline: anti-forgery header -> 401 detection -> browser fetch.
        services.AddSingleton<AuthSession>();
        services.AddScoped(sp => new HttpClient(
            new AntiforgeryHandler(sp.GetRequiredService<IJSRuntime>(), baseAddress)
            {
                InnerHandler = new SessionExpiryHandler(sp.GetRequiredService<AuthSession>())
                {
                    InnerHandler = new HttpClientHandler(),
                },
            })
        {
            BaseAddress = baseAddress,
        });

        services.AddMudServices();
        services.AddScoped<ProvisioningState>();
        services.AddScoped<ToastService>();
        services.AddSingleton(_ => new RelativeTimeClock());
        services.AddHostedService(sp => sp.GetRequiredService<RelativeTimeClock>());

        services.AddAuthorizationCore();
        services.AddCascadingAuthenticationState();
        services.AddScoped<ApiAuthenticationStateProvider>();
        services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<ApiAuthenticationStateProvider>());
        services.TryAddSingleton<IClientUiExtensions, EmptyClientUiExtensions>();

        return services;
    }
}
