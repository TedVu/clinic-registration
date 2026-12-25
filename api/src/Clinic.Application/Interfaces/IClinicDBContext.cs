using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Application.Interfaces
{
    public interface IClinicDbContext
    {
        DbSet<Patient> Patients { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
