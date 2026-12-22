using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;
using System.Globalization;




var db = LmsDb.CreateSeeded(seed: 42);

var today= new DateTime(2026, 3, 15);
string spring = "2026-SPRING";
var inv = CultureInfo.InvariantCulture;



//Q01 method syntax
Console.WriteLine("===Method Syntax===");
var activeStudents = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025 && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < today.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Select(student => $"{student.StudentNumber} " +
         $"{student.User.FirstName} " +
         $"{student.User.LastName}  last login: " +
        (student.User.LastLoginAtUtc.HasValue ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "never")
    );

foreach (var item in activeStudents)
{
    Console.WriteLine(item);
}


//Q01  query syntax
Console.WriteLine("\n===Query Syntax===");
var activeStuQuery = 
    from student in db.StudentList 
    where student.AdmissionDate.Year == 2025 && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < today.AddDays(-30))
    orderby student.User.LastLoginAtUtc
    select $"{student.StudentNumber} " + $"{student.User.FirstName} " +   $"{student.User.LastName}  last login: " +
        (student.User.LastLoginAtUtc.HasValue ? student.User.LastLoginAtUtc.Value.ToString("yyyy-MM-dd") : "never");

foreach (var line in activeStuQuery)
{
    Console.WriteLine(line);
}



// Q02 method syntax
Console.WriteLine("===Method Syntax===");
var moduleLessons  = db.CourseModuleList
    .Where(module => module.Course.Code == "CS101" )
    .OrderBy(module => module.SortOrder)
    .Take(1)
    .SelectMany(module => module.Lessons)
    .OrderBy(lesson => lesson.SortOrder)
    .ToList();

var lessonLines = moduleLessons
    .Select((lesson, index) => $"{index + 1}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
foreach (var line in lessonLines) 
{
    Console.WriteLine(line); 
}
Console.WriteLine($"Total: {moduleLessons.Sum(lesson => (lesson.EstimatedMinutes))} min");

// Q02 query syntax
Console.WriteLine("\n===Query Syntax===");

var moduleLessonQuery = db.CourseModuleList
    .Where(module => module.Course.Code == "CS101")
    .OrderBy(module => module.SortOrder)
    .First();

var lessonsQuery = 
    from Lesson in db.LessonList
    where Lesson.ModuleId == moduleLessonQuery.Id
    orderby Lesson.SortOrder
    select Lesson;

var lessonsList =  lessonsQuery.ToList();
var number = 1;
foreach (var lesson in lessonsList)
{
    Console.WriteLine($"{number}. {lesson.Title} ({lesson.EstimatedMinutes} min)");
    number++;
}
Console.WriteLine($"Total: {(from lesson in lessonsList select (int)(lesson.EstimatedMinutes ?? 0)).Sum()} min");


// Q03 
var emptySections = db.SectionList
    .Where(section => section.Term.TermCode == spring && !section.Enrollments.Any())
    .OrderBy(section => section.SectionCode)
    .Select(section => $"{section.SectionCode} {section.Course.Title} (Capacity: {section.Capacity})");

foreach (var line in emptySections)
{
    Console.WriteLine(line);
}



// Q04 
var seniorInstructors = db.InstructorList
    .Where(instructor => instructor.Department.Code=="SE")
    .OrderBy(instructor => instructor.HireDate)
    .Take(5)
    .Select(instructor => $"{instructor.HireDate:yyyy-MM-dd}  {instructor.User.FirstName} {instructor.User.LastName}, {instructor.AcademicTitle}");

foreach (var item in seniorInstructors)
{
    Console.WriteLine(item);
}



// Q05
var MyWeek = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202500108" && enrollment.EnrollmentStatus.Id == 1 && enrollment.Section.Term.TermCode == spring)
    .SelectMany(enrollment => enrollment.Section.MeetingSlots)
    .OrderBy(slot =>
        slot.DayCode == 'S' ? 0 :
        slot.DayCode == 'M' ? 1 :
        slot.DayCode == 'T' ? 2 :
        slot.DayCode == 'W' ? 3 :
        slot.DayCode == 'R' ? 4 : 
        slot.DayCode == 'F' ? 5 : 6)
    .ThenBy(slot => slot.StartTime)
    .Select(slot => $"{slot.DayCode} {slot.StartTime:hh:mm}-{slot.EndTime:hh:mm} {slot.Section.Course.Code} {slot.Section.Course.Title} ({slot.Section.SectionCode})");

foreach (var line in MyWeek)
{
    Console.WriteLine(line);
}



// Q06
var InstructorDashboard = db.SectionInstructorList
    .Where( dashboard => dashboard.Instructor.EmployeeNumber == "EMP-2015-1000" && dashboard.Section.Term.TermCode == spring)
    .Select(dashboard => dashboard.Section)
    .Select(section => new
    {
        section.SectionCode,
        section.Capacity,
        Enrolled = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1),
        Waitlist = section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4)
    })
    .Select(row => new { row, Fill = row.Capacity == 0 ? 0 : (double)row.Enrolled / row.Capacity * 100 })
    .OrderByDescending(item => item.Fill)
    .ThenBy(item => item.row.SectionCode)
    .Select(item => $"{item.row.SectionCode} {item.row.Enrolled}/{item.row.Capacity} ({Math.Round(item.Fill, MidpointRounding.AwayFromZero)}%) waitlist {item.row.Waitlist}");

