using ELOMS.Models;

namespace ELOMS.Models.ViewModels;

public class DashboardViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int MyPendingCount { get; set; }
    public int MyApprovedCount { get; set; }
    public int PendingApprovalsCount { get; set; }
    public int ActiveEmployeesCount { get; set; }
    public int DepartmentsCount { get; set; }
    public int PendingRegistrationsCount { get; set; }
    public List<LeaveBalance> Balances { get; set; } = new();
    public List<HistoryItemViewModel> RecentActivity { get; set; } = new();
}
