namespace WikiTest;

using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using WikiTest.UI;
using WikiTest.Services;
using WikiTest.Utils;


[TestFixture]
public class AssignmentTests : BaseUiTest
{
    private const string ArticleTitle = "Playwright_(software)";
    private const string DebuggingSection = "Debugging features";
    private const string MicrosoftDevToolsSection = "Microsoft development tools";

    [Test]
    public async Task Task1_ExtractCountAndAssertEqual_UI_vs_API()
    {
        // UI extract
        var pageObj = new WikipediaArticlePage(_page!);
        await pageObj.GotoAsync();
        var debuggingHtml = await pageObj.GetSectionHtmlByHeadingAsync(DebuggingSection);
        var debuggingUiPlain = HtmlTextExtractor.ExtractText(debuggingHtml);

        // API extract
        var api = new WikiApiClient();
        var debuggingApiPlain = await api.GetSectionPlaintextAsync(ArticleTitle, DebuggingSection);

        // Normalize
        var uiNorm = TextNormalizer.Normalize(debuggingUiPlain);
        var apiNorm = TextNormalizer.Normalize(debuggingApiPlain);

        // Unique word counts
        var uiCount = TextNormalizer.UniqueWords(uiNorm).Count;
        var apiCount = TextNormalizer.UniqueWords(apiNorm).Count;

        TestContext.Out.WriteLine($"UI unique words: {uiCount}");
        TestContext.Out.WriteLine($"API unique words: {apiCount}");

        Assert.That(uiCount, Is.EqualTo(apiCount), "Unique word counts for UI and API extracts should be equal.");
    }

    [Test]
    public async Task Task2_AllTechnologyNames_AreLinks_Under_Microsoft_Development_Tools()
    {
        var pageObj = new WikipediaArticlePage(_page!);
        await pageObj.GotoAsync();

        // Find list items under the 'Microsoft development tools' subsection
        var lis = await pageObj.GetSubsectionListItemsAsync(MicrosoftDevToolsSection);
        var count = await lis.CountAsync();
        Assert.That(count, Is.GreaterThan(0), "Expected at least one technology item under the subsection.");

        // Each list item should contain at least one link with href
        for (int i = 0; i < count; i++)
        {
            var li = lis.Nth(i);
            var text = await li.InnerTextAsync();
            var anchorCount = await li.Locator("a[href]").CountAsync();
            Assert.That(anchorCount, Is.GreaterThan(0), $"Technology name '{text}' is not a text link.");
        }
    }

    [Test]
    public async Task Task3_Change_Color_To_Dark_And_Validate()
    {
        var pageObj = new WikipediaArticlePage(_page!);
        await pageObj.GotoAsync();
        await pageObj.OpenAppearanceAsync();
        await pageObj.SelectDarkAsync();

        // Wait a tick for theme to apply
        await _page!.WaitForTimeoutAsync(500);

        var isDark = await pageObj.IsDarkAppliedAsync();
        Assert.That(isDark, Is.True, "Dark appearance was not applied.");
    }
}

