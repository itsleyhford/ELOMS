using System.ComponentModel.DataAnnotations;
using ELOMS.Models.Validation;

namespace ELOMS.Models.ViewModels;

public class OvertimeRequestFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Overtime date is required.")]
    [DataType(DataType.Date)]
    [DateNotBefore(30)]
    [Display(Name = "Overtime Date")]
    public DateTime? OtDate { get; set; }

    [Required(ErrorMessage = "Start time is required.")]
    [DataType(DataType.Time)]
    [Display(Name = "Start Time")]
    public TimeSpan? StartTime { get; set; }

    [Required(ErrorMessage = "End time is required.")]
    [DataType(DataType.Time)]
    [Display(Name = "End Time")]
    public TimeSpan? EndTime { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 500 characters.")]
    public string Reason { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartTime.HasValue && EndTime.HasValue && EndTime.Value <= StartTime.Value)
        {
            yield return new ValidationResult("End time must be after start time.", new[] { nameof(EndTime) });
        }
    }
}
