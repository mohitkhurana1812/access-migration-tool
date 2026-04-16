namespace AccessMigrationTool.API.Models;

public class IndexRecommendation
{
    public string Table { get; set; } = string.Empty;
    public string Column { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Script { get; set; } = string.Empty;
}