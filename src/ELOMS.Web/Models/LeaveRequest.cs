using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Models;

public class LeaveRequest : IApprovableRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }

    [Display(Name = "Leave Type")]
    public int LeaveTypeId { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; }

    [Display(Name = "Total Days")]
    public decimal TotalDays { get; set; }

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
    public LeaveType? LeaveType { get; set; }
    public User? ProcessedBy { get; set; }

    [NotMapped]
    public RequestKind Kind => RequestKind.Leave;
}
