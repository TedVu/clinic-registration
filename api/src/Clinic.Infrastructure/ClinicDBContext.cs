using Clinic.Application.Interfaces;
using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Infrastructure;

public class ClinicDBContext : DbContext, IClinicDBContext
{
    public DbSet<Patient> Patients => Set<Domain.Entities.Patient>();

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await base.SaveChangesAsync();
    }
}
