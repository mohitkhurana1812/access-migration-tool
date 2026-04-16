namespace AccessMigrationTool.API.Models;

public class TableSchema
{
    public string Name { get; set; } = string.Empty;
    public List<ColumnSchema> Columns { get; set; } = new();
    public int RowCount { get; set; }
    public List<string> SampleData { get; set; } = new();
}