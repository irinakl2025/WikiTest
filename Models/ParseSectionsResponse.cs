namespace WikiTest.Models;

using System.Collections.Generic;


public class ParseSectionsResponse
{
    public ParseRoot parse { get; set; } = new ParseRoot();
}

public class ParseRoot
{
    public List<ParseSection> sections { get; set; } = new();
}

public class ParseSection
{
    public string line { get; set; } = "";
    public string index { get; set; } = "";
    public string anchor { get; set; } = "";
}

public class ParseHtmlResponse
{
    public ParseHtmlRoot parse { get; set; } = new ParseHtmlRoot();
}

public class ParseHtmlRoot
{
    public string text { get; set; } = "";
}

