namespace AccessMigrationTool.API.Models;

public class ColumnSchema
{
    public string Name { get; set; } = string.Empty;
    public string DetectedType { get; set; } = string.Empty;
    public string SqlServerType { get; set; } = string.Empty;
    public int MaxLength { get; set; }
    public bool IsNullable { get; set; }
    public bool IsPrimaryKey { get; set; }
    public bool HasDataQualityIssues { get; set; }
    public string SampleValue { get; set; } = string.Empty;
}