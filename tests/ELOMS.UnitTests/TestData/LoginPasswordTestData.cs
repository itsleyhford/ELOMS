namespace ELOMS.UnitTests.TestData;

public static class PasswordTestData
{
    public static IEnumerable<TestCaseData> Passwords
    {
        get
        {
            yield return new TestCaseData("Demo@1234").SetDescription("TC-UNIT-AUTH-001 Demo password");
            yield return new TestCaseData("a much longer pass phrase 123!").SetDescription("TC-UNIT-AUTH-002 Long pass phrase");
            yield return new TestCaseData("ñandú-Ünïcødé").SetDescription("TC-UNIT-AUTH-003 Unicode password");
        }
    }
}
