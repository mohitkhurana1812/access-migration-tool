using AccessMigrationTool.API.Models;

namespace AccessMigrationTool.API.Services;

public interface ISchemaDetectorService
{
    TableSchema DetectSchema(string filePath, string tableName);
}