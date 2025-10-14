namespace MSK_backend.Domain;

public class Employee
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Department { get; set; } = "";
    public string? RiskLevel { get; set; } // "low" | "medium" | "high"
}

