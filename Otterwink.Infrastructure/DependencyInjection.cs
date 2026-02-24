using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Otterwink.Application.Interfaces.Chat;
using Otterwink.Application.Interfaces.Identity;
using Otterwink.Domain.Entities.Identity;
using Otterwink.Domain.Interfaces;
using Otterwink.Domain.Interfaces.AI;
using Otterwink.Domain.Interfaces.AI.Generation;
using Otterwink.Domain.Interfaces.Chat;
using Otterwink.Infrastructure.Authentication;
using Otterwink.Infrastructure.Database;
using Otterwink.Infrastructure.Database.Repositories.Chat;
using Otterwink.Infrastructure.Database.Services.Chat;
using Otterwink.Infrastructure.ExternalServices.AI.Gemini;

namespace Otterwink.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            AddDataBase(services, configuration);
            AddIdentity(services);
            AddRepositories(services);
            AddLocalServices(services);
            AddExternalServices(services);

            return services;
        }

        private static void AddDataBase(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not set.");

            services.AddDbContext<ApplicationContext>(
                options => options.UseSqlServer(connectionString, b => b.MigrationsAssembly("Otterwink.Infrastructure"))
            );

            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        private static void AddIdentity(IServiceCollection services)
        {
            services.AddIdentity<User, IdentityRole<Guid>>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = string.Empty;
            })
            .AddEntityFrameworkStores<ApplicationContext>()
            .AddDefaultTokenProviders();
        }

        private static void AddRepositories(IServiceCollection services)
        {
            services.AddScoped<IChatRepository, ChatRepository>();
        }

        private static void AddLocalServices(IServiceCollection services)
        {
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IChatReadService, ChatReadService>();
        }

        private static void AddExternalServices(IServiceCollection services)
        {
            services.AddSingleton(provider =>
            {
                IConfiguration appConfig = provider.GetRequiredService<IConfiguration>();

                string apiKey = appConfig["AI:ApiKey"] ?? throw new InvalidOperationException("The default API Key is not set.");
                string llmModel = appConfig["AI:Model"] ?? throw new InvalidOperationException("The default LLM Model is not set.");

                return new GenerativeModel(llmModel, apiKey);
            });

            services.AddScoped<ILLMGateway, GeminiGateway>();
        }
    }
}
