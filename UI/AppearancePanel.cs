namespace Wiki.UI;

using System.Threading.Tasks;
using Microsoft.Playwright;

public class AppearancePanel
{
    private readonly IPage _page;
    public AppearancePanel(IPage page) => _page = page;

    public ILocator DarkOption => _page.Locator("text=Dark").First;

    public async Task ChooseDarkAsync() => await DarkOption.ClickAsync();
}

