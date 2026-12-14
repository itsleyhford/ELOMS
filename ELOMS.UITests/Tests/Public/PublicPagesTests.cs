using ELOMS.UITests.Pages;
using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.Public;

// The pages anyone can open without signing in: Landing, About and Contact.
// Instructor rule: the About and Contact links show ONLY to signed-out visitors,
// and both pages list the 4 team members.
[TestFixture]
[Category("Public")]
public class PublicPagesTests : BaseTest
{
    private static readonly string[] TeamNames =
    {
        "Denmark T. Arenas", "Lifford E. Lawas", "Russle Jude S. Navarro", "Anthony John Plaza"
    };

    [Test, Order(1), Category("smoke")]
    public async Task Landing_ShowsHeroAndSignInButtons()
    {
        var landing = new LandingPage(Page);
        await landing.GoToAsync();

        var heroShown = await landing.Hero.IsVisibleAsync();
        var signInShown = await landing.SignInButton.IsVisibleAsync();
        var createShown = await landing.CreateAccountButton.IsVisibleAsync();
        var aboutShown = await landing.AboutLink.IsVisibleAsync();
        var contactShown = await landing.ContactLink.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(heroShown, Is.True);
            Assert.That(signInShown, Is.True);
            Assert.That(createShown, Is.True);
            Assert.That(aboutShown, Is.True, "About link shows when signed out");
            Assert.That(contactShown, Is.True, "Contact link shows when signed out");
        });
    }

    [Test, Order(2), Category("regression")]
    public async Task Landing_SignInButton_OpensLogin()
    {
        var landing = new LandingPage(Page);
        await landing.GoToAsync();

        await landing.SignInButton.ClickAsync();

        Assert.That(Page.Url, Does.Contain("/Account/Login"));
    }

    [Test, Order(3), Category("regression")]
    public async Task Landing_CreateAccountButton_OpensRegister()
    {
        var landing = new LandingPage(Page);
        await landing.GoToAsync();

        await landing.CreateAccountButton.ClickAsync();

        Assert.That(Page.Url, Does.Contain("/Account/Register"));
    }

    [Test, Order(4), Category("smoke")]
    public async Task About_ShowsDescriptionAndTheTeam()
    {
        var landing = new LandingPage(Page);
        await landing.GoToAsync();
        await landing.AboutLink.ClickAsync();

        var about = new AboutPage(Page);
        var names = await about.TeamMemberNames.AllInnerTextsAsync();
        var title = await about.Title.InnerTextAsync();

        Assert.Multiple(() =>
        {
            Assert.That(Page.Url, Does.Contain("/Home/About"));
            Assert.That(title, Does.Contain("About ELOMS"));
            Assert.That(names, Is.EquivalentTo(TeamNames), "All 4 team members are listed");
        });
    }

    [Test, Order(5), Category("smoke")]
    public async Task Contact_ShowsEmailAndTheTeam()
    {
        var landing = new LandingPage(Page);
        await landing.GoToAsync();
        await landing.ContactLink.ClickAsync();

        var contact = new ContactPage(Page);
        var title = await contact.Title.InnerTextAsync();
        var email = await contact.Email.InnerTextAsync();
        var team = string.Join("\n", await contact.TeamMembers.AllInnerTextsAsync());

        Assert.Multiple(() =>
        {
            Assert.That(title, Is.EqualTo("Contact Us"));
            Assert.That(email, Does.Contain("@"));
            foreach (var name in TeamNames)
            {
                Assert.That(team, Does.Contain(name));
            }
        });
    }

    // [TestCase] runs once per role: after signing in, About and Contact are gone from the menu.
    [Order(6), Category("regression")]
    [TestCase(TestConfig.AdminUser)]
    [TestCase(TestConfig.ManagerUser)]
    [TestCase(TestConfig.EmployeeUser)]
    public async Task SignedIn_DoesNotShowAboutOrContactLinks(string username)
    {
        await LoginAsAsync(username);
        var dashboard = new DashboardPage(Page);

        var aboutLinks = await dashboard.AboutLink.CountAsync();
        var contactLinks = await dashboard.ContactLink.CountAsync();
        var dashboardShown = await dashboard.Title.IsVisibleAsync();

        Assert.Multiple(() =>
        {
            Assert.That(aboutLinks, Is.EqualTo(0));
            Assert.That(contactLinks, Is.EqualTo(0));
            Assert.That(dashboardShown, Is.True, "Signed-in users see the dashboard at /, not the landing page");
        });
    }
}
