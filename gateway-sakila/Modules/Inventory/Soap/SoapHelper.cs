using System.Text;
using System.Xml.Linq;

namespace GatewaySakila.Modules.Inventory.Soap;

public class SoapHelper(HttpClient http, string soapUrl)
{
    private static readonly XNamespace SoapNs = "http://schemas.xmlsoap.org/soap/envelope/";
    private static readonly XNamespace TempUri = "http://tempuri.org/";

    public async Task<XElement> CallAsync(string operation, string innerXml = "")
    {
        var envelope = $@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:tns=""http://tempuri.org/"">
  <soap:Body>
    <tns:{operation}>{innerXml}</tns:{operation}>
  </soap:Body>
</soap:Envelope>";

        using var content = new StringContent(envelope, Encoding.UTF8, "text/xml");
        content.Headers.Add("SOAPAction", $"http://tempuri.org/IInventorySoapService/{operation}");

        var response = await http.PostAsync(soapUrl, content);
        var xml = await response.Content.ReadAsStringAsync();
        var doc = XDocument.Parse(xml);

        var resultEl = doc.Descendants()
            .FirstOrDefault(e => e.Name.LocalName == $"{operation}Result");
        return resultEl ?? doc.Descendants().First(e => e.Name.LocalName == "Body");
    }

    public static List<Dictionary<string, string?>> ParseList(XElement parent)
    {
        return parent.Elements().Select(el =>
            el.Elements().ToDictionary(e => e.Name.LocalName, e => (string?)e.Value)
        ).ToList();
    }

    public static Dictionary<string, string?> ParseSingle(XElement el)
    {
        if (!el.HasElements) return new Dictionary<string, string?>();
        var target = el.Elements().Count() == 1 ? el.Elements().First() : el;
        return target.Elements().ToDictionary(e => e.Name.LocalName, e => (string?)e.Value);
    }
}
