using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;
using static System.Collections.Specialized.BitVector32;

var db = LmsDb.CreateSeeded(seed: 42);
//db.PrintCounts();
//Console.WriteLine();
//LinqOperatorSmoke.Run(db);
//Console.WriteLine();

// Prefer navigations (e.g. e.Section.Course) — joins still work via FK ids.

// TODO 1: Where / OrderBy — students with GPA >= 3.7 (use s.User navigations)
// TODO 2: GroupBy — AssessmentsList by AssessmentType (a.AssessmentType)
// TODO 3: Average — AssessmentAttempt.Score per Course.Code (via attempt.Enrollment.Section.Course)
// TODO 4: Sections with zero enrollments (s.Enrollments.Count == 0)
// TODO 5: Distinct / Intersect — last names (UserList)
// TODO 6: Sum / Any / All — unpaid invoices and active courses
// TODO 7: SelectMany — enrollments for each student (s.Enrollments)
// TODO 8: Take / Skip / Chunk — page students

//Console.WriteLine("Write your LINQ quizzes above using db.*List — smoke test already verified operator coverage.");


//// Q01
//var aiCourses = db.CourseList
//    .Where(c => c.Code.StartsWith("AI")
//    && c.IsActive == true
//    && c.CreditHours >= 3
//    && c.Modules.Any(module => module.IsPublished))
//   .Select(course => new
//   {
//       course.Code,
//       course.Title,
//       course.CreditHours,
//       PublishedModules = course.Modules.Count(module => module.IsPublished)
//   })
//    .OrderByDescending(c => c.CreditHours)
//    .ThenBy(c => c.Title)
//    .ToList();
//foreach (var course in aiCourses)
//{
//    Console.WriteLine($"Course Code: {course.Code}, Title: {course.Title}, Credit Hours: {course.CreditHours}, Published Modules Count: {course.PublishedModules}");
//}


//// Q02

//var springCsInstructors = db.SectionInstructorList
//    .Where(assignment => assignment.Section.Term.TermCode == "2026-SPRING"
//                      && assignment.Section.Course.Code.StartsWith("CS"))
//    .GroupBy(assignment => assignment.Instructor)
//    .Select(instructorGroup => new
//    {
//        Name = instructorGroup.Key.User.FirstName + " " + instructorGroup.Key.User.LastName,
//        AcademicTitle = instructorGroup.Key.AcademicTitle,
//        Sections = instructorGroup.Select(assignment => assignment.SectionId).Distinct().Count(),
//        DifferentCourses = instructorGroup.Select(assignment => assignment.Section.CourseId).Distinct().Count()
//    })
//    .OrderByDescending(row => row.Sections)
//    .ThenBy(row => row.DifferentCourses); ;

//foreach(var instructor in springCsInstructors)
//{
//    Console.WriteLine($"Instructor:{instructor.Name}  Academic Title:{instructor.AcademicTitle}  Sections:{instructor.Sections}  Different Courses:{instructor.DifferentCourses}\n");
//}

////Q03
//var departements = db.EnrollmentList
//    .Where(enrollment => enrollment.EnrollmentStatus.IsFinal == true && enrollment.FinalScore!=null)
//    .GroupBy(enroll=>new { Term = enroll.Section.Term.TermCode,
//        Department = enroll.Section.Course.Department.Code
//    })
//    .Where(termDepartmentGroup => termDepartmentGroup.Count() >= 50)
//    .Select(group => new
//    {
//        group.Key.Term,
//        group.Key.Department,
//        Graded = group.Count(),
//        AverageScore= Math.Round(group.Average(enrollment => enrollment.FinalScore.Value), 2)
//    })
//    .OrderBy(row=>row.Term)
//    .ThenByDescending(row => row.AverageScore);
//foreach(var dept in departements)
//{
//    Console.WriteLine($"Term:{dept.Term}    Department:{dept.Department}    Graded:{dept.Graded}    Average Score:{dept.AverageScore}");
//}

