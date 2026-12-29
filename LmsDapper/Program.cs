using Dapper;
using Microsoft.Data.SqlClient;
using LmsDapper;
using System.Diagnostics;
// SQL Server Express instance
const string ConnectionString =
    "Server=.\\SQLEXPRESS;Database=LmsTrainingLab;Trusted_Connection=True;TrustServerCertificate=True";
Console.OutputEncoding = System.Text.Encoding.UTF8;

// B01
await BulkJob.RunAsync(ConnectionString);
return;

//// D01
//Console.WriteLine($"{"Page",-6}{"Course Code",-14}{"Course Title",-45}{"Credit Hours",-14}Department");
//await PrintPageAsync(1, "CS", "data", 3);
//await PrintPageAsync(2);

//async Task PrintPageAsync(int page, string? departmentCode = null,
//                          string? titleText = null, int? minHours = null)
//{
//    using var connection = new SqlConnection(ConnectionString);

//    //filter only when it has a value
//    var filters = new List<string>();
//    var parameters = new DynamicParameters();

//    if (!string.IsNullOrWhiteSpace(departmentCode))
//    {
//        filters.Add("d.Code = @DepartmentCode");
//        parameters.Add("DepartmentCode", departmentCode);
//    }

//    if (!string.IsNullOrWhiteSpace(titleText))
//    {
//        filters.Add("c.Title LIKE @TitlePattern");
//        parameters.Add("TitlePattern", $"%{titleText}%");
//    }

//    if (minHours.HasValue)
//    {
//        filters.Add("c.CreditHours >= @MinHours");
//        parameters.Add("MinHours", minHours.Value);
//    }

//    var where = filters.Count > 0 ? "WHERE " + string.Join(" AND ", filters) : "";

//    //sort and page
//    const int pageSize = 10;
//    parameters.Add("Offset", (page - 1) * pageSize);
//    parameters.Add("PageSize", pageSize);

//    var sql = $"""
//        SELECT c.Code,
//               c.Title,
//               c.CreditHours,
//               d.Name AS DepartmentName
//        FROM academic.Courses AS c
//        INNER JOIN academic.Departments AS d ON d.Id = c.DepartmentId
//        {where}
//        ORDER BY c.Title, c.Code
//        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
//        """;

//    // map to CourseRow
//    var rows = (await connection.QueryAsync<CourseRow>(sql, parameters)).ToList();

//    // print
//    if (rows.Count == 0)
//        Console.WriteLine($"{page,-6}(no rows)");

//    foreach (var r in rows)
//        Console.WriteLine($"{page,-6}{r.Code,-14}{r.Title,-45}{r.CreditHours,-14}{r.DepartmentName}");
//}
//async Task LoginAsync(string email)
//{
//    using var connection = new SqlConnection(ConnectionString);
//    var user = await connection.QuerySingleOrDefaultAsync<LoginUser>(
//        """
//        SELECT Id, FirstName, CAST(Status AS nvarchar(30)) AS Status
//        FROM [identity].Users
//        WHERE Email = @Email;
//        """,
//        new { Email = email });

//    Console.WriteLine(user is null
//        ? "wrong e-mail or password"
//        : $"welcome {user.FirstName}");
//}

//string existingEmail;
//using (var connection = new SqlConnection(ConnectionString))
//{
//    existingEmail = await connection.QueryFirstAsync<string>(
//        "SELECT TOP (1) Email FROM [identity].Users ORDER BY Email;");
//}

//Console.WriteLine("\nOutput");
//await LoginAsync(existingEmail);
//await LoginAsync("Aya@simulation.academy");

////D03
//using (var connection = new SqlConnection(ConnectionString))
//{
//    Console.WriteLine();

//    var existingId = await connection.QueryFirstOrDefaultAsync<int?>(
//        "SELECT Id FROM academic.Courses WHERE Code = @Code;",
//        new { Code = "CS999" });

//    if (existingId is null)
//    {
//        var newId = await connection.ExecuteScalarAsync<int>(
//            """
//            INSERT INTO academic.Courses
//                (DepartmentId, Code, Title, CreditHours, PassingScore, IsActive, CreatedAtUtc)
//            OUTPUT INSERTED.Id
//            SELECT Id, @Code, @Title, @CreditHours, @PassingScore, 1, SYSUTCDATETIME()
//            FROM academic.Departments
//            WHERE Code = @DepartmentCode;
//            """,
//            new
//            {
//                Code = "CS999",
//                Title = "Cloud Security",
//                CreditHours = 3m,
//                PassingScore = 60m,
//                DepartmentCode = "CS"
//            });

//        Console.WriteLine($"created CS999, Id {newId}");
//    }
//    else
//    {
//        Console.WriteLine($"CS999 already exists (Id {existingId})");
//    }

