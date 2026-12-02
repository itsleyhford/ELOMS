using System.ComponentModel.DataAnnotations;

namespace ELOMS.Models.Validation;

/// <summary>
/// Custom validation: the date may not be more than <see cref="DaysBeforeToday"/> days in the past.
/// Example: [DateNotBefore(30)] rejects a date older than 30 days ago.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class DateNotBeforeAttribute : ValidationAttribute
{
    public int DaysBeforeToday { get; }

    public DateNotBeforeAttribute(int daysBeforeToday)
        : base("{0} cannot be more than {1} days in the past.")
    {
        DaysBeforeToday = daysBeforeToday;
    }

    public override string FormatErrorMessage(string name) =>
        string.Format(ErrorMessageString, name, DaysBeforeToday);

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // Empty values are handled by [Required].
        if (value is not DateTime date)
        {
            return ValidationResult.Success;
        }

        var earliest = DateTime.Today.AddDays(-DaysBeforeToday);
        if (date.Date < earliest)
        {
            return new ValidationResult(
                FormatErrorMessage(validationContext.DisplayName),
                new[] { validationContext.MemberName ?? string.Empty });
        }
        return ValidationResult.Success;
    }
}