foreach (var line in InstructorDashboard)
{
    Console.WriteLine(line);
}


// Q07
var byMethod = db.PaymentMethodList
    .Select(method => new
    {
        method.Name,
        Total = method.Payments.Sum(payment => payment.Amount),
        Largest = method.Payments
            .Select(payment => (decimal?)payment.Amount)
            .DefaultIfEmpty(0m)
            .Max() ?? 0
    })
    .OrderByDescending(row => row.Total)
    .Select(row => $"{row.Name} {row.Total.ToString("N0", inv)} EGP largest {row.Largest.ToString("N0", inv)}");

foreach (var line in byMethod)
{
    Console.WriteLine(line);
}





// Q08
Console.WriteLine("=== Q08");

var freeInstructors = db.InstructorList
    .Where(instructor => !instructor.SectionAssignments.Any(assignment => assignment.Section.Term.TermCode == spring))
    .Select(instructor => $"{instructor.Department.Code} {instructor.User.FirstName} {instructor.User.LastName} ({instructor.AcademicTitle})");

foreach (var line in freeInstructors)
{
    Console.WriteLine(line);
}



// Q09
var keyword = "data";

var courseHits = db.CourseList
    .Where(course => course.Title.Contains(keyword , StringComparison.OrdinalIgnoreCase))
    .OrderBy(course => course.Code)
    .ToList();

var programHits = db.ProgramList.Count(program => program.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
var departmentHits = db.DepartmentList.Count(department => department.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));

Console.WriteLine(
    $"{courseHits.Count + programHits + departmentHits} results; Courses tab:");

foreach (var course in courseHits)
{
    Console.WriteLine($"{course.Code} {course.Title}");
}



// Q10
var promotions = db.SectionList
    .Where(section => section.Term.TermCode == spring && section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) < section.Capacity)
    .Select(section => new
    {
        section.Id,
        section.SectionCode,
        Next = section.Enrollments
            .Where(enrollment => enrollment.EnrollmentStatusId == 4 && enrollment.WaitlistPosition != null)
            .OrderBy(enrollment => enrollment.WaitlistPosition)
            .FirstOrDefault()
    })
    .Where(row => row.Next != null)
    .OrderBy(row => row.Id)
    .Select(row => $"{row.SectionCode}: promote {row.Next.Student.StudentNumber} (waitlist #{row.Next.WaitlistPosition})");

foreach (var line in promotions)
{
    Console.WriteLine(line);
}



// Q11
var ClassRoster = db.EnrollmentList
    .Where(enrollment => enrollment.Section.SectionCode == "CS101-T6-S1" && enrollment.EnrollmentStatusId == 1)
    .Select(enrollment => enrollment.Student.User)
    .OrderBy(user => user.LastName)
    .ThenBy(user => user.FirstName)
    .Skip(10)
    .Take(10)
    .Select(user => $"{user.LastName}, {user.FirstName}");

Console.WriteLine(string.Join(" | ", ClassRoster));



// Q12
var studentInvoice = db.InvoiceList
    .First(invoice =>invoice.InvoiceNumber == "INV-2026-SPRING-S202100014");

foreach (var item in studentInvoice.Items)
{
    Console.WriteLine($"{item.Description} \t {item.LineAmount}");
}

var invoiceTotal = studentInvoice.Items.Sum(item => item.LineAmount);

var invoicePaid = studentInvoice.Payments.Sum(payment => payment.Amount);

Console.WriteLine($"Total {invoiceTotal} Paid {invoicePaid} Remaining {invoiceTotal - invoicePaid}");


 

// Q13
var batches = db.StudentList
    .Where(student => student.Invoices.Any(invoice => invoice.PaidAmount < invoice.TotalAmount))
    .Select(student => student.User.Email)
    .OrderBy(email => email)
    .Chunk(100)
    .Select(batch =>$"batch of {batch.Length}: {batch.First()} .. {batch.Last()}");

foreach (var line in batches)
{
    Console.WriteLine(line);
}


// Q14
var student14 = db.StudentList
    .First(student => student.StudentNumber == "S202400059");

var passedCourseIds = student14.Enrollments
    .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
    .Select(enrollment => enrollment.Section.CourseId)
    .ToList();

var membership = student14.Memberships
    .First(programMembership => programMembership.IsActive);

