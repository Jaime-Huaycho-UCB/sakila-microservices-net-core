namespace MsBusinessGraphql.Modules.Store.Application.DTOs;

public class CreateStoreInput
{
    public byte ManagerStaffId { get; set; }
    public short AddressId { get; set; }
}

public class UpdateStoreInput
{
    public byte? ManagerStaffId { get; set; }
    public short? AddressId { get; set; }
}
