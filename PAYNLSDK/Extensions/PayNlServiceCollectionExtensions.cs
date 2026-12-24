using System;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PAYNLSDK;
using PAYNLSDK.API;
using PAYNLSDK.Net;

// Placed in the Microsoft.Extensions.DependencyInjection namespace (by convention) so that
// AddPayNl(...) is discoverable wherever consumers already have a using for the DI container.
namespace Microsoft.Extensions.DependencyInjection
{
    /// <summary>
    /// Extension methods to register the PAY.NL SDK services on an <see cref="IServiceCollection"/>.
    /// </summary>
    public static class PayNlServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the PAY.NL SDK client and API facades (<see cref="IClient"/>, <see cref="ITransaction"/>,
        /// <see cref="IMerchant"/>, <see cref="IAlliance"/> and <see cref="IStatistics"/>) as scoped services.
        /// </summary>
        /// <remarks>
        /// This overload does <b>not</b> register an <see cref="IPayNlConfiguration"/>. The caller is
        /// responsible for registering one, which makes it the right choice for multi-tenant scenarios
        /// where the configuration (service id / API token) is resolved per scope. Without a registered
        /// <see cref="IPayNlConfiguration"/> the container cannot construct <see cref="Client"/>.
        /// An <c>IProxyConfigurationInjector</c> is optional: register one only when a proxy is required.
        /// </remarks>
        /// <param name="services">The service collection to add the services to.</param>
        /// <returns>The same <paramref name="services"/> instance so that calls can be chained.</returns>
        public static IServiceCollection AddPayNl(this IServiceCollection services)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));

            services.TryAddScoped<IClient, Client>();
            services.TryAddScoped<ITransaction, Transaction>();
            services.TryAddScoped<IMerchant, Merchant>();
            services.TryAddScoped<IAlliance, Alliance>();
            services.TryAddScoped<IStatistics, Statistics>();

            return services;
        }

        /// <summary>
        /// Registers the PAY.NL SDK services together with a single, application-wide configuration.
        /// </summary>
        /// <remarks>
        /// These credentials take precedence over an <see cref="IPayNlConfiguration"/> that was registered earlier.
        /// </remarks>
        /// <param name="services">The service collection to add the services to.</param>
        /// <param name="serviceId">The PAY.NL service id (e.g. <c>SL-xxxx-xxxx</c>).</param>
        /// <param name="apiToken">The PAY.NL API token.</param>
        /// <returns>The same <paramref name="services"/> instance so that calls can be chained.</returns>
        public static IServiceCollection AddPayNl(this IServiceCollection services, string serviceId, string apiToken)
        {
            return services.AddPayNl(new PayNlConfiguration(serviceId, apiToken));
        }

        /// <summary>
        /// Registers the PAY.NL SDK services together with the supplied configuration instance.
        /// </summary>
        /// <remarks>
        /// This configuration takes precedence over an <see cref="IPayNlConfiguration"/> that was registered earlier.
        /// </remarks>
        /// <param name="services">The service collection to add the services to.</param>
        /// <param name="configuration">The PAY.NL configuration to register.</param>
        /// <returns>The same <paramref name="services"/> instance so that calls can be chained.</returns>
        public static IServiceCollection AddPayNl(this IServiceCollection services, IPayNlConfiguration configuration)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));

            // Add rather than TryAdd: silently keeping an earlier registration would ignore the
            // credentials passed in here and could send payments to the wrong merchant.
            services.AddSingleton(configuration);

            return services.AddPayNl();
        }
    }
}
