namespace AccessMigrationTool.API.DTOs;

public class AnalysisResultDto
{
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int TotalRows { get; set; }
    public int TotalColumns { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }
    public bool IsReadyToMigrate { get; set; }
    public List<ColumnInfoDto> Columns { get; set; } = new();
    public List<ValidationIssueDto> Issues { get; set; } = new();
    public List<IndexRecommendationDto> IndexRecommendations { get; set; } = new();
}

public class ColumnInfoDto
{
    public string Name { get; set; } = string.Empty;
    public string DetectedType { get; set; } = string.Empty;
    public string SqlServerType { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
    public string SampleValue { get; set; } = string.Empty;
}

public class ValidationIssueDto
{
    public string Column { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public int AffectedRows { get; set; }
}
