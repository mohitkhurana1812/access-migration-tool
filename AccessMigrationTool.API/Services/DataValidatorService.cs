using AccessMigrationTool.API.Models;
using CsvHelper;
using System.Globalization;

namespace AccessMigrationTool.API.Services;

public class DataValidatorService : IDataValidatorService
{
    public List<ValidationIssue> Validate(string filePath, TableSchema schema)
    {
        var issues = new List<ValidationIssue>();
        var records = ReadAllRecords(filePath, schema);

        foreach (var column in schema.Columns)
        {
            var values = records.Select(r =>
                r.ContainsKey(column.Name) ? r[column.Name] : string.Empty).ToList();
            var nullCount = values.Count(v => string.IsNullOrWhiteSpace(v));
            if (nullCount > 0)
            {
                issues.Add(new ValidationIssue
                {
                    Column = column.Name,
                    Type = "NullValues",
                    Severity = column.IsNullable ? "Warning" : "Error",
                    Message = $"{nullCount} empty values found in '{column.Name}'",
                    Recommendation = column.IsNullable
                        ? "Consider adding default values"
                        : "Fill missing values before migration — column is required",
                    AffectedRows = nullCount
                });
            }

            if (column.IsPrimaryKey)
            {
                var nonEmpty = values.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
                var duplicates = nonEmpty
                    .GroupBy(v => v)
                    .Where(g => g.Count() > 1)
                    .Sum(g => g.Count() - 1);

                if (duplicates > 0)
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "DuplicatePrimaryKey",
                        Severity = "Error",
                        Message = $"{duplicates} duplicate values in primary key '{column.Name}'",
                        Recommendation = "Remove or resolve duplicates before migration",
                        AffectedRows = duplicates
                    });
                }
            }

            if (column.DetectedType == "INTEGER")
            {
                var invalidCount = values
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Count(v => !int.TryParse(v, out _));

                if (invalidCount > 0)
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "TypeMismatch",
                        Severity = "Warning",
                        Message = $"{invalidCount} values in '{column.Name}' cannot convert to INT",
                        Recommendation = "Fix invalid values or change column type to NVARCHAR",
                        AffectedRows = invalidCount
                    });
                }
            }

            if (column.DetectedType == "DATETIME" || column.Name.Contains("Date"))
            {
                var invalidDates = values
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Count(v => !DateTime.TryParse(v, out _));

                if (invalidDates > 0)
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "InvalidDate",
                        Severity = "Error",
                        Message = $"{invalidDates} invalid date values in '{column.Name}'",
                        Recommendation = "Fix invalid dates — use consistent format yyyy-MM-dd",
                        AffectedRows = invalidDates
                    });
                }

                var validDates = values.Where(v =>
                    !string.IsNullOrWhiteSpace(v) && DateTime.TryParse(v, out _)).ToList();

                var formats = validDates
                    .Select(v => DetectDateFormat(v))
                    .Distinct()
                    .ToList();

                if (formats.Count > 1)
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "InconsistentDateFormat",
                        Severity = "Warning",
                        Message = $"Multiple date formats detected in '{column.Name}': {string.Join(", ", formats)}",
                        Recommendation = "Standardize all dates to yyyy-MM-dd format",
                        AffectedRows = validDates.Count
                    });
                }
            }

            if (column.Name.Equals("State", StringComparison.OrdinalIgnoreCase))
            {
                var inconsistentStates = values
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Where(v => v.Length > 2)
                    .ToList();

                if (inconsistentStates.Any())
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "InconsistentFormat",
                        Severity = "Warning",
                        Message = $"{inconsistentStates.Count} state values not using 2-letter code: {string.Join(", ", inconsistentStates.Distinct())}",
                        Recommendation = "Standardize state values to 2-letter codes (UT, WY, NV, AZ)",
                        AffectedRows = inconsistentStates.Count
                    });
                }
            }

            if (column.Name.Equals("Phone", StringComparison.OrdinalIgnoreCase))
            {
                var phoneFormats = values
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Select(v => DetectPhoneFormat(v))
                    .Distinct()
                    .ToList();

                if (phoneFormats.Count > 1)
                {
                    issues.Add(new ValidationIssue
                    {
                        Column = column.Name,
                        Type = "InconsistentPhoneFormat",
                        Severity = "Warning",
                        Message = $"Multiple phone formats detected: {string.Join(", ", phoneFormats)}",
                        Recommendation = "Standardize all phone numbers to one format e.g. 801-555-1234",
                        AffectedRows = values.Count
                    });
                }
            }
        }

var allRowStrings = new List<string>();

using var dupReader = new StreamReader(filePath);
using var dupCsv = new CsvReader(dupReader, CultureInfo.InvariantCulture);

dupCsv.Read();
dupCsv.ReadHeader();

while (dupCsv.Read())
{
    var rowValues = new List<string>();

    var columnsToCompare = schema.Columns
        .Where(c => !c.IsPrimaryKey &&
               !c.Name.Equals("FarmerId", StringComparison.OrdinalIgnoreCase) &&
               !c.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
        .ToList();

    foreach (var col in columnsToCompare)
    {
        try
        {
            rowValues.Add(dupCsv.GetField(col.Name) ?? string.Empty);
        }
        catch
        {
            rowValues.Add(string.Empty);
        }
    }
    allRowStrings.Add(string.Join("|", rowValues));
}

var duplicateRowCount = allRowStrings.Count - allRowStrings.Distinct().Count();

if (duplicateRowCount > 0)
{
    issues.Add(new ValidationIssue
    {
        Column = "ALL COLUMNS",
        Type = "DuplicateRows",
        Severity = "Warning",
        Message = $"{duplicateRowCount} duplicate rows found (excluding ID column) — same farmer data with different IDs",
        Recommendation = "Review and remove duplicate farmer records before migration",
        AffectedRows = duplicateRowCount
    });
}

        return issues;
    }

    private List<Dictionary<string, string>> ReadAllRecords(
        string filePath, TableSchema schema)
    {
        var records = new List<Dictionary<string, string>>();

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        csv.Read();
        csv.ReadHeader();

        while (csv.Read())
        {
            var record = new Dictionary<string, string>();
            foreach (var col in schema.Columns)
            {
                try
                {
                    record[col.Name] = csv.GetField(col.Name) ?? string.Empty;
                }
                catch
                {
                    record[col.Name] = string.Empty;
                }
            }
            records.Add(record);
        }

        return records;
    }

    private string DetectDateFormat(string value)
    {
        if (DateTime.TryParseExact(value, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return "yyyy-MM-dd";

        if (DateTime.TryParseExact(value, "MM/dd/yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return "MM/dd/yyyy";

        if (DateTime.TryParseExact(value, "dd-MM-yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            return "dd-MM-yyyy";

        return "unknown format";
    }

    private string DetectPhoneFormat(string value)
    {
        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"^\d{10}$"))
            return "10 digits no separator";

        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"^\d{3}-\d{3}-\d{4}$"))
            return "###-###-####";

        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"^\(\d{3}\) \d{3}-\d{4}$"))
            return "(###) ###-####";

        if (System.Text.RegularExpressions.Regex.IsMatch(value, @"^\d{3}\.\d{3}\.\d{4}$"))
            return "###.###.####";

        return "unknown format";
    }
}