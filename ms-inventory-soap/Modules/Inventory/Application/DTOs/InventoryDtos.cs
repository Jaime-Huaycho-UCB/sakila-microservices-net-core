using InventoryEntity = MsInventorySoap.Domain.Inventory;
using MsInventorySoap.Modules.Film.Application.DTOs;

namespace MsInventorySoap.Modules.Inventory.Application.DTOs;

public class CreateInventoryDto
{
    public short FilmId { get; set; }
    public byte StoreId { get; set; }
}

public class UpdateInventoryDto
{
    public short? FilmId { get; set; }
    public byte? StoreId { get; set; }
}

public class InventoryResponseDto
{
    public int Id { get; set; }
    public short FilmId { get; set; }
    public FilmResponseDto? Film { get; set; }
    public byte StoreId { get; set; }
    public DateTime LastUpdate { get; set; }

    public InventoryResponseDto() { }
    public InventoryResponseDto(InventoryEntity i)
    {
        Id = i.Id; FilmId = i.FilmId; StoreId = i.StoreId; LastUpdate = i.LastUpdate;
        if (i.Film != null) Film = new FilmResponseDto(i.Film);
    }
}