////Q04
//var owedStudents = db.InvoiceList
//    .GroupBy(invoice => invoice.StudentId)
//    .Select(
//    group => new
//    {
//        studentNumber = group.First().Student.StudentNumber,
//        name = group.First().Student.User.FirstName + " " + group.First().Student.User.LastName,
//        invoicesCount = group.Count(),
//        owed = group.Sum(g => g.TotalAmount - g.PaidAmount)
//    }
//    ).Where(row => row.owed > 15000)
//    .OrderByDescending(row => row.owed);
//foreach (var student in owedStudents)
//{
//    Console.WriteLine($"Student Number:{student.studentNumber}  Student Name:{student.name}  Invoices:{student.invoicesCount}  Owed (EGP):{student.owed:N0}");
//}

////Q05
//var result = db.InvoiceList
//    .GroupBy(invoice => invoice.Term.TermCode)
//    .Select(group => new
//    {
//        Termcode = group.Key,
//        invoicesCount = group.Count(),
//        Billed = group.Sum(g => g.TotalAmount),
//        Collected = group.Sum(g => g.PaidAmount)
//    });

//var invoicesPerTerm = db.AcademicTermList.LeftJoin
//    (result,
//    term => term.TermCode,
//    res => res.Termcode,
//    (Term, res) => new
//    {
//        Term.StartDate,
//        Term.TermCode,
//        Invoices = res?.invoicesCount ?? 0,
//        Billed = res?.Billed ?? 0,
//        Collected = res?.Collected ?? 0
//    }
//    ).OrderBy(row => row.StartDate);


//foreach(var row in invoicesPerTerm)
//{
//    Console.WriteLine($"Term:{row.TermCode}    Invoices:{row.Invoices}    Billed (EGP):{row.Billed:N0}    Collected (EGP):{row.Collected:N0}");
//}

////Q06

//var retakes = db.EnrollmentList
//    .Where(failed => failed.EnrollmentStatus.Code == "FAILED"
//        && !failed.Student.Enrollments.Any(earlierFail =>
//            earlierFail.Section.CourseId == failed.Section.CourseId
//            && earlierFail.EnrollmentStatus.Code == "FAILED"
//            && earlierFail.Section.Term.StartDate < failed.Section.Term.StartDate))//A pass in an earlier term does not count
//    .Select(failed => new
//    {
//        failed.Student.StudentNumber,
//        CourseCode = failed.Section.Course.Code,
//        FailedIn = failed.Section.Term.TermCode,
//        Pass = failed.Student.Enrollments.FirstOrDefault(retry =>
//            retry.Section.CourseId == failed.Section.CourseId
//            && retry.EnrollmentStatus.Code == "COMPLETED"
//            && retry.Section.Term.StartDate > failed.Section.Term.StartDate)
//    })
//    .Where(row => row.Pass != null)
//    .OrderBy(row => row.StudentNumber)
//    .ThenBy(row => row.CourseCode)
//    .ToList();
//Console.WriteLine($"Student Number   Course Code  Failed In        Passed In        Passing Score");

//foreach (var row in retakes)
//{
//    Console.WriteLine($"{row.StudentNumber}      | {row.CourseCode}      | {row.FailedIn}      | {row.Pass.Section.Term.TermCode} | {row.Pass.FinalScore:F2}");
//}

////Q08 => could not put it in a single query =>gotta split it into subqueries
//var busiestSection = db.SectionList
//  .Where(section=>section.Term.TermCode== "2026-SPRING")
//  .MaxBy(section => section.Enrollments.Count);

//var instructors = busiestSection!.Instructors
//    .Select(assignment => new
//    {
//        Section = busiestSection.SectionCode,
//        Role = "Instructor",
//        Email = assignment.Instructor.User.Email
//    });
//var students = busiestSection.Enrollments
//    .Where(enrollment => enrollment.EnrollmentStatus.Code == "ENROLLED")
//    .Select(enrollment => new
//    {
//        Section = busiestSection.SectionCode,
//        Role = "Student",
//        Email = enrollment.Student.User.Email
//    });
//var result = instructors
//    .UnionBy(students, r => r.Email)
//    .ToList();
//foreach (var person in result)
//{
//    Console.WriteLine($"{person.Section} | {person.Role} | {person.Email}");
//}

