using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> b)
    {
        b.ToTable("Patients");
        b.HasKey(p => p.Id);
        b.Property(p => p.FirstName).HasMaxLength(100).IsRequired();
        b.Property(p => p.LastName).HasMaxLength(100).IsRequired();
        b.Property(p => p.Email).HasMaxLength(200).IsRequired();
        b.Property(p => p.Phone).HasMaxLength(20).IsRequired();
        b.Property(p => p.Address).HasMaxLength(500);
        b.Property(p => p.InsuranceNumber).HasMaxLength(100);
        b.Property(p => p.InsuranceProvider).HasMaxLength(200);
        b.Property(p => p.Allergies).HasMaxLength(1000);
        b.Property(p => p.MedicalNotes).HasMaxLength(2000);
        b.Property(p => p.EmergencyContactName).HasMaxLength(200);
        b.Property(p => p.EmergencyContactPhone).HasMaxLength(20);
        b.HasIndex(p => p.Email).IsUnique().HasFilter("[IsDeleted] = 0");

        b.HasOne(p => p.User).WithOne(u => u.Patient)
         .HasForeignKey<Patient>(p => p.UserId).OnDelete(DeleteBehavior.SetNull);
        b.HasMany(p => p.Appointments).WithOne(a => a.Patient)
         .HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(p => p.MedicalRecords).WithOne(r => r.Patient)
         .HasForeignKey(r => r.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(p => p.BillingRecords).WithOne(br => br.Patient)
         .HasForeignKey(br => br.PatientId).OnDelete(DeleteBehavior.Restrict);
    }
}