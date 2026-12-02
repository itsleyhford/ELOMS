using System.ComponentModel.DataAnnotations;
using ELOMS.Models.Validation;

namespace ELOMS.Models.ViewModels;

public class UndertimeRequestFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Undertime date is required.")]
    [DataType(DataType.Date)]
    [DateNotBefore(30)]
    [Display(Name = "Undertime Date")]
    public DateTime? UtDate { get; set; }

    [Required(ErrorMessage = "Requested time out is required.")]
    [DataType(DataType.Time)]
    [Display(Name = "Requested Time Out")]
    public TimeSpan? RequestedTimeOut { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 500 characters.")]
    public string Reason { get; set; } = string.Empty;
}
