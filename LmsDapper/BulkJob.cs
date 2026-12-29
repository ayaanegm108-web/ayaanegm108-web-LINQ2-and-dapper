using ClosedXML.Excel;
using Microsoft.Data.SqlClient;
using RepoDb;
using System;
using System.Data;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace LmsDapper
{
    public static class BulkJob
    {
        public static async Task RunAsync(string connectionString)
        {
            const string path =
                @"C:\Users\ayaan\Desktop\SimAssignments\ayaanegm108-web-LINQ2-and-dapper\LmsLinq\student-updates.xlsx";

            GlobalConfiguration.Setup().UseSqlServer();

            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var existing = (await connection.ExecuteQueryAsync<StudentGpa>(
                    "SELECT StudentNumber, CurrentGpa FROM [identity].StudentProfiles;",
                    commandTimeout: 600))
                .ToDictionary(x => x.StudentNumber.Trim(), x => x.CurrentGpa,
                              StringComparer.OrdinalIgnoreCase);

            using var workbook = new XLWorkbook(path);
            var sheet = workbook.Worksheet("Students");

            var columns = sheet.Row(1).CellsUsed().ToDictionary(
                c => c.GetString().Trim(), c => c.Address.ColumnNumber,
                StringComparer.OrdinalIgnoreCase);

            int total = 0, rejected = 0, duplicates = 0;
            var updates = new Dictionary<string, StudentUpdate>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in sheet.RowsUsed().Skip(1))
            {
                total++;
                string Read(string name) =>
                    row.Cell(columns[name]).Value.ToString(CultureInfo.InvariantCulture).Trim();

                var number = Read("StudentNumber");
                var gpaText = Read("CurrentGpa");
                var phone = Read("EmergencyContactPhone");

                decimal? gpa = null;
                if (gpaText.Length > 0)
                {
                    if (!decimal.TryParse(gpaText, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                        || value < 0 || value > 4)
                    {
                        Console.WriteLine($"row {row.RowNumber()} rejected: invalid GPA");
                        rejected++;
                        continue;
                    }
                    gpa = value;
                }

                if (!existing.TryGetValue(number, out var currentGpa))
                {
                    Console.WriteLine($"row {row.RowNumber()} rejected: unknown student number");
                    rejected++;
                    continue;
                }

                // Step 5: the last valid row wins
                if (updates.TryGetValue(number, out var previous))
                {
                    duplicates++;
                    currentGpa = previous.CurrentGpa;
                }

                // Step 4: empty GPA keeps the current one, empty phone becomes NULL
                updates[number] = new StudentUpdate
                {
                    StudentNumber = number,
                    CurrentGpa = gpa ?? currentGpa,
                    EmergencyContactPhone = phone.Length == 0 ? null : phone
                };
            }

            // Step6
            var table = new DataTable();
            table.Columns.Add("StudentNumber", typeof(string));
            table.Columns.Add("CurrentGpa", typeof(decimal));
            table.Columns.Add("EmergencyContactPhone", typeof(string));

            foreach (var s in updates.Values)
            {
                table.Rows.Add(
                    s.StudentNumber,
                    (object?)s.CurrentGpa ?? DBNull.Value,
                    (object?)s.EmergencyContactPhone ?? DBNull.Value);
            }

            using var transaction = connection.BeginTransaction();

            var updated = await connection.BulkUpdateAsync(
                "[identity].[StudentProfiles]",
                table,
                qualifiers: Field.From("StudentNumber"),
                bulkCopyTimeout: 600,
                transaction: transaction);

            transaction.Commit();
        }
    }

    class StudentGpa
    {
        public string StudentNumber { get; set; } = "";
        public decimal? CurrentGpa { get; set; }
    }

    class StudentUpdate
    {
        public string StudentNumber { get; set; } = "";
        public decimal? CurrentGpa { get; set; }
        public string? EmergencyContactPhone { get; set; }
    }
}
