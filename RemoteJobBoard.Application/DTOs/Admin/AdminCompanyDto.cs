namespace RemoteJobBoard.Application.DTOs.Admin;

public class AdminCompanyDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string? Location { get; set; }
    public string? Industry { get; set; }
    public string? Website { get; set; }
    public bool IsVerified { get; set; }
    public string OwnerName { get; set; } = "";
    public string OwnerEmail { get; set; } = "";
    public int JobPostCount { get; set; }
    public DateTime CreatedAt { get; set; }
}