////Q09 => red flag
//var passedAttempts = db.EnrollmentList
//    .Where(enrollment => enrollment.EnrollmentStatus.Code == "COMPLETED" && enrollment.FinalScore != null)
//    .ToLookup(enrollment => (enrollment.Student, enrollment.Section.Course));

//var missingPrerequisites = db.EnrollmentList
//    .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING"
//        && enrollment.EnrollmentStatus.Code == "ENROLLED"
//        && enrollment.Section.Course.Code.StartsWith("CS"))
//    .SelectMany(enrollment => enrollment.Section.Course.Prerequisites
//        .Where(prerequisite => !passedAttempts[(enrollment.Student, prerequisite.PrerequisiteCourse)]
//            .Any(attempt => attempt.FinalScore >= prerequisite.MinimumGradePercent))
//        .Select(prerequisite => new
//        {
//            enrollment.Student.StudentNumber,
//            EnrolledCourse = enrollment.Section.Course.Code,
//            MissingPrerequisite = prerequisite.PrerequisiteCourse.Code,
//            prerequisite.MinimumGradePercent
//        }))
//    .OrderBy(row => row.EnrolledCourse)
//    .ThenBy(row => row.StudentNumber)
//    .ToList();



//foreach (var row in missingPrerequisites)
//{
//    Console.WriteLine($"{row.StudentNumber} | {row.EnrolledCourse} | {row.MissingPrerequisite} | {row.MinimumGradePercent}");
//}
//


////Q10 =>sol without ToDictionary
//var Over_capacity_sections =db.EnrollmentList
//    .Where(e=> e.Section.Term.TermCode == "2026-SPRING")
//    .GroupBy(e=>new{e.SectionId})
//    .Where(g=> g.Count(g => g.EnrollmentStatus.CountsTowardCapacity) - g.First().Section.Capacity>0)
//    .Select(group => new{ 
//        group.First().Section.SectionCode,
//        CourseCode = group.First().Section.Course.Code,
//        Enrolled=group.Count(g=>g.EnrollmentStatus.CountsTowardCapacity),
//        group.First().Section.Capacity,
//        OverBy = group.Count(g => g.EnrollmentStatus.CountsTowardCapacity) - group.First().Section.Capacity
//    })
//    .OrderByDescending(row => row.OverBy)
//    .ThenBy(row=>row.SectionCode);
//// Q10 =>with ToDictionary
//var currentSections = db.SectionList
//    .Where(section => section.Term.TermCode == "2026-SPRING")
//    .ToDictionary(section => section.Id);

//var Over_capacity_sections2 = db.EnrollmentList
//    .Where(enrollment => enrollment.EnrollmentStatus.CountsTowardCapacity
//        && currentSections.ContainsKey(enrollment.SectionId))
//    .GroupBy(enrollment => enrollment.SectionId)
//    .Select(sectionEnrollments => new
//    {
//        Section = currentSections[sectionEnrollments.Key],
//        Enrolled = sectionEnrollments.Count()
//    })
//    .Where(row => row.Enrolled > row.Section.Capacity)
//    .Select(row => new
//    {
//        row.Section.SectionCode,
//        CourseCode = row.Section.Course.Code,
//        row.Section.Capacity,
//        row.Enrolled,
//        OverBy = row.Enrolled - row.Section.Capacity
//    })
//    .OrderByDescending(row => row.OverBy)
//    .ThenBy(row => row.SectionCode)
//    .ToList();

//Console.WriteLine("Section     |Course Code    |Capacity   |Enrolled   |Over By");

//foreach (var section in Over_capacity_sections2)
//{
//    Console.WriteLine($"{section.SectionCode}       {section.CourseCode}        {section.Capacity}          {section.Enrolled}        {section.OverBy}");
//}

////Q11=>intail solution => without CountBy
//var total = db.EnrollmentList.Where(e => e.Section.Term.TermCode == "2025-SPRING"
//    && e.Section.Course.Code.StartsWith("CS")
//    && e.FinalGrade != null).Count();
//var grades = db.EnrollmentList.Select(e=>e.FinalGrade).Distinct().ToList();

