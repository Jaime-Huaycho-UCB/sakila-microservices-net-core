namespace MsBusinessGraphql.Modules.Staff.Application.DTOs;

public class CreateStaffInput
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public short AddressId { get; set; }
    public string? Email { get; set; }
    public byte StoreId { get; set; }
    public bool Active { get; set; } = true;
    public string Username { get; set; } = null!;
    public string? Password { get; set; }
}

public class UpdateStaffInput
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public short? AddressId { get; set; }
    public string? Email { get; set; }
    public byte? StoreId { get; set; }
    public bool? Active { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
}
