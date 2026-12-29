using Dapper;
using Microsoft.Data.SqlClient;
using LmsDapper;

// SQL Server Express instance
const string ConnectionString =
    "Server=.\\SQLEXPRESS;Database=LmsTrainingLab;Trusted_Connection=True;TrustServerCertificate=True";

// D01
Console.WriteLine($"{"Page",-6}{"Course Code",-14}{"Course Title",-45}{"Credit Hours",-14}Department");
await PrintPageAsync(1, "CS", "data", 3);
await PrintPageAsync(2);

async Task PrintPageAsync(int page, string? departmentCode = null,
                          string? titleText = null, int? minHours = null)
{
    using var connection = new SqlConnection(ConnectionString);

    //filter only when it has a value
    var filters = new List<string>();
    var parameters = new DynamicParameters();

    if (!string.IsNullOrWhiteSpace(departmentCode))
    {
        filters.Add("d.Code = @DepartmentCode");
        parameters.Add("DepartmentCode", departmentCode);
    }

    if (!string.IsNullOrWhiteSpace(titleText))
    {
        filters.Add("c.Title LIKE @TitlePattern");
        parameters.Add("TitlePattern", $"%{titleText}%");
    }

    if (minHours.HasValue)
    {
        filters.Add("c.CreditHours >= @MinHours");
        parameters.Add("MinHours", minHours.Value);
    }

    var where = filters.Count > 0 ? "WHERE " + string.Join(" AND ", filters) : "";

    //sort and page
    const int pageSize = 10;
    parameters.Add("Offset", (page - 1) * pageSize);
    parameters.Add("PageSize", pageSize);

    var sql = $"""
        SELECT c.Code,
               c.Title,
               c.CreditHours,
               d.Name AS DepartmentName
        FROM academic.Courses AS c
        INNER JOIN academic.Departments AS d ON d.Id = c.DepartmentId
        {where}
        ORDER BY c.Title, c.Code
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
        """;

    // map to CourseRow
    var rows = (await connection.QueryAsync<CourseRow>(sql, parameters)).ToList();

    // print
    if (rows.Count == 0)
        Console.WriteLine($"{page,-6}(no rows)");

    foreach (var r in rows)
        Console.WriteLine($"{page,-6}{r.Code,-14}{r.Title,-45}{r.CreditHours,-14}{r.DepartmentName}");
}
async Task LoginAsync(string email)
{
    using var connection = new SqlConnection(ConnectionString);
    var user = await connection.QuerySingleOrDefaultAsync<LoginUser>(
        """
        SELECT Id, FirstName, CAST(Status AS nvarchar(30)) AS Status
        FROM [identity].Users
        WHERE Email = @Email;
        """,
        new { Email = email });

    Console.WriteLine(user is null
        ? "wrong e-mail or password"
        : $"welcome {user.FirstName}");
}

string existingEmail;
using (var connection = new SqlConnection(ConnectionString))
{
    existingEmail = await connection.QueryFirstAsync<string>(
        "SELECT TOP (1) Email FROM [identity].Users ORDER BY Email;");
}

Console.WriteLine("\nOutput");
await LoginAsync(existingEmail);
await LoginAsync("Aya@simulation.academy");
record CourseRow(string Code, string Title, decimal CreditHours, string DepartmentName);