//var Grade_distribution = db.EnrollmentList
//    .Where(e=>e.Section.Term.TermCode== "2025-SPRING"
//    &&  e.Section.Course.Code.StartsWith("CS")
//    && e.FinalGrade!=null)
//    .GroupBy(e => e.FinalGrade)
//    .Select(e => new
//    {
//        grade = e.Key,
//        students = e.Count(),
//        Percent= Math.Round(e.Count()*100.0/total , 1)

//    }).OrderBy(row=>row.grade);
//Console.WriteLine("Grade    Students    Percent");
//foreach(var grade in Grade_distribution)
//{
//    Console.WriteLine($"{grade.grade }      {grade.students}        {grade.Percent}");
//}
//Console.WriteLine();
////Q11=>sol with CountBy
//var students = db.EnrollmentList
//    .Where(e => e.Section.Term.TermCode == "2025-SPRING"
//    && e.Section.Course.Code.StartsWith("CS")
//    && e.FinalGrade != null)
//    .CountBy(e => e.FinalGrade!)
//    .OrderBy(row=>row.Key);
//foreach(var student in students)
//{
//    Console.WriteLine($"{student.Key}      {student.Value}      {Math.Round(student.Value*100.0/total,1)} ");
//}

////Q12
//var study_path = db.ProgramCourseList
//    .GroupBy(prog=> prog.Program.Code)
//    .Select(group => new { progCode = group.Key,
//            path=group.Select(x=>x.Course.Code)
//            .Take(5)
//            .Aggregate((joined , course)=> joined+"->"+course)
//    }).OrderBy(row=>row.progCode);
//Console.WriteLine("Program Code     Study Path");
//foreach(var course in study_path)
//{
//    Console.WriteLine($"{course.progCode}            {course.path}");
//}



////Q13
//var studentCountPerCourse = db.EnrollmentList
//    .Where(e => e.Section.Term.TermCode == "2026-SPRING"
//    && e.Section.Course.Code.StartsWith("CS"))
//    .GroupBy(e=>new { e.Section.Course.Code , e.SectionId})
//    //.CountBy(e => e.Section.CourseId)
//    .Select(g => new
//    {
//        g.Key.Code,
//        studentCount=g.Count(),
//        section=g.Key.SectionId
//    });

//var BusiestAndQuietestSection = db.SectionList
//    .Where(Section => Section.Term.TermCode == "2026-SPRING"
//    && Section.Course.Code.StartsWith("CS"))
//    .GroupBy(section => section.Course.Code)
//    .Select(group => new
//    {
//        CourseCode = group.Key,
//        Busiest = group.MaxBy(section => section.Enrollments.Count()),
//        Quietest = group.MinBy(section => section.Enrollments.Count())
//    })
//    .OrderBy(row => row.CourseCode);

//Console.WriteLine("Course Code      Busiest Section            Students  Quietest Section Students");
//foreach(var section in BusiestAndQuietestSection)
//{
//    Console.WriteLine($"{section.CourseCode}             {section.Busiest.SectionCode}                   {section.Busiest.Enrollments.Count}         {section.Quietest.SectionCode}         {section.Quietest.Enrollments.Count}");
//}

////Mistery
////Q14 =>No data for exams =>you gotta know number of students then split them into halls using chunk ac mentioned
//var halls = db.EnrollmentList
//    .Where(e=>e.Section.Term.TermCode== "2026-SPRING"
//    && e.EnrollmentStatus.Code =="ENROLLED"
//     && e.Section.Course.Code == "CS101")
//    .OrderBy(enrollment => enrollment.Student.User.LastName)
//    .ThenBy(enrollment => enrollment.Student.User.FirstName)
//    .Select(enrollment => enrollment.Student.StudentNumber)
//    .Chunk(40)
//    .Select((hallStudents, hallIndex) => new
//    {
//        Hall = $"Hall {hallIndex + 1}",
//        SeatsUsed = hallStudents.Length,
//        FirstStudent = hallStudents.First(),
//        LastStudent = hallStudents.Last()
//    })
//    .ToList();
//Console.WriteLine("Hall  Seats Used  First Student  Last Student");

//foreach (var hall in halls)
//{
//    Console.WriteLine($"{hall.Hall}   {hall.SeatsUsed}        {hall.FirstStudent}    {hall.LastStudent}");
//}


