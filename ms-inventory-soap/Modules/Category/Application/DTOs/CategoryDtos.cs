using CategoryEntity = MsInventorySoap.Domain.Category;

namespace MsInventorySoap.Modules.Category.Application.DTOs;

public class CreateCategoryDto { public string Name { get; set; } = null!; }
public class UpdateCategoryDto { public string? Name { get; set; } }

public class CategoryResponseDto
{
    public byte Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime LastUpdate { get; set; }

    public CategoryResponseDto() { }
    public CategoryResponseDto(CategoryEntity c) { Id = c.Id; Name = c.Name; LastUpdate = c.LastUpdate; }
}
