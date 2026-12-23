using Clinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Clinic.Infrastructure.Persistence.Configuration
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("patients");
            builder.HasKey(p => p.PatientId);
            builder.Property(p => p.PatientName).IsRequired().HasMaxLength(200);
            builder.Property(p => p.MobileNumber).IsRequired().HasMaxLength(20);
            builder.Property(p => p.Email).IsRequired().HasMaxLength(254);
            builder.Property(p => p.DateOfBirth).IsRequired();
            builder.Property(p => p.NationalID).IsRequired().HasMaxLength(20);
            builder.HasIndex(p => p.MobileNumber);
            builder.HasIndex(p => p.PatientName);
            builder.HasIndex(p => p.NationalID).IsUnique();
        }
    }
}
