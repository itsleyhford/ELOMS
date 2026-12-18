namespace ELOMS.UITests.Pages;

/// <summary>/Account/AccessDenied, shown when a role opens a page it may not use.</summary>
public class AccessDeniedPage : BasePage
{
    public AccessDeniedPage(IPage page) : base(page) { }

    protected override string Path => "/Account/AccessDenied";

    public ILocator Message => Page.Locator("[data-test=access-denied]");
}
