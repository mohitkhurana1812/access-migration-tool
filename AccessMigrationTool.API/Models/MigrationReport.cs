namespace AccessMigrationTool.API.Models;

public class MigrationReport
{
    public string FileName { get; set; } = string.Empty;
    public string FileId { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public TableSchema TableSchema { get; set; } = new();
    public List<ValidationIssue> ValidationIssues { get; set; } = new();
    public List<IndexRecommendation> IndexRecommendations { get; set; } = new();
    public string CreateTableScript { get; set; } = string.Empty;
    public string InsertScript { get; set; } = string.Empty;
    public int ErrorCount => ValidationIssues.Count(i => i.Severity == "Error");
    public int WarningCount => ValidationIssues.Count(i => i.Severity == "Warning");
    public bool IsReadyToMigrate => ErrorCount == 0;
}