namespace WikiTest.Services;

using System;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WikiTest.Models;
using WikiTest.Utils;

public class WikiApiClient
{
    private readonly HttpClient _http = new HttpClient
    {
        BaseAddress = new Uri("https://en.wikipedia.org/")
    };

    public async Task<string> GetSectionPlaintextAsync(string page, string sectionTitle)
    {
        // 1) find section index
        var secResp = await _http.GetStringAsync($"/w/api.php?action=parse&format=json&prop=sections&page={Uri.EscapeDataString(page)}");
        var sections = JsonSerializer.Deserialize<ParseSectionsResponse>(secResp, JsonOptions())!;
        var idx = sections.parse.sections.FirstOrDefault(s => string.Equals(s.line, sectionTitle, StringComparison.OrdinalIgnoreCase))?.index;
        if (idx is null)
        {
            // try alternative capitalization/underscore
            var alt = sections.parse.sections.FirstOrDefault(s => s.anchor.Replace('_',' ').Equals(sectionTitle, StringComparison.OrdinalIgnoreCase))?.index;
            if (alt is null) throw new InvalidOperationException($"Section '{sectionTitle}' not found in API.");
            idx = alt;
        }

        // 2) fetch HTML of section
        var htmlResp = await _http.GetStringAsync($"/w/api.php?action=parse&format=json&page={Uri.EscapeDataString(page)}&section={idx}&prop=text&formatversion=2");
        var htmlObj = JsonSerializer.Deserialize<ParseHtmlResponse>(htmlResp, JsonOptions())!;
        var html = htmlObj.parse.text;
        // 3) strip HTML to plaintext
        var plain = HtmlTextExtractor.ExtractText(html);
        return plain;
    }

    private static JsonSerializerOptions JsonOptions() => new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };
}

