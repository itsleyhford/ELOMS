using ELOMS.UITests.Utils;

namespace ELOMS.UITests.Tests.General;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
[Category("smoke")]
public class AboutContactTests : BaseTest
{
    [Test]
    [Description("TC-GEN-001 About page loads and shows the team names")]
    public async Task AboutPage_ShowsDescriptionAndTeam()
    {
        await AboutPage.Navigate();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await AboutPage.GetTitle(), Is.EqualTo("About ELOMS"));
            Assert.That(await AboutPage.GetDescription(), Does.Contain("leave applications"));
            Assert.That(await AboutPage.GetTeamMemberNames(), Is.EqualTo(TestConfig.TeamMembers));
        }
    }

    [Test]
    [Description("TC-GEN-002 Contact page loads and shows contact details and team")]
    public async Task ContactPage_ShowsDetailsAndTeam()
    {
        await ContactPage.Navigate();

        var team = await ContactPage.GetTeamMembers();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(await ContactPage.GetTitle(), Is.EqualTo("Contact Us"));
            Assert.That(await ContactPage.GetEmail(), Does.Contain("@"));
            Assert.That(team, Has.Count.EqualTo(TestConfig.TeamMembers.Length));
            Assert.That(team[0], Does.StartWith(TestConfig.TeamMembers[0]));
        }
    }
}
