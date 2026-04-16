namespace AccessMigrationTool.API.DTOs;

public class UploadResponseDto
{
    public string FileId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public string Message { get; set; } = string.Empty;
}