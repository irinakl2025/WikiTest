namespace WikiTest.UI;

using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

public class WikipediaArticlePage
{
    private readonly IPage _page;
    private const string ArticleUrl = "https://en.wikipedia.org/wiki/Playwright_(software)";

    public WikipediaArticlePage(IPage page) => _page = page;

    public async Task GotoAsync() => await _page.GotoAsync(ArticleUrl, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });

    public async Task<string> GetSectionHtmlByHeadingAsync(string headingText)
    {
        // Try common heading levels and ids
        // Locate the heading, then collect sibling content until the next same-level heading
        var h2 = _page.Locator($"h2:has(span#{headingId(headingText)}), h2:has-text(\"{headingText}\")").First;
        var h3 = _page.Locator($"h3:has(span#{headingId(headingText)}), h3:has-text(\"{headingText}\")").First;

        ILocator heading;
        if (await h2.CountAsync() > 0) heading = h2;
        else heading = h3;

        // Fallback: any heading containing the text
        if (await heading.CountAsync() == 0)
            heading = _page.Locator($":is(h2,h3,h4):has-text(\"{headingText}\")").First;

        await heading.ScrollIntoViewIfNeededAsync();

        // Grab nodes until the next heading of the same or higher level
        var content = await _page.EvaluateAsync<string>(@"(heading) => {
            function collectUntilNextHeading(start){
                const level = parseInt(start.tagName.substring(1),10);
                let html = '';
                for(let el = start.nextElementSibling; el; el = el.nextElementSibling){
                    if(/^H[2-6]$/.test(el.tagName) && parseInt(el.tagName.substring(1),10) <= level) break;
                    if(['P','UL','OL','DL','TABLE','DIV','BLOCKQUOTE'].includes(el.tagName)) html += el.outerHTML;
                }
                return html;
            }
            return collectUntilNextHeading(heading);
        }", heading);

        return content ?? string.Empty;
    }

    private static string headingId(string headingText) => headingText.Replace(' ', '_');

    public ILocator AppearanceOrColorToggle =>
        _page.Locator("text=Color (beta),text=Appearance").First;

    public ILocator DarkAppearanceOption =>
        _page.Locator("text=Dark, role=button, role=menuitem >> visible=true").First;

    public async Task OpenAppearanceAsync()
    {
        var btn = AppearanceOrColorToggle;
        if (await btn.CountAsync() == 0)
        {
            // Try the sidebar vector-2022 appearance toggle
            btn = _page.Locator("#vector-toc .vector-appearance, #p-views .vector-appearance, #skin-theme-clientpref");
        }
        await btn.First.ClickAsync();
    }

    public async Task SelectDarkAsync()
    {
        // Try clicking Dark via explicit option or radio
        var opt = _page.Locator("text=Dark").First;
        if (await opt.CountAsync() > 0) await opt.ClickAsync();
        else
        {
            var radio = _page.Locator("input[type=radio][value=dark], input[name=appearance][value=dark]").First;
            if (await radio.CountAsync() > 0) await radio.CheckAsync();
        }
    }

    public async Task<bool> IsDarkAppliedAsync()
    {
        // Heuristics: html class contains night/dark OR body has dark background via CSS var
        var htmlClass = await _page.EvaluateAsync<string>("() => document.documentElement.className");
        if (htmlClass != null && (htmlClass.Contains("night") || htmlClass.Contains("dark"))) return true;

        var bg = await _page.EvaluateAsync<string>("() => getComputedStyle(document.body).backgroundColor");
        // basic check: not white-ish
        return bg is not null && !bg.Trim().StartsWith("rgb(255, 255, 255)");
    }

    public async Task<ILocator> GetSubsectionListItemsAsync(string subsectionHeading)
    {
        // Find subsection and return list items under it (until next heading)
        var html = await GetSectionHtmlByHeadingAsync(subsectionHeading);
        // We return a locator by filtering DOM: find the heading in DOM then li's before next heading
        var loc = _page.Locator($@":is(h2,h3):has-text('{subsectionHeading}') ~ :is(ul,ol) >> li");
        return loc;
    }
}

