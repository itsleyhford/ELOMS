using System.ComponentModel.DataAnnotations;
using ELOMS.Web.Validation;

namespace ELOMS.UnitTests.Validation;

[TestFixture]
[Category("unit")]
public class DateNotBeforeAttributeTests
{
    private DateNotBeforeAttribute _attribute = null!;

    [SetUp]
    public void SetUp()
    {
        _attribute = new DateNotBeforeAttribute(30);
    }

    [TestCase(0, ExpectedResult = true)]
    [TestCase(30, ExpectedResult = true)]
    [TestCase(31, ExpectedResult = false)]
    [TestCase(-10, ExpectedResult = true)]
    [Description("TC-UNIT-VAL-001 Date may be at most 30 days in the past")]
    public bool IsValid_ChecksDaysAgo(int daysAgo)
    {
        var context = new ValidationContext(new object()) { DisplayName = "Overtime Date", MemberName = "OtDate" };
        return _attribute.GetValidationResult(DateTime.Today.AddDays(-daysAgo), context) == ValidationResult.Success;
    }

    [Test]
    [Description("TC-UNIT-VAL-002 Empty value is left to [Required]")]
    public void IsValid_Null_IsSuccess()
    {
        Assert.That(_attribute.IsValid(null), Is.True);
    }

    [Test]
    [Description("TC-UNIT-VAL-003 Error message names the field and the limit")]
    public void FormatErrorMessage_IncludesNameAndDays()
    {
        Assert.That(_attribute.FormatErrorMessage("Overtime Date"), Is.EqualTo("Overtime Date cannot be more than 30 days in the past."));
    }
}
