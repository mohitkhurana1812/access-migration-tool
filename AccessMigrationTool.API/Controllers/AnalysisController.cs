using AccessMigrationTool.API.DTOs;
using AccessMigrationTool.API.Models;
using AccessMigrationTool.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AccessMigrationTool.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalysisController : ControllerBase
{
      private readonly ISchemaDetectorService _schemaDetector;
      private readonly IDataValidatorService _dataValidator;
      private readonly ISqlGeneratorService _sqlGenerator;
      private readonly IConfiguration _configuration;
      private readonly ILogger<AnalysisController> _logger;

      public AnalysisController(
    ISchemaDetectorService schemaDetector,
    IDataValidatorService dataValidator,
    ISqlGeneratorService sqlGenerator,
    IConfiguration configuration,
    ILogger<AnalysisController> logger)
{
    _schemaDetector = schemaDetector;
    _dataValidator = dataValidator;
    _sqlGenerator = sqlGenerator;
    _configuration = configuration;
    _logger = logger;
}

      [HttpPost("upload")]
      public async Task<IActionResult> Upload(IFormFile file)
      {
      
            if (file == null || file.Length == 0)
                  return BadRequest(new { error = "No file uploaded" });

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".csv")
                  return BadRequest(new { error = "Only CSV files are supported" });

            var maxSizeMB = _configuration.GetValue<int>("FileUpload:MaxFileSizeMB");
            if (file.Length > maxSizeMB * 1024 * 1024)
                  return BadRequest(new { error = $"File size exceeds {maxSizeMB}MB limit" });

            var tempPath = _configuration["FileUpload:TempStoragePath"]!;
            Directory.CreateDirectory(tempPath);

            var fileId = Guid.NewGuid().ToString();
            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            var filePath = Path.Combine(tempPath, $"{fileId}.csv");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                  await file.CopyToAsync(stream);
            }

            var schema = _schemaDetector.DetectSchema(filePath, fileName);

            _logger.LogInformation(
                "File uploaded: {FileName}, Rows: {RowCount}",
                file.FileName, schema.RowCount);

            return Ok(new UploadResponseDto
            {
                  FileId = fileId,
                  FileName = file.FileName,
                  RowCount = schema.RowCount,
                  Message = $"File uploaded successfully — {schema.RowCount} rows detected"
            });
      }

      [HttpGet("{fileId}")]
      public IActionResult Analyze(string fileId)
      {
            var tempPath = _configuration["FileUpload:TempStoragePath"]!;
            var filePath = Path.Combine(tempPath, $"{fileId}.csv");

            if (!System.IO.File.Exists(filePath))
                  return NotFound(new { error = "File not found — it may have expired" });

            
            var fileName = fileId;

            var schema = _schemaDetector.DetectSchema(filePath, "MigratedTable");

      
            var issues = _dataValidator.Validate(filePath, schema);

            var indexRecommendations = _dataValidator.RecommendIndexes(schema);
            var result = new AnalysisResultDto
            {
                  FileId = fileId,
                  FileName = fileName,
                  TotalRows = schema.RowCount,
                  TotalColumns = schema.Columns.Count,
                  ErrorCount = issues.Count(i => i.Severity == "Error"),
                  WarningCount = issues.Count(i => i.Severity == "Warning"),
                  IsReadyToMigrate = !issues.Any(i => i.Severity == "Error"),
                  Columns = schema.Columns.Select(c => new ColumnInfoDto
                  {
                        Name = c.Name,
                        DetectedType = c.DetectedType,
                        SqlServerType = c.SqlServerType,
                        IsNullable = c.IsNullable,
                        SampleValue = c.SampleValue
                  }).ToList(),
                  Issues = issues.Select(i => new ValidationIssueDto
                  {
                        Column = i.Column,
                        Type = i.Type,
                        Severity = i.Severity,
                        Message = i.Message,
                        Recommendation = i.Recommendation,
                        AffectedRows = i.AffectedRows
                  }).ToList(),
                  IndexRecommendations = indexRecommendations.Select(r =>
                      new IndexRecommendationDto
                      {
                            Column = r.Column,
                            Reason = r.Reason,
                            Script = r.Script
                      }).ToList()
            };

            return Ok(result);
      }

      [HttpGet("{fileId}/scripts")]
      public IActionResult GetScripts(string fileId, [FromQuery] string tableName = "MigratedTable")
      {
            var tempPath = _configuration["FileUpload:TempStoragePath"]!;
            var filePath = Path.Combine(tempPath, $"{fileId}.csv");

            if (!System.IO.File.Exists(filePath))
                  return NotFound(new { error = "File not found" });

            var schema = _schemaDetector.DetectSchema(filePath, tableName);
            var createScript = _sqlGenerator.GenerateCreateTableScript(schema);
            var insertScript = _sqlGenerator.GenerateInsertScript(filePath, schema);

            return Ok(new
            {
                  tableName,
                  createTableScript = createScript,
                  insertScript = insertScript,
                  totalRows = schema.RowCount
            });
      }

}