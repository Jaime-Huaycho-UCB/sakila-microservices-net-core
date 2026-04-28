using GatewaySakila.Modules.Inventory.Soap;

namespace GatewaySakila.Modules.Inventory;

public class InventoryProxyService
{
    private readonly SoapHelper _soap;

    public InventoryProxyService(HttpClient http, IConfiguration config)
    {
        _soap = new SoapHelper(http, config["Microservices:InventorySoapUrl"]!);
    }

    // ── Actor
    public async Task<object> GetActors() => SoapHelper.ParseList(await _soap.CallAsync("FindAllActors"));
    public async Task<object> GetActor(short id) => SoapHelper.ParseSingle(await _soap.CallAsync("FindActorById", $"<id>{id}</id>"));
    public async Task<object> CreateActor(object dto) => await CallWithJson("CreateActor", dto);
    public async Task<object> UpdateActor(short id, object dto) => await CallWithIdAndJson("UpdateActor", id, dto);
    public async Task<bool> DeleteActor(short id) { await _soap.CallAsync("DeleteActor", $"<id>{id}</id>"); return true; }

    // ── Category
    public async Task<object> GetCategories() => SoapHelper.ParseList(await _soap.CallAsync("FindAllCategories"));
    public async Task<object> GetCategory(byte id) => SoapHelper.ParseSingle(await _soap.CallAsync("FindCategoryById", $"<id>{id}</id>"));
    public async Task<object> CreateCategory(object dto) => await CallWithJson("CreateCategory", dto);
    public async Task<object> UpdateCategory(byte id, object dto) => await CallWithIdAndJson("UpdateCategory", id, dto);
    public async Task<bool> DeleteCategory(byte id) { await _soap.CallAsync("DeleteCategory", $"<id>{id}</id>"); return true; }

    // ── Language
    public async Task<object> GetLanguages() => SoapHelper.ParseList(await _soap.CallAsync("FindAllLanguages"));
    public async Task<object> GetLanguage(byte id) => SoapHelper.ParseSingle(await _soap.CallAsync("FindLanguageById", $"<id>{id}</id>"));
    public async Task<object> CreateLanguage(object dto) => await CallWithJson("CreateLanguage", dto);
    public async Task<object> UpdateLanguage(byte id, object dto) => await CallWithIdAndJson("UpdateLanguage", id, dto);
    public async Task<bool> DeleteLanguage(byte id) { await _soap.CallAsync("DeleteLanguage", $"<id>{id}</id>"); return true; }

    // ── Film
    public async Task<object> GetFilms() => SoapHelper.ParseList(await _soap.CallAsync("FindAllFilms"));
    public async Task<object> GetFilm(short id) => SoapHelper.ParseSingle(await _soap.CallAsync("FindFilmById", $"<id>{id}</id>"));
    public async Task<object> CreateFilm(object dto) => await CallWithJson("CreateFilm", dto);
    public async Task<object> UpdateFilm(short id, object dto) => await CallWithIdAndJson("UpdateFilm", id, dto);
    public async Task<bool> DeleteFilm(short id) { await _soap.CallAsync("DeleteFilm", $"<id>{id}</id>"); return true; }

    // ── Inventory
    public async Task<object> GetInventories() => SoapHelper.ParseList(await _soap.CallAsync("FindAllInventories"));
    public async Task<object> GetInventory(int id) => SoapHelper.ParseSingle(await _soap.CallAsync("FindInventoryById", $"<id>{id}</id>"));
    public async Task<object> CreateInventory(object dto) => await CallWithJson("CreateInventory", dto);
    public async Task<object> UpdateInventory(int id, object dto) => await CallWithIdAndJson("UpdateInventory", id, dto);
    public async Task<bool> DeleteInventory(int id) { await _soap.CallAsync("DeleteInventory", $"<id>{id}</id>"); return true; }

    private async Task<object> CallWithJson(string operation, object dto)
    {
        var props = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(
            System.Text.Json.JsonSerializer.Serialize(dto))!;
        var xml = string.Concat(props.Select(p => $"<{p.Key}>{p.Value}</_{p.Key}>")
            .Select(s => s.Replace("</_{", "</{")));
        // Build XML from properties
        var dtoXml = string.Concat(props.Select(p => $"<{p.Key}>{System.Security.SecurityElement.Escape(p.Value.ToString())}</{p.Key}>"));
        var result = await _soap.CallAsync(operation, $"<dto>{dtoXml}</dto>");
        return SoapHelper.ParseSingle(result);
    }

    private async Task<object> CallWithIdAndJson(string operation, long id, object dto)
    {
        var props = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(
            System.Text.Json.JsonSerializer.Serialize(dto))!;
        var dtoXml = string.Concat(props.Select(p => $"<{p.Key}>{System.Security.SecurityElement.Escape(p.Value.ToString())}</{p.Key}>"));
        var result = await _soap.CallAsync(operation, $"<id>{id}</id><dto>{dtoXml}</dto>");
        return SoapHelper.ParseSingle(result);
    }
}
