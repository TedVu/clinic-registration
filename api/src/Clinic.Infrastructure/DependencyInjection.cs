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
            services.AddDbContext<ClinicDbContext>(options => options.UseNpgsql(config.GetConnectionString("Clinic") ?? throw new InvalidOperationException("'Clinic' database does not exist")));
            services.AddScoped<IClinicDbContext, ClinicDbContext>();
            return services;
        }
    }
}
