using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clinic.Application.Interfaces
{
    public interface IClinicDBContext
    {
        DbSet<Domain.Entities.Patient> Patients { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
