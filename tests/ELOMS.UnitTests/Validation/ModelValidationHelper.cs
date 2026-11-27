using System.ComponentModel.DataAnnotations;

namespace ELOMS.UnitTests.Validation;

/// <summary>Runs the same DataAnnotations validation that MVC runs on a posted form.</summary>
public static class ModelValidationHelper
{
    public static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    public static bool HasErrorFor(this List<ValidationResult> results, string member) =>
        results.Any(r => r.MemberNames.Contains(member));
}