var nextCourses = membership.Program.ProgramCourses
    .Select(programCourse => programCourse.Course)
    .Where(course =>!passedCourseIds.Contains(course.Id) && course.Prerequisites.All(prereq => student14.Enrollments.Any(enrollment => enrollment.Section.CourseId == prereq.PrerequisiteCourseId
            && enrollment.FinalScore >= prereq.MinimumGradePercent)))
    .OrderBy(course => course.Code)
    .Select(course => course.Code);

Console.WriteLine($"{membership.Program.Code}, passed {passedCourseIds.Count} courses");

Console.WriteLine(string.Join(", ", nextCourses));


// Q15
var probation = db.EnrollmentList
    .Where(enrollment => enrollment.EnrollmentStatusId == 1 && enrollment.Section.Term.TermCode == spring
        && enrollment.Student.CurrentGpa < 2.0m  && enrollment.AttendanceRecords.Any(record => record.AttendanceStatusId == 2))
    .OrderBy(enrollment => enrollment.Student.CurrentGpa)
    .ThenBy(enrollment => enrollment.Student.StudentNumber)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .Select(enrollment => $"{enrollment.Student.StudentNumber} {enrollment.Student.CurrentGpa:0.00} {enrollment.Section.Course.Code}");

foreach (var line in probation)
{
    Console.WriteLine(line);
}



// Q16
var perfect = db.EnrollmentList
    .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING" && enrollment.AttendanceRecords.Any() && enrollment.AttendanceRecords.Count == enrollment.Section.AttendanceSessions.Count
        && enrollment.AttendanceRecords.All(record =>(record.AttendanceStatusId == 1 || record.AttendanceStatusId == 5)
        && record.MinutesLate == 0))
    .Select(enrollment => $"{enrollment.Student.StudentNumber} {enrollment.Section.Course.Code} ({enrollment.AttendanceRecords.Count} sessions)");

foreach (var line in perfect)
{
    Console.WriteLine(line);
}



// Q17
var studentAtRisk = db.StudentList
    .Where(student => student.CurrentGpa < 2.0m
        && student.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 1
        && enrollment.Section.Term.TermCode == spring))
    .Select(student => new
    {
        student.StudentNumber,
        student.CurrentGpa,
        Owes = student.Invoices.Sum(
            invoice => invoice.TotalAmount - invoice.PaidAmount)
    })
    .Where(row => row.Owes > 0)
    .OrderBy(row => row.CurrentGpa)
    .ThenByDescending(row => row.Owes)
    .Select(row => $"{row.StudentNumber} GPA {row.CurrentGpa:0.00} owes {row.Owes}");

foreach (var line in studentAtRisk)
{
    Console.WriteLine(line);
}



// Q18
var hardest = db.CourseList
    .Select(course => new
    {
        course.Code,
        Scores = course.Sections
            .Where(section => section.Term.TermCode == "2025-SPRING")
            .SelectMany(section => section.Enrollments)
            .Where(enrollment => enrollment.FinalScore != null)
            .Select(enrollment => enrollment.FinalScore ?? 0)
            .ToList()
    })
    .Where(row => row.Scores.Any())
    .Select(row => new
    {
        row.Code,
        Avg = row.Scores.Average(),
        Min = row.Scores.Min(),
        Max = row.Scores.Max()
    })
    .OrderBy(row => row.Avg)
    .Take(5)
    .Select(row => $"{row.Code} avg {row.Avg:0.00} min {row.Min} max {row.Max}");

foreach (var line in hardest)
{
    Console.WriteLine(line);

}



// Q19
var graded = db.EnrollmentList
    .Where(enrollment => enrollment.Student.StudentNumber == "S202300178" && enrollment.FinalGrade != null)
    .OrderBy(enrollment => enrollment.Section.Term.TermCode)
    .ThenBy(enrollment => enrollment.Section.Course.Code)
    .ToList();

foreach (var enrollment in graded)
{
    Console.WriteLine($"{enrollment.Section.Term.TermCode} {enrollment.Section.Course.Code} {enrollment.FinalGrade} {enrollment.Section.Course.CreditHours:0}h");
}

var earned = graded
    .Where(enrollment => enrollment.FinalScore >= enrollment.Section.Course.PassingScore)
    .Sum(enrollment => enrollment.Section.Course.CreditHours);

Console.WriteLine($"Credits earned: {earned:0}");

var lastTerm = graded
    .Select(enrollment => enrollment.Section.Term.TermCode)
    .LastOrDefault();

Console.WriteLine($"Last term: {lastTerm}");



// Q20
var needExtra = db.CourseList
    .Select(course => new
    {
        course.Code,
        SpringSections = course.Sections
            .Where(section => section.Term.TermCode == spring)
            .ToList() 
    })
    .Where(row =>
        row.SpringSections.Any()
        && row.SpringSections.All(section =>section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1) >= 0.8m * section.Capacity)
        && row.SpringSections.Any(section =>section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)))
    .OrderByDescending(row => row.SpringSections.Count)
    .Select(row => $"{row.Code}: {row.SpringSections.Count} sections");

foreach (var line in needExtra)
{
    Console.WriteLine(line);
}
