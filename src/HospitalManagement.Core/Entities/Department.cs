namespace HospitalManagement.Core.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? HeadOfDepartment { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}