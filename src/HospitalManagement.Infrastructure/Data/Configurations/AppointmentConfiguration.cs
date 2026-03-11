using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> b)
    {
        b.ToTable("Appointments");
        b.HasKey(a => a.Id);
        b.Property(a => a.Reason).HasMaxLength(500);
        b.Property(a => a.Notes).HasMaxLength(2000);
        b.Property(a => a.CancellationReason).HasMaxLength(500);

        b.HasIndex(a => new { a.DoctorId, a.AppointmentDate });
        b.HasIndex(a => new { a.PatientId, a.AppointmentDate });

        b.HasOne(a => a.Patient).WithMany(p => p.Appointments)
         .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(a => a.Doctor).WithMany(d => d.Appointments)
         .HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Restrict);
    }
}