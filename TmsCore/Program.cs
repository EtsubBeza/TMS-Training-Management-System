//SESIION 1

//declare the variable as nullable with '?'
//this tells the compiler "i know can be null. i accept the responsiblity"
string? region = null;

//Null-conditional Operator'?' - skip the call if null
//if region is null, ToUpper() never executes. no crash.
string? upperRegion=region?.ToUpper();
Console.WriteLine($"Region (conditional):{upperRegion}");

//Null-coalesing operator '??' - provide a fallback value 
//if region is null, use "Unassigned" instead. no crash.
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region(coalesced):{displayRegion}");

//Null-coalescing assignment operator '??=' - assign onlu if current value is null
//useful for lazy initialization.
region ??= "Addis Ababa";
Console.WriteLine($"Region(assigned):{region}");


string studentName = "Abeba";
string studentId="STU-001";
int enrollmentCount=3;
decimal grantAmount=1999.99m;
DateTime enrolledAt=DateTime.UtcNow;
string? campusRegion=null;

Console.WriteLine($"Student: {studentName}({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

//Fixed implementation - exact financial math

decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000;
Console.WriteLine($"Total allocated (decimal):{totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");


var enrollment = new EnrollmentRecord("STU-001", "CS401", DateTime.UtcNow);
Console.WriteLine(enrollment);

// nonedestructive copy - creates a New record with the same data are equall
var corrected = enrollment with { CourseCode = "CS402" };
Console.WriteLine(corrected);

//value equality - two records with the same data are considered equal
var duplicate = new EnrollmentRecord("STU-001", "CS401", enrollment.EnrolledAt);
Console.WriteLine($"Same data?{enrollment == duplicate}");//true


var course = new Course{Code="Cs401", Title="Advanced C#", Capacity=30};
Console.WriteLine($"Course:{course.Title}(Capacity: {course.Capacity})");

//invalid capacity should throw
try
{
    course.Capacity=-5;
}
catch(ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

//invalid title - should throw
try
{
    course.Title="";
}
catch(ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

var s = new Student { Id = "S1", Name ="Abeba",Age = 20, GPA= 3.8m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// Polymorphic Report
void PrintGradeReport(IEnumerable<IGradable> assessments)
{
Console.WriteLine("--- Grade Report---");
foreach (var item in assessments)
{
Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
}
}
// Test it — one array holds two completely different types
IGradable[] cohortAssessments = [new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore =85m}
];
PrintGradeReport(cohortAssessments);


//SESSION 2

var service = new EnrollmentService();

// Test 1: Valid registration
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
var result = service.ProcessRegistration(validStudent, validCourse);
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}");

// Test 2: Null student should throw
try
{
    service.ProcessRegistration(null, validCourse);
}
catch (ArgumentNullException ex){
Console.WriteLine($"Guard caught: {ex.ParamName}");
}

// Test 3: Full course should throw
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 };
fullCourse.EnrolledCount = 1;
try
{
    service.ProcessRegistration(validStudent, fullCourse);
}
catch (InvalidOperationException ex)
{
Console.WriteLine($"Business rule: {ex.Message}");
}


// C# 12+ Collection Expressions the modern way to initialize lists
List<Student> students = [
new Student { Id = "S1", Name= "Abeba", Age = 22, GPA= 3.8m },
new Student { Id = "S2", Name= "Kidane", Age = 21, GPA = 2.4m},
new Student { Id = "S3", Name= "Dawit", Age = 20, GPA= 3.1m },
new Student { Id = "S4", Name= "Sara", Age = 23, GPA = 3.9m },
new Student { Id = "S5", Name= "Frehiwot", Age = 19, GPA = 2.0m},
new Student { Id = "S6", Name= "Yonas", Age = 24, GPA= 3.5m },
new Student { Id = "S7", Name= "Meron", Age = 22, GPA =1.8m},
new Student { Id = "S8", Name= "Tesfaye", Age = 21, GPA = 2.9m}
];

var leaderboard = students
    // TODO1: Extract students where GPA is >= 3.5m
    .Where(s => s.GPA >= 3.5m)

    // TODO2: Sort the remaining students by GPA descending
    .OrderByDescending(s => s.GPA)

    // TODO3: Project the result so we only keep the 'Name' string
    .Select(s => s.Name)

    // TODO4: Materialize the lazy query into a concrete List
    .ToList();

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");

foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}

// TODO5: Use LINQ to calculate the average GPA across all students.
// Format it to 2 decimal places using :F2.
decimal averageGpa = students.Average(s => s.GPA);

// Stuck? Pattern: students.Average(s => s.SomeProperty)

Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");

var standingGroups = students
    // TODO6: Use .GroupBy with a switch expression
    .GroupBy(s => s.GPA switch
    {
        >= 3.5m => "Honors",
        >= 2.5m => "GoodStanding",
        >= 2.0m => "Probation",
        _ => "Academic Warning"
    });

// Stuck? Pattern: .GroupBy(s => s.GPA switch { >= X => "Label", ... })

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");

    foreach (var student in group)
    {
        Console.WriteLine($" {student.Name} GPA: {student.GPA}");
    }
}

 // TODO7: Use the spread operator (..) to merge two arrays and append a value.
// Stuck? Pattern: string[] combined = [..array1, ..array2, "extra"];

string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];

string[] allCourses =
[
    ..backendCourses,
    ..frontendCourses,
    "Database Design"
];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");

