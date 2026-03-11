using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> b)
    {
        b.ToTable("MedicalRecords");
        b.HasKey(r => r.Id);
        b.Property(r => r.Diagnosis).HasMaxLength(1000).IsRequired();
        b.Property(r => r.Treatment).HasMaxLength(2000).IsRequired();
        b.Property(r => r.Symptoms).HasMaxLength(1000);
        b.Property(r => r.Notes).HasMaxLength(2000);

        b.HasOne(r => r.Patient).WithMany(p => p.MedicalRecords)
         .HasForeignKey(r => r.PatientId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(r => r.Doctor).WithMany(d => d.MedicalRecords)
         .HasForeignKey(r => r.DoctorId).OnDelete(DeleteBehavior.Restrict);
        b.HasMany(r => r.Prescriptions).WithOne(p => p.MedicalRecord)
         .HasForeignKey(p => p.MedicalRecordId).OnDelete(DeleteBehavior.Cascade);
    }
}