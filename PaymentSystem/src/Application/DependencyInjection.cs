using Application.PaymentService.DomainEventHandlers;
using Application.PaymentService.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;


namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register MediatR with the executing assembly
            services.AddMediatR(cfg => 
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // Register FluentValidation validators
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // Register services
            services.AddScoped<IPaymentProcessingService, PaymentProcessingService>();

            // Register domain event handlers
            services.AddMediatR(cfg => 
                cfg.RegisterServicesFromAssemblyContaining<PaymentCreatedEventHandler>());

            return services;
        }

    }
}
