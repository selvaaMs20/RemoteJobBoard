namespace RemoteJobBoard.Application.Features.Admin.Queries.GetAdminStats;

public class AdminStatsDto
{
    public int TotalUsers { get; set; }
    public int JobSeekers { get; set; }
    public int Recruiters { get; set; }
    public int TotalCompanies { get; set; }
    public int UnverifiedCompanies { get; set; }
    public int ActiveJobPosts { get; set; }
    public int TotalApplications { get; set; }
    public int NewUsersLast7Days { get; set; }
}