namespace MsBusinessGraphql.Modules.Rental.Application.DTOs;

public class CreateRentalInput
{
    public DateTime RentalDate { get; set; }
    public int InventoryId { get; set; }
    public short CustomerId { get; set; }
    public DateTime? ReturnDate { get; set; }
    public byte StaffId { get; set; }
}

public class UpdateRentalInput
{
    public DateTime? RentalDate { get; set; }
    public int? InventoryId { get; set; }
    public short? CustomerId { get; set; }
    public DateTime? ReturnDate { get; set; }
    public byte? StaffId { get; set; }
}