//    var changed = await connection.ExecuteAsync(
//        """
//        UPDATE academic.Courses
//        SET Title = @Title, CreditHours = @CreditHours
//        WHERE Code = @Code
//          AND (Title <> @Title OR CreditHours <> @CreditHours);
//        """,
//        new { Code = "CS999", Title = "Cloud Security Engineering", CreditHours = 4m });

//    Console.WriteLine(changed == 0
//        ? "0 rows updated: already up to date"
//        : $"{changed} row updated");

//    var course = await connection.QuerySingleAsync<CourseCheck>(
//        "SELECT Code, Title, CreditHours FROM academic.Courses WHERE Code = @Code;",
//        new { Code = "CS999" });

//    Console.WriteLine($"{course.Code} | {course.Title} | {course.CreditHours:0.##} h");
//}

////D04
//using (var connection = new SqlConnection(ConnectionString))
//{
//    var dashboard = await connection.QuerySingleAsync<Dashboard>(
//        """
//        SELECT
//            (SELECT COUNT(*)
//             FROM [identity].StudentProfiles AS s
//             INNER JOIN [identity].Users AS u ON u.Id = s.UserId
//             WHERE u.Status = @ActiveUser) AS ActiveStudents,

//            (SELECT COUNT(*)
//             FROM delivery.Sections
//             WHERE Status = @OpenSection
//               AND TermId = (SELECT TOP (1) Id
//                             FROM delivery.AcademicTerms
//                             WHERE Status = @CurrentTerm
//                             ORDER BY StartDate DESC)) AS OpenSections,

//            (SELECT COUNT(*)
//             FROM finance.Invoices
//             WHERE Status <> @PaidInvoice) AS UnpaidInvoices;
//        """,
//        new { ActiveUser = 1, OpenSection = 2, CurrentTerm = 1, PaidInvoice = 3 },
//        commandTimeout: 180);

//    Console.WriteLine();
//    Console.WriteLine($"{"Active Students",-18}{"Open Sections",-16}Unpaid Invoices");
//    Console.WriteLine($"{dashboard.ActiveStudents,-18}{dashboard.OpenSections,-16}{dashboard.UnpaidInvoices}");
//}

////D05

//{
//    using var connection = new SqlConnection(ConnectionString);

//    var currentTermId = await connection.QueryFirstAsync<int>(
//        """
//        SELECT TOP (1) Id FROM delivery.AcademicTerms
//        WHERE Status = @Status
//        ORDER BY StartDate DESC;
//        """,
//        new { Status = 1 });

//    // Old
//    Console.WriteLine("\nold");
//    var watch = Stopwatch.StartNew();

//    var sections = await connection.QueryAsync<Section>(
//        "SELECT * FROM delivery.Sections WHERE TermId = @TermId",
//        new { TermId = currentTermId });

//    foreach (var section in sections)
//    {
//        var course = await connection.QueryFirstAsync<Course>(
//            "SELECT * FROM academic.Courses WHERE Id = @Id",
//            new { Id = section.CourseId });

//        var students = await connection.ExecuteScalarAsync<int>(
//            "SELECT COUNT(*) FROM delivery.Enrollments WHERE SectionId = @Id",
//            new { Id = section.Id });

//        Console.WriteLine($"{section.SectionCode} | {course.Code} | {course.Title} | {students}");
//    }

//    watch.Stop();
//    var oldMs = watch.ElapsedMilliseconds;
//    Console.WriteLine($"took {oldMs} ms");
//    Console.WriteLine("\nnew");
//    watch.Restart();

//    var rows = await connection.QueryAsync<SectionRow>(
//        """
//        SELECT s.SectionCode, c.Code, c.Title, COUNT(e.SectionId) AS Students
//        FROM delivery.Sections AS s
//        INNER JOIN academic.Courses AS c ON c.Id = s.CourseId
//        LEFT JOIN delivery.Enrollments AS e ON e.SectionId = s.Id
//        WHERE s.TermId = @TermId
//        GROUP BY s.Id, s.SectionCode, c.Code, c.Title
//        ORDER BY s.Id;
//        """,
//        new { TermId = currentTermId },
//        commandTimeout: 180);

//    foreach (var r in rows)
//        Console.WriteLine($"{r.SectionCode} | {r.Code} | {r.Title} | {r.Students}");

//    watch.Stop();
//    Console.WriteLine($"took {watch.ElapsedMilliseconds} ms");
//    Console.WriteLine($"\nold: {oldMs} ms | new: {watch.ElapsedMilliseconds} ms");
//}

////Q06
//{
//    using var connection = new SqlConnection(ConnectionString);

