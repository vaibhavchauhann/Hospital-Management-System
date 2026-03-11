using HospitalManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> b)
    {
        b.ToTable("Doctors");
        b.HasKey(d => d.Id);
        b.Property(d => d.FirstName).HasMaxLength(100).IsRequired();
        b.Property(d => d.LastName).HasMaxLength(100).IsRequired();
        b.Property(d => d.Specialization).HasMaxLength(200).IsRequired();
        b.Property(d => d.LicenseNumber).HasMaxLength(50).IsRequired();
        b.Property(d => d.Email).HasMaxLength(200).IsRequired();
        b.Property(d => d.Phone).HasMaxLength(20).IsRequired();
        b.Property(d => d.ConsultationFee).HasColumnType("decimal(18,2)");
        b.Property(d => d.Bio).HasMaxLength(2000);
        b.HasIndex(d => d.LicenseNumber).IsUnique();

        b.HasOne(d => d.Department).WithMany(dep => dep.Doctors)
         .HasForeignKey(d => d.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(d => d.User).WithOne(u => u.Doctor)
         .HasForeignKey<Doctor>(d => d.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}