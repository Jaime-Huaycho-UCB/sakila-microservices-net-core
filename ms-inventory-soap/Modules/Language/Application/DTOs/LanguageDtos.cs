using LanguageEntity = MsInventorySoap.Domain.Language;

namespace MsInventorySoap.Modules.Language.Application.DTOs;

public class CreateLanguageDto { public string Name { get; set; } = null!; }
public class UpdateLanguageDto { public string? Name { get; set; } }

public class LanguageResponseDto
{
    public byte Id { get; set; }
    public string Name { get; set; } = null!;
    public DateTime LastUpdate { get; set; }

    public LanguageResponseDto() { }
    public LanguageResponseDto(LanguageEntity l) { Id = l.Id; Name = l.Name; LastUpdate = l.LastUpdate; }
}
