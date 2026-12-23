using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Interfaces
{
    public interface IClinicDbContext
    {
        DbSet<Domain.Entities.Patient> Patients { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
