using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Clinic.Application.Interfaces;

namespace Clinic.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ClinicDbContext>(options => options.UseNpgsql(config.GetConnectionString("Clinic") ?? throw new InvalidOperationException("Connection string 'Clinic' is missing")));
            services.AddScoped<IClinicDbContext, ClinicDbContext>();
            return services;
        }
    }
}