////Q15
//var leaderboard = db.StudentList
//    .Where(student => student.CurrentGpa != null)
//    .OrderByDescending(student => student.CurrentGpa)
//    .ThenBy(student => student.StudentNumber)
//    .Index()
//    .Select(row => new
//    {
//        Rank = row.Index + 1,
//        row.Item.StudentNumber,
//        StudentName = row.Item.User.FirstName + " " + row.Item.User.LastName,
//        row.Item.CurrentGpa
//    })
//    .ToList();

//var page3 = leaderboard.Skip(20).Take(10); // p1=10 , page2=10+10=20 , page3 after page2(after 20) and just take 10
//var rankHundred = leaderboard.ElementAtOrDefault(99);

//foreach (var row in page3)
//{
//    Console.WriteLine($"{row.Rank}   {row.StudentNumber}   {row.StudentName}   {row.CurrentGpa:F2}");
//}

//if (rankHundred != null) // at rank 100
//{
//    Console.WriteLine($"{rankHundred.Rank}   {rankHundred.StudentNumber}   {rankHundred.StudentName}   {rankHundred.CurrentGpa:F2}");
//}

////Q16
//var most_graded_course = db.EnrollmentList
//    .Where(en=>en.FinalScore!=null)
//    .GroupBy(en => en.Section.CourseId)
//    .OrderByDescending(GROUP => GROUP.Count())
//    .First();


//var termAverages = most_graded_course
//    .GroupBy(enrollment => enrollment.Section.Term)
//    .OrderBy(termGroup => termGroup.Key.StartDate)
//    .Select(termGroup => new
//    {
//        termGroup.Key.TermCode,
//        AverageScore = termGroup.Average(enrollment => enrollment.FinalScore!.Value)
//    })
//    .TakeLast(5)
//    .ToList();

//var courseCode = most_graded_course.First().Section.Course.Code;

//var result= termAverages
//    .Zip(termAverages.Skip(1), (previousTerm, currentTerm) => new
//    {
//        CourseCode = courseCode,
//        Term = currentTerm.TermCode,
//        currentTerm.AverageScore,
//        Change = currentTerm.AverageScore - previousTerm.AverageScore
//    })
//    .ToList();


//Console.WriteLine($"{"Course Code"} {"Term"}        {"Average Score"}       {"Change"}");

//foreach (var row in result)
//{
//    Console.WriteLine(
//        $"{row.CourseCode}      {row.Term}      {row.AverageScore:F2}        {row.Change,10:+0.00;-0.00;0.00}");
//}

////Q17

//var walletStudentIds = db.PaymentList
//    .Where(payment => payment.PaymentMethod.Code == "WALLET")
//    .Select(payment => payment.Invoice.StudentId)
//    .ToHashSet();

//var students = db.InvoiceList
//    .Where(invoice => walletStudentIds.Contains(invoice.StudentId)
//                   && invoice.TotalAmount > invoice.PaidAmount)
//    .GroupBy(invoice => invoice.StudentId)
//    .Select(studentGroup => new
//    {
//        studentGroup.First().Student.StudentNumber,
//        Name = studentGroup.First().Student.User.FirstName + " " +
//               studentGroup.First().Student.User.LastName,
//        OpenInvoices = studentGroup.Count(),
//        Remaining = studentGroup.Sum(invoice => invoice.TotalAmount - invoice.PaidAmount)
//    })
//    .OrderByDescending(student => student.Remaining)
//    .ThenBy(student => student.StudentNumber)
//    .ToList();

//Console.WriteLine($"{"Student Number"}  {"Student Name"}    {"Open Invoices"}   {"Remaining (EGP)"}");
//foreach (var student in students)
//{
//    Console.WriteLine(
//        $"{student.StudentNumber}       {student.Name}      {student.OpenInvoices}      {student.Remaining}     ");
//}

////Q18
///*NOTES

