using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace TentoUI;

/// <summary>
/// Dependency injection registration extensions for TentoUI services and theming.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers TentoUI services and configures a <see cref="TentoTheme"/> instance.
    /// </summary>
    /// <param name="services">The target service collection.</param>
    /// <param name="configureTheme">Optional delegate to customize theme tokens.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddTentoUI(this IServiceCollection services, Action<TentoTheme>? configureTheme = null)
    {
        var theme = new TentoTheme();
        configureTheme?.Invoke(theme);
        return services.AddTentoUI(theme);
    }

    /// <summary>
    /// Registers TentoUI services using the supplied <see cref="TentoTheme"/> instance.
    /// </summary>
    /// <param name="services">The target service collection.</param>
    /// <param name="theme">The pre-configured theme instance to register as a singleton.</param>
    /// <returns>The updated <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddTentoUI(this IServiceCollection services, TentoTheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        services.TryAddSingleton(theme);

        services.TryAddScoped<IModalService, ModalService>();
        services.TryAddScoped<IMessageService, MessageService>();
        services.TryAddScoped<INotificationService, NotificationService>();

        return services;
    }
}
