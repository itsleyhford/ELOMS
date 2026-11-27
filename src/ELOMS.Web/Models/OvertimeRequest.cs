using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Models;

public class OvertimeRequest : IApprovableRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Overtime Date")]
    public DateTime OtDate { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "Start Time")]
    public TimeSpan StartTime { get; set; }

    [DataType(DataType.Time)]
    [Display(Name = "End Time")]
    public TimeSpan EndTime { get; set; }

    public decimal Hours { get; set; }

    [Required, StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public int? ProcessedByUserId { get; set; }

    [Display(Name = "Processed At")]
    public DateTime? ProcessedAt { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public Employee? Employee { get; set; }
    public User? ProcessedBy { get; set; }

    [NotMapped]
    public RequestKind Kind => RequestKind.Overtime;
}
