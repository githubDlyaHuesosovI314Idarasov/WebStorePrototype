using FluentValidation;
using WebStorePrototype.Server.Services;

namespace WebStorePrototype.Server.Extensions
{
    public static class ValidationExtensions 
    {
        public static void AddValidationBehavior(this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<Program>();
            services.AddMediatR(cfg => {
                cfg.RegisterServicesFromAssemblyContaining<Program>();
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
        }
    }
}
