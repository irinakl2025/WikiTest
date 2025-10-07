namespace WikiTest;

using System;
using System.IO;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using Microsoft.Playwright;
using NUnit.Framework;

[SetUpFixture]
public class TestRunSetup
{
    public static ExtentReports? Extent;
    public static ExtentTest? Suite;

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        Directory.CreateDirectory("TestResults");
        var html = new ExtentHtmlReporter(Path.Combine("TestResults", $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.html"));
        //html.LoadConfig("extent-config.json");
        html.LoadConfig("C:\\Tests\\extent-config.xml");
        Extent = new ExtentReports();
        Extent.AttachReporter(html);
        Suite = Extent.CreateTest("Playwright Wiki Assignment");
    }

    [OneTimeTearDown]
    public void GlobalTeardown()
    {
        Extent?.Flush();
    }
}

public abstract class BaseUiTest
{
    protected IPlaywright? _pw;
    protected IBrowser? _browser;
    protected IBrowserContext? _context;
    protected IPage? _page;
    protected ExtentTest? _test;

    [OneTimeSetUp]
    public async System.Threading.Tasks.Task OneTimeSetup()
    {
        //_test = TestRunSetup.Suite?.CreateNode(TestContext.CurrentContext.Test.ClassName);
        _pw = await Playwright.CreateAsync();
        //await Microsoft.Playwright.Program.Main(new string[] { "install" }); // ensure browsers
        _browser = await _pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
    }

    [SetUp]
    public async System.Threading.Tasks.Task Setup()
    {
        _context = await _browser!.NewContextAsync(new BrowserNewContextOptions { });
        _page = await _context.NewPageAsync();
    }

    [TearDown]
    public async System.Threading.Tasks.Task TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Passed)
            _test?.Pass(TestContext.CurrentContext.Test.Name);
        else
            _test?.Fail(TestContext.CurrentContext.Result.Message);

        await _context!.CloseAsync();
    }

    [OneTimeTearDown]
    public async System.Threading.Tasks.Task OneTimeTearDown()
    {
        await _browser!.CloseAsync();
        _pw?.Dispose();
    }
}

