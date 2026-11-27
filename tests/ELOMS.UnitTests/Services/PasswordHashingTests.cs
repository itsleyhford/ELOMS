using ELOMS.UnitTests.TestData;
using ELOMS.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace ELOMS.UnitTests.Services;

/// <summary>Login uses PasswordHasher&lt;User&gt; to hash and verify passwords.</summary>
[TestFixture]
[Category("unit")]
public class PasswordHashingTests
{
    // Hash of "Demo@1234" for the "admin" account from database/02_seed_data.sql.
    private const string SeedAdminHash = "AQAAAAIAAYagAAAAEFqG8W0a9Zkn3hRkzaJzng0JhId55xLEvF8V/F5k9ptSYRcM5+HMvMSNawahKjTd5g==";

    private PasswordHasher<User> _hasher = null!;
    private User _user = null!;

    [SetUp]
    public void SetUp()
    {
        _hasher = new PasswordHasher<User>();
        _user = new User { Username = "test.user" };
    }

    [TestCaseSource(typeof(PasswordTestData), nameof(PasswordTestData.Passwords))]
    public void HashPassword_ThenVerify_Succeeds(string password)
    {
        var hash = _hasher.HashPassword(_user, password);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(hash, Is.Not.EqualTo(password), "the plain password must never be stored");
            Assert.That(_hasher.VerifyHashedPassword(_user, hash, password), Is.EqualTo(PasswordVerificationResult.Success));
        }
    }

    [Test]
    [Description("TC-UNIT-AUTH-004 Wrong password fails verification")]
    public void VerifyHashedPassword_WrongPassword_Fails()
    {
        var hash = _hasher.HashPassword(_user, "Demo@1234");

        Assert.That(_hasher.VerifyHashedPassword(_user, hash, "demo@1234"), Is.EqualTo(PasswordVerificationResult.Failed));
    }

    [Test]
    [Description("TC-UNIT-AUTH-005 Same password gives different hashes (random salt)")]
    public void HashPassword_SamePasswordTwice_GivesDifferentHashes()
    {
        Assert.That(_hasher.HashPassword(_user, "Demo@1234"), Is.Not.EqualTo(_hasher.HashPassword(_user, "Demo@1234")));
    }

    [Test]
    [Description("TC-UNIT-AUTH-006 Seed script hash matches the documented demo password")]
    public void SeedHash_VerifiesDemoPassword()
    {
        Assert.That(_hasher.VerifyHashedPassword(_user, SeedAdminHash, "Demo@1234"), Is.EqualTo(PasswordVerificationResult.Success));
    }
}
