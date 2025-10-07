namespace WikiTest.Utils;

using HtmlAgilityPack;

public static class HtmlTextExtractor
{
    public static string ExtractText(string html)
    {
        var doc = new HtmlDocument();
        doc.LoadHtml(html ?? string.Empty);
        return doc.DocumentNode.InnerText ?? string.Empty;
    }
}

