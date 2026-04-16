using AccessMigrationTool.API.Models;
using CsvHelper;
using System.Globalization;

namespace AccessMigrationTool.API.Services;

public class SchemaDetectorService : ISchemaDetectorService
{
    public TableSchema DetectSchema(string filePath, string tableName)
    {
        var schema = new TableSchema { Name = tableName };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = new List<dynamic>();
        csv.Read();
        csv.ReadHeader();
        var headers = csv.HeaderRecord!;

        while (csv.Read())
        {
            records.Add(csv.GetRecord<dynamic>());
        }

        schema.RowCount = records.Count;

        foreach (var header in headers)
        {
            var values = records
                .Select(r => (string)((IDictionary<string, object>)r)[header])
                .Where(v => !string.IsNullOrEmpty(v))
                .ToList();

            var column = new ColumnSchema
            {
                Name = header,
                IsNullable = values.Count < records.Count,
                SampleValue = values.FirstOrDefault() ?? "NULL"
            };

            column.DetectedType = DetectDataType(values);
            column.SqlServerType = MapToSqlServerType(column.DetectedType, values, header);
            column.MaxLength = values.Any() ? values.Max(v => v.Length) : 0;

            if (header.Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                header.Equals($"{tableName}Id", StringComparison.OrdinalIgnoreCase))
            {
                column.IsPrimaryKey = true;
            }

            schema.Columns.Add(column);
        }
        schema.SampleData = records
            .Take(3)
            .Select(r => string.Join(", ",
                ((IDictionary<string, object>)r).Values))
            .ToList();

        return schema;
    }

    private string DetectDataType(List<string> values)
    {
        if (!values.Any()) return "TEXT";

        if (values.All(v =>
            v.Equals("true", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("false", StringComparison.OrdinalIgnoreCase) ||
            v == "0" || v == "1" ||
            v.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
            v.Equals("no", StringComparison.OrdinalIgnoreCase)))
            return "BOOLEAN";

        if (values.All(v => DateTime.TryParse(v, out _)))
            return "DATETIME";

        var dateCount = values.Count(v => DateTime.TryParse(v, out _));
        if (dateCount > 0 && (double)dateCount / values.Count > 0.8)
            return "DATETIME";

        if (values.All(v => decimal.TryParse(v,
            NumberStyles.Any,
            CultureInfo.InvariantCulture, out _)))
        {
            if (values.Any(v => v.Contains('.')))
                return "DECIMAL";
            return "INTEGER";
        }

        if (values.All(v => int.TryParse(v, out _)))
            return "INTEGER";

        return "TEXT";
    }

   private string MapToSqlServerType(string detectedType, List<string> values, string columnName = "")
{
    var financialKeywords = new[] { "amount", "price", "cost", "balance", "fee" };
    if (financialKeywords.Any(f =>
        columnName.Contains(f, StringComparison.OrdinalIgnoreCase)) &&
        detectedType == "INTEGER")
        return "DECIMAL(18,2)";

    return detectedType switch
    {
        "INTEGER" => "INT",
        "DECIMAL" => "DECIMAL(18,2)",
        "DATETIME" => "DATETIME",
        "BOOLEAN" => "BIT",
        "TEXT" => values.Any() && values.Max(v => v.Length) > 255
            ? "NVARCHAR(MAX)"
            : $"NVARCHAR({Math.Min(values.Max(v => v.Length) * 2, 500)})",
        _ => "NVARCHAR(MAX)"
    };
}
}