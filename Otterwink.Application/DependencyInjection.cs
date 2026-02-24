using Microsoft.Extensions.DependencyInjection;
using Otterwink.Application.UseCases.Chat.StartConversation;

namespace Otterwink.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(typeof(StartConversationHandler).Assembly));

            return services;
        }
    }
}
