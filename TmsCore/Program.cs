// the main branch starts of with the codes done on session 1 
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

