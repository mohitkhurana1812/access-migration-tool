using AccessMigrationTool.API.Models;

namespace AccessMigrationTool.API.Services;

public interface ISqlGeneratorService
{
    string GenerateCreateTableScript(TableSchema schema);
    string GenerateInsertScript(string filePath, TableSchema schema);
}