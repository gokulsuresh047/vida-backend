namespace MSK_backend.Domain;

public class Suggestion
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string EmployeeId { get; set; } = "";
    public string Type { get; set; } = "exercise";     // exercise|equipment|behavioural|lifestyle
    public string Description { get; set; } = "";
    public string Status { get; set; } = "pending";    // pending|in_progress|completed|dismissed|overdue
    public string Priority { get; set; } = "medium";   // low|medium|high
    public string Source { get; set; } = "admin";      // vida|admin
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    public DateTime DateUpdated { get; set; } = DateTime.UtcNow;
    public DateTime? DateCompleted { get; set; }
    public string? Notes { get; set; }
    public string? CreatedBy { get; internal set; }
}