//    var currentTermId = await connection.QueryFirstAsync<int>(
//        """
//        SELECT TOP (1) Id FROM delivery.AcademicTerms
//        WHERE Status = @Status
//        ORDER BY StartDate DESC;
//        """,
//        new { Status = 1 });

//    var sections = await connection.QueryAsync<Section, Course, Section>(
//        """
//        SELECT s.Id, s.SectionCode, s.CourseId,
//               c.Id, c.Code, c.Title
//        FROM delivery.Sections AS s
//        INNER JOIN academic.Courses AS c ON c.Id = s.CourseId
//        WHERE s.TermId = @TermId
//        ORDER BY s.Id;
//        """,
//        (section, course) =>
//        {
//            section.Course = course;
//            return section;
//        },
//        new { TermId = currentTermId });

//    Console.WriteLine();
//    foreach (var section in sections)
//        Console.WriteLine($"{section.SectionCode} → {section.Course.Title}");
//}

////D07
//{
//    using var connection = new SqlConnection(ConnectionString);

//    var currentTermId = await connection.QueryFirstAsync<int>(
//        """
//        SELECT TOP (1) Id FROM delivery.AcademicTerms
//        WHERE Status = @Status
//        ORDER BY StartDate DESC;
//        """,
//        new { Status = 1 });

//    var invoices = await connection.QueryAsync<Invoice, StudentProfile, User, Invoice>(
//        """
//        SELECT TOP (10)
//               i.Id, i.InvoiceNumber, i.TotalAmount, i.PaidAmount,
//               s.StudentNumber,
//               u.FirstName, u.LastName, u.Email
//        FROM finance.Invoices AS i
//        INNER JOIN [identity].StudentProfiles AS s ON s.Id = i.StudentId
//        INNER JOIN [identity].Users AS u ON u.Id = s.UserId
//        WHERE i.TermId = @TermId
//          AND i.Status <> @PaidStatus
//          AND i.TotalAmount > i.PaidAmount
//        ORDER BY i.TotalAmount - i.PaidAmount DESC;
//        """,
//        (invoice, student, user) =>
//        {
//            student.User = user;
//            invoice.Student = student;
//            return invoice;
//        },
//        new { TermId = currentTermId, PaidStatus = 3 },
//        splitOn: "StudentNumber,FirstName",
//        commandTimeout: 180);

//    Console.WriteLine();
//    Console.WriteLine($"{"Invoice Number",-22}{"Student Number",-18}{"Student Name",-28}{"Email",-40}Remaining (EGP)");

//    foreach (var i in invoices)
//    {
//        var u = i.Student.User;
//        var fullName = $"{u.FirstName} {u.LastName}";
//        Console.WriteLine($"{i.InvoiceNumber,-22}{i.Student.StudentNumber,-18}{fullName,-28}{u.Email,-40}{i.TotalAmount - i.PaidAmount:N2}");
//    }
//}

////D08
//{
//    using var connection = new SqlConnection(ConnectionString);
//    await connection.OpenAsync();

//    // Step 2: oldest unpaid invoice
//    var invoice = await connection.QueryFirstAsync<InvoiceToPay>(
//        """
//        SELECT TOP (1) Id, InvoiceNumber, CurrencyCode
//        FROM finance.Invoices
//        WHERE Status <> @PaidStatus
//          AND TotalAmount > PaidAmount
//          AND IssuedAtUtc IS NOT NULL
//        ORDER BY IssuedAtUtc, Id;
//        """,
//        new { PaidStatus = 3 },
//        commandTimeout: 180);

//    // Required columns: copied from the latest payment
//    var defaults = await connection.QueryFirstAsync<PaymentDefaults>(
//        """
//        SELECT TOP (1) PaymentMethodId, CreatedByUserId
//        FROM finance.Payments
//        ORDER BY Id DESC;
//        """);

//    Task<decimal> RemainingAsync() => connection.ExecuteScalarAsync<decimal>(
//        "SELECT TotalAmount - PaidAmount FROM finance.Invoices WHERE Id = @Id;",
//        new { invoice.Id });

//    async Task PayAsync(decimal amount)
//    {
//        // step 1
//        if (amount <= 0)
//        {
//            Console.WriteLine("rejected: amount must be more than 0");
//            return;
//        }

//        // step 3
//        using var transaction = connection.BeginTransaction();

//        var paymentId = await connection.ExecuteScalarAsync<long>(
//            """
//            INSERT INTO finance.Payments
//                (InvoiceId, PaymentMethodId, Amount, CurrencyCode, PaidAtUtc, CreatedByUserId, Status)
//            OUTPUT INSERTED.Id
//            VALUES
//                (@InvoiceId, @PaymentMethodId, @Amount, @CurrencyCode, SYSUTCDATETIME(), @CreatedByUserId, @Status);
//            """,
//            new
//            {
//                InvoiceId = invoice.Id,
//                defaults.PaymentMethodId,
//                Amount = amount,
//                invoice.CurrencyCode,
//                defaults.CreatedByUserId,
//                Status = 2
//            },
//            transaction);

