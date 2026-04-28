using ActorEntity = MsInventorySoap.Domain.Actor;

namespace MsInventorySoap.Modules.Actor.Application.DTOs;

public class CreateActorDto
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}

public class UpdateActorDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
}

public class ActorResponseDto
{
    public short Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime LastUpdate { get; set; }

    public ActorResponseDto() { }
    public ActorResponseDto(ActorEntity a)
    { Id = a.Id; FirstName = a.FirstName; LastName = a.LastName; LastUpdate = a.LastUpdate; }
}
