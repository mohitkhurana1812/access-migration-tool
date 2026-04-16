namespace AccessMigrationTool.API.Models;

public class ValidationIssue
{
    public string Column { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public int AffectedRows { get; set; }
}