//        // Step 4
//        var rows = await connection.ExecuteAsync(
//            """
//            UPDATE finance.Invoices
//            SET PaidAmount = PaidAmount + @Amount
//            WHERE Id = @Id AND TotalAmount - PaidAmount >= @Amount;
//            """,
//            new { invoice.Id, Amount = amount },
//            transaction);

//        // step 5
//        if (rows == 0)
//        {
//            transaction.Rollback();

//            // step 6
//            var count = await connection.ExecuteScalarAsync<int>(
//                "SELECT COUNT(*) FROM finance.Payments WHERE InvoiceId = @Id;",
//                new { invoice.Id });

//            Console.WriteLine($"rolled back: payment is more than the remaining amount (payments still {count})");
//            return;
//        }

//        var closed = await connection.ExecuteAsync(
//            """
//            UPDATE finance.Invoices
//            SET Status = @PaidStatus
//            WHERE Id = @Id AND TotalAmount = PaidAmount;
//            """,
//            new { invoice.Id, PaidStatus = 3 },
//            transaction);

//        transaction.Commit();

//        Console.WriteLine(closed == 1
//            ? $"payment {paymentId} recorded, invoice {invoice.InvoiceNumber} is fully paid"
//            : $"payment {paymentId} recorded, remaining {await RemainingAsync():N2} {invoice.CurrencyCode}");
//    }


//    Console.WriteLine();
//    await PayAsync(500);
//    await PayAsync(await RemainingAsync() + 1);
//    await PayAsync(0);
//    await PayAsync(await RemainingAsync());
//}

////D09
//{
//    using var connection = new SqlConnection(ConnectionString);

//    var stats = await connection.QueryAsync<TermStats>(
//        """
//        SELECT CONCAT(t.TermCode, ' ', t.AcademicYear) AS TermCode,
//               COUNT(*) AS Enrolled,
//               SUM(CASE WHEN es.Code = @Completed THEN 1 ELSE 0 END) AS Completed,
//               SUM(CASE WHEN es.Code = @Failed THEN 1 ELSE 0 END) AS Failed,
//               AVG(e.FinalScore) AS AverageScore
//        FROM delivery.Enrollments AS e
//        INNER JOIN ref.EnrollmentStatuses AS es ON es.Id = e.EnrollmentStatusId
//        INNER JOIN delivery.Sections AS s ON s.Id = e.SectionId
//        INNER JOIN academic.Courses AS c ON c.Id = s.CourseId
//        INNER JOIN delivery.AcademicTerms AS t ON t.Id = s.TermId
//        WHERE c.Code = @CourseCode
//        GROUP BY t.Id, t.TermCode, t.AcademicYear, t.StartDate
//        HAVING COUNT(*) >= @MinEnrolled
//        ORDER BY t.StartDate;
//        """,
//        new { CourseCode = "CS101", Completed = "COMPLETED", Failed = "FAILED", MinEnrolled = 20 },
//        commandTimeout: 180);

//    Console.WriteLine();
//    Console.WriteLine($"{"Term",-16}{"Enrolled",-12}{"Completed",-12}{"Failed",-10}Average Score");

//    foreach (var x in stats)
//        Console.WriteLine($"{x.TermCode,-16}{x.Enrolled,-12}{x.Completed,-12}{x.Failed,-10}{x.AverageScore:0.00}");
//}



//D10
{
    using var connection = new SqlConnection(ConnectionString);

    // Step1
    string[] codes = ["CS999", "OLD101", "OLD102"];

    Console.WriteLine();

    // Step 
    for (var run = 1; run <= 2; run++)
    {
        // step2
        var retired = await connection.ExecuteAsync(
            """
            UPDATE academic.Courses
            SET IsActive = 0
            WHERE Code IN @Codes AND IsActive = 1;
            """,
            new { Codes = codes });

        // step3
        var word = retired == 1 ? "course" : "courses";
        Console.WriteLine($"{(run == 1 ? "first" : "second"),-10}{retired} {word} retired");
    }
}


record CourseRow(string Code, string Title, decimal CreditHours, string DepartmentName);
record CourseCheck(string Code, string Title, decimal CreditHours);
record Dashboard(int ActiveStudents, int OpenSections, int UnpaidInvoices);
record SectionRow(string SectionCode, string Code, string Title, int Students);
record InvoiceToPay(long Id, string InvoiceNumber, string CurrencyCode);
record PaymentDefaults(byte PaymentMethodId, long CreatedByUserId);
record TermStats(string TermCode, int Enrolled, int Completed, int Failed, decimal? AverageScore);
