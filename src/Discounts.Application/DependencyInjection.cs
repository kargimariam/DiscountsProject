using Discounts.Application.Common.Behaviors;
using Discounts.Application.Common.Interfaces;
using Discounts.Application.Reservations.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;


namespace Discounts.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssembly(assembly);
                
                cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
            });

           
            services.AddValidatorsFromAssembly(assembly);
            services.AddScoped<IReservationService, ReservationService>();

            return services;
        }
    }
}
