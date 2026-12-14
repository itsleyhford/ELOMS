namespace ELOMS.UITests.Pages;

/// <summary>The landing page an anonymous visitor sees at "/".</summary>
public class LandingPage : BasePage
{
    public LandingPage(IPage page) : base(page) { }

    protected override string Path => "/";

    public ILocator Hero => Page.Locator("[data-test=landing-hero]");
    public ILocator SignInButton => Page.Locator("[data-test=landing-login]");
    public ILocator CreateAccountButton => Page.Locator("[data-test=landing-register]");
}

/// <summary>/Home/About: what ELOMS is, the sloth scenes and the project team.</summary>
public class AboutPage : BasePage
{
    public AboutPage(IPage page) : base(page) { }

    protected override string Path => "/Home/About";

    public ILocator Title => Page.Locator("[data-test=about-title]");
    public ILocator Description => Page.Locator("[data-test=about-description]");
    public ILocator TeamMembers => Page.Locator("[data-test=team-member]");
    public ILocator TeamMemberNames => Page.Locator("[data-test=team-member-name]");
}

/// <summary>/Home/Contact: contact details and the project team.</summary>
public class ContactPage : BasePage
{
    public ContactPage(IPage page) : base(page) { }

    protected override string Path => "/Home/Contact";

    public ILocator Title => Page.Locator("[data-test=contact-title]");
    public ILocator Email => Page.Locator("[data-test=contact-email]");
    public ILocator TeamMembers => Page.Locator("[data-test=contact-team-member]");
}

/// <summary>/Account/AccessDenied, shown when a role opens a page it may not use.</summary>
public class AccessDeniedPage : BasePage
{
    public AccessDeniedPage(IPage page) : base(page) { }

    protected override string Path => "/Account/AccessDenied";

    public ILocator Message => Page.Locator("[data-test=access-denied]");
}
