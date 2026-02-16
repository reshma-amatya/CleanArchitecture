using Application.Common.Interfaces;
using Application.TransPostService.Services;
using Domain.PaymentService.Repositories;
using Domain.TransPostService.Repositories;
using Infrastructure.Persistence;
using Infrastructure.Repositories.PaymentService;
using Infrastructure.Repositories.TransPostService;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
 
            // Repositories
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();

            // Register services
            services.AddScoped<ITransactionService, TransactionService>();

            // HTTP Clients
            services.AddHttpClient<IAccountServiceClient, AccountServiceClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["AccountService:BaseUrl"]);
                client.Timeout = TimeSpan.FromSeconds(30);
            });
 
            // Register the DbContext for async operations
            services.AddScoped<ApplicationDbContextInitializer>();
 
            return services;
        }
    }

    public class ApplicationDbContextInitializer
    {
        private readonly ApplicationDbContext _context;
 
        public ApplicationDbContextInitializer(ApplicationDbContext context)
        {
            _context = context;
        }
 
        public async Task InitializeAsync()
        {
            await _context.Database.EnsureCreatedAsync();
        }
    }
    
}
