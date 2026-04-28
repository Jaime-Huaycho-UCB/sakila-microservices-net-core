namespace MsBusinessGraphql.Modules.Payment.Application.DTOs;

public class CreatePaymentInput
{
    public short CustomerId { get; set; }
    public byte StaffId { get; set; }
    public int? RentalId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
}

public class UpdatePaymentInput
{
    public short? CustomerId { get; set; }
    public byte? StaffId { get; set; }
    public int? RentalId { get; set; }
    public decimal? Amount { get; set; }
    public DateTime? PaymentDate { get; set; }
}
