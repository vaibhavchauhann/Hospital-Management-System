namespace HospitalManagement.Core.Entities;

public class BillingRecord : BaseEntity
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance => Amount - PaidAmount;
    public bool IsPaid => Balance <= 0;
    public DateTime BillingDate { get; set; } = DateTime.UtcNow;
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public string? InvoiceNumber { get; set; }

    // Foreign Keys
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public Guid? AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
}