// .Where(en => en.EnrollmentStatus.Code == "DROPPED" ==> الترتسيب غلط خلي بالك
//|| en.EnrollmentStatus.Code == "WITHDRAWN")         =>لازم ازل حاجه ارتب واعمل distinct بحيث يكون معايا اخر enrollment وبعدها اشوف الشرط
//    .OrderByDescending(en => en.EnrolledAtUtc)
//    .DistinctBy(en => en.StudentId)

// */
//var at_Risk_students = db.EnrollmentList
//   .OrderByDescending(enrollment => enrollment.EnrolledAtUtc)
//   .ThenByDescending(enrollment => enrollment.Id)
//    .DistinctBy(enrollment => enrollment.StudentId)
//    .Where(enrollment => enrollment.EnrollmentStatus.Code == "DROPPED"
//                      || enrollment.EnrollmentStatus.Code == "WITHDRAWN")
//    .Select(en => new
//    {
//        en.Student.StudentNumber,
//        en.Section.Course.Code,
//        status=en.EnrollmentStatus.Name,
//        en.EnrolledAtUtc
//    })
//    .OrderBy(row => row.StudentNumber)
//    .ToList();
//Console.WriteLine($"{"Student Number"}  {"Course Code"}  {"Status"}     {"Enrolled On"}");

//foreach (var en in at_Risk_students)
//{
//    Console.WriteLine($"{en.StudentNumber}       {en.Code}        {en.status}   {en.EnrolledAtUtc:yyyy-MM-dd}");
//}


////Q19

//var Ten_hardest_multiple_choice_questions = db.AttemptAnswerList
//    .Where(answer => answer.SelectedChoiceId != null)
//    .GroupBy(attemp => attemp.Question.Id)
//    .Where(questionGroup => questionGroup.Count() >= 50)

//    .Select(group => new 
//    {
//        QuestionId=group.First().Question.Id,
//        Prompt=group.First().Question.Prompt,
//        Answers = group.Count(),
//        CorrectPercent = group.Average(answer => answer.SelectedChoice!.IsCorrect ? 100.0 : 0.0)
//    })
//    .OrderBy(question => question.CorrectPercent)
//    .ThenBy(question => question.QuestionId)
//    .Take(10);

//Console.WriteLine("Question Id      Prompt (first 30 chars)                     Answers     Correct");
//foreach (var q in Ten_hardest_multiple_choice_questions)
//{
//    var shortPrompt = q.Prompt.Length > 30
//        ? q.Prompt.Substring(0, 30) + "…"
//        : q.Prompt;
//    Console.WriteLine($"{q.QuestionId}             {shortPrompt}                {q.Answers}           {Math.Round(q.CorrectPercent,1)}%");

//}

//Q20 =>red flag
var requiredFirstTerm = db.ProgramCourseList
    .Where(programCourse => programCourse.IsRequired && programCourse.RecommendedTerm == 1);

var passedStudents = db.ProgramMembershipList
    .Where(membership => membership.IsActive && !membership.IsDeleted)
    .Where(membership => requiredFirstTerm
        .Any(programCourse => programCourse.ProgramId == membership.ProgramId))
    .Where(membership => requiredFirstTerm
        .Where(programCourse => programCourse.ProgramId == membership.ProgramId)
        .All(programCourse => db.EnrollmentList.Any(enrollment =>
            enrollment.StudentId == membership.StudentId &&
            enrollment.Section.CourseId == programCourse.CourseId &&
            enrollment.FinalScore >= programCourse.Course.PassingScore)))
    .Select(membership => new
    {
        ProgramCode = membership.Program.Code,
        membership.Student.StudentNumber,
        StudentName = membership.Student.User.FirstName + " " + membership.Student.User.LastName,
        FirstTermCourses = requiredFirstTerm
            .Count(programCourse => programCourse.ProgramId == membership.ProgramId)
    })
    .OrderBy(student => student.ProgramCode)
    .ThenBy(student => student.StudentNumber)
    .ToList();

Console.WriteLine($"{"Program Code",-14}{"Student Number",-16}{"Student Name",-28}{"First-Term Courses",18}");

foreach (var student in passedStudents)
{
    Console.WriteLine(
        $"{student.ProgramCode,-14}{student.StudentNumber,-16}{student.StudentName,-28}{student.FirstTermCourses,18}");
}



