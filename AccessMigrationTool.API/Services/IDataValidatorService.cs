using AccessMigrationTool.API.Models;

namespace AccessMigrationTool.API.Services;

public interface IDataValidatorService
{
    List<ValidationIssue> Validate(string filePath, TableSchema schema);
    List<IndexRecommendation> RecommendIndexes(TableSchema schema);
}