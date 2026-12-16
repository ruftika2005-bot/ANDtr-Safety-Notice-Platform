using ANDtr_Safety_Notice_Platform.Data;
using ANDtr_Safety_Notice_Platform.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using System.Globalization;

namespace ANDtr_Safety_Notice_Platform.Services.FDA
{
    public class FDAImportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public FDAImportService(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private string GetFilePath()
        {
            string filePath = Path.Combine(
                _environment.ContentRootPath,
                "Data",
                "FDA_100_Records.csv"
            );

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "FDA CSV file was not found.", filePath);
            }

            return filePath;
        }

        private static string GetValue(
            string[] row,
            Dictionary<string, int> columns,
            string column)
        {
            return columns.TryGetValue(column, out int index)
                && index < row.Length
                ? row[index]?.Trim() ?? ""
                : "";
        }

        private static Dictionary<string, int> ReadHeaders(
            TextFieldParser parser)
        {
            string[]? headers = parser.ReadFields();

            if (headers == null)
                throw new InvalidDataException(
                    "CSV headers are missing.");

            return headers
                .Select((name, index) => new { name, index })
                .ToDictionary(
                    x => x.name.Trim(),
                    x => x.index,
                    StringComparer.OrdinalIgnoreCase
                );
        }

        private static TextFieldParser CreateParser(string filePath)
        {
            var parser = new TextFieldParser(filePath);

            parser.TextFieldType = FieldType.Delimited;
            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = true;

            return parser;
        }

        public async Task<string> PreviewAsync()
        {
            string filePath = GetFilePath();

            int totalRecords = 0;
            int invalidRecords = 0;
            int duplicateRecords = 0;
            int existingRecords = 0;
            int readyToImport = 0;

            var recallNumbers = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            using var parser = CreateParser(filePath);

            var columns = ReadHeaders(parser);

            while (!parser.EndOfData)
            {
                string[]? row = parser.ReadFields();

                if (row == null)
                    continue;

                totalRecords++;

                string recallNumber =
                    GetValue(row, columns, "RECALL_NUMBER");

                string tradeName =
                    GetValue(row, columns, "TRADE_NAME");

                string firmName =
                    GetValue(row, columns, "FIRM_NAME");

                if (string.IsNullOrWhiteSpace(recallNumber) ||
                    string.IsNullOrWhiteSpace(tradeName) ||
                    string.IsNullOrWhiteSpace(firmName))
                {
                    invalidRecords++;
                    continue;
                }

                if (!recallNumbers.Add(recallNumber))
                {
                    duplicateRecords++;
                    continue;
                }

                bool exists = await _context.Notices
                    .AnyAsync(n =>
                        n.Notice_Reference == recallNumber);

                if (exists)
                {
                    existingRecords++;
                    continue;
                }

                readyToImport++;
            }

            return
                "FDA IMPORT PREVIEW\n\n" +
                $"Total CSV records: {totalRecords}\n" +
                $"Invalid records: {invalidRecords}\n" +
                $"Duplicate records in CSV: {duplicateRecords}\n" +
                $"Already existing in database: {existingRecords}\n" +
                $"Ready to import: {readyToImport}\n\n" +
                "No database records were changed.";
        }

        public async Task<int> ImportAsync()
        {
            string filePath = GetFilePath();

            Console.WriteLine(
                "FDA CSV file found: " + filePath);

            int importedCount = 0;

            var importedRecallNumbers = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            using var parser = CreateParser(filePath);

            var columns = ReadHeaders(parser);

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                while (!parser.EndOfData)
                {
                    string[]? row = parser.ReadFields();

                    if (row == null)
                        continue;

                    string recallNumber =
                        GetValue(row, columns, "RECALL_NUMBER");

                    string tradeName =
                        GetValue(row, columns, "TRADE_NAME");

                    string firmName =
                        GetValue(row, columns, "FIRM_NAME");

                    if (string.IsNullOrWhiteSpace(recallNumber) ||
                        string.IsNullOrWhiteSpace(tradeName) ||
                        string.IsNullOrWhiteSpace(firmName))
                    {
                        continue;
                    }

                    // Prevent duplicate recall numbers in CSV.
                    if (!importedRecallNumbers.Add(recallNumber))
                        continue;

                    // Prevent duplicate notices in database.
                    bool alreadyExists = await _context.Notices
                        .AnyAsync(n =>
                            n.Notice_Reference == recallNumber);

                    if (alreadyExists)
                        continue;

                    // Find or create manufacturer.
                    var manufacturer = await _context.Manufacturers
                        .FirstOrDefaultAsync(m =>
                            m.Manufacturer_Name == firmName);

                    if (manufacturer == null)
                    {
                        manufacturer = new Manufacturer
                        {
                            Manufacturer_Name = firmName,
                            Country = ""
                        };

                        _context.Manufacturers.Add(manufacturer);

                        await _context.SaveChangesAsync();
                    }

                    // Read FDA product classification.
                    string productCodeName =
                        GetValue(row, columns, "Product Code Name");

                    // Match FDA product classification with existing equipment types.
                    var equipmentTypes = await _context.EquipmentTypes
                        .AsNoTracking()
                        .ToListAsync();

                    string equipmentSearchText =
                        (productCodeName + " " + tradeName).ToLowerInvariant();

                    EquipmentType? matchedEquipment = equipmentTypes.FirstOrDefault(e =>
                        !string.IsNullOrWhiteSpace(e.Type_Name) &&
                        equipmentSearchText.Contains(e.Type_Name.ToLowerInvariant()));

                    if (matchedEquipment == null)
                    {
                        if (equipmentSearchText.Contains("infusion") ||
                            equipmentSearchText.Contains("infusion pump"))
                        {
                            matchedEquipment = equipmentTypes.FirstOrDefault(e =>
                                e.Type_Name.Contains("Infusion Pump"));
                        }
                        else if (equipmentSearchText.Contains("ventilator"))
                        {
                            matchedEquipment = equipmentTypes.FirstOrDefault(e =>
                                e.Type_Name.Contains("Ventilator"));
                        }
                        else if (equipmentSearchText.Contains("defibrillator"))
                        {
                            matchedEquipment = equipmentTypes.FirstOrDefault(e =>
                                e.Type_Name.Contains("Defibrillator"));
                        }
                    }

                    string recallClass =
                        GetValue(row, columns, "RECALL_CLASS");

                    string severity = recallClass.StartsWith("1")
                        ? "High"
                        : recallClass.StartsWith("2")
                            ? "Medium"
                            : "Low";

                    DateTime.TryParse(
                        GetValue(row, columns, "POSTED_INTERNET_DT"),
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime publishedDate
                    );

                    DateTime? ParseOptionalDate(string value)
                    {
                        if (DateTime.TryParse(
                            value,
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime date))
                        {
                            return date;
                        }

                        return null;
                    }

                    var notice = new Notice
                    {
                        Title = tradeName,

                        Manufacturer = firmName,
                        Manufacturer_ID = manufacturer.Manufacturer_ID,

                        // FDA classification is stored separately.
                        EquipmentType = matchedEquipment?.Type_Name ?? "Not specified",
                        EquipmentType_ID = matchedEquipment?.EquipmentType_ID,

                        Description = GetValue(
                            row, columns, "PRODUCT_DESCRIPTION"),

                        HazardRisk = GetValue(
                            row, columns, "MANUFACTURER_RECALL_REASON"),

                        Severity = severity,
                        RecallClass = recallClass,

                        Notice_Reference = recallNumber,

                        SourceUrl = GetValue(
                            row, columns, "WEB_ADDRESS"),

                        DatePublished = publishedDate == default
                            ? DateTime.Now
                            : publishedDate,

                        ProductCode = GetValue(
                            row, columns, "PRODUCT CODE"),

                        ProductCodeName = productCodeName,

                        RegulationNumber = GetValue(
                            row, columns, "Regulation Number"),

                        FEINumber = GetValue(
                            row, columns, "FEI_NUMBER"),

                        ClassificationDate = ParseOptionalDate(
                            GetValue(row, columns,
                                "CENTER_CLASSIFICATION_DT")),

                        TerminationDate = ParseOptionalDate(
                            GetValue(row, columns,
                                "TERMINATION_DT")),

                        Summary = "",
                        RecommendedAction = "",
                        Model = "",
                        Serial_Numbers = ""
                    };

                    _context.Notices.Add(notice);

                    await _context.SaveChangesAsync();

                    importedCount++;
                }

                await transaction.CommitAsync();

                return importedCount;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}