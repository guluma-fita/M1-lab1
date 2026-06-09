// ============================================================
// Exercise 1: Null Safety (LO 1.1)
// ============================================================

Console.WriteLine("=== Exercise 1: Null Safety ===");

// Step 2 — Three null-handling patterns
string? region = null;

// Null-conditional operator '?.' — skip the call if null
string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");

// Null-coalescing operator '??' — provide a fallback value
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");

// Null-coalescing assignment '??=' — assign only if currently null
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");

// Step 3 — First TMS variables
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m;
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;

Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");

// ============================================================
// Exercise 2: Primitives — The Ministry Audit Failure (LO 1.2)
// ============================================================

Console.WriteLine("\n=== Exercise 2: Primitives ===");

// Step 1 — Legacy bug (double)
double grantPerStudentDouble = 1999.99;
double totalAllocationDouble = grantPerStudentDouble * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocationDouble}");

// Step 2 — Fixed with decimal
decimal grantPerStudent = 1999.99m;
decimal totalAllocation = grantPerStudent * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation:F2}");

// ============================================================
// Exercise 3: Encapsulation — Immutable Record (LO 1.3)
// ============================================================

Console.WriteLine("\n=== Exercise 3: EnrollmentRecord ===");

var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);

// Non-destructive copy — creates a NEW record with one field changed
var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine(corrected);

// Value equality — two records with the same data are equal
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}"); // True

// ============================================================
// Exercise 3 Part 2: Course with field keyword validation
// ============================================================

Console.WriteLine("\n=== Exercise 3 Part 2: Course Validation ===");

var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");

// Invalid capacity — should throw
try
{
    course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// Invalid title — should throw
try
{
    course.Title = "";
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}

// ============================================================
// Exercise 3 Part 3: Student model
// ============================================================

Console.WriteLine("\n=== Exercise 3 Part 3: Student ===");

var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");

// ============================================================
// Exercise 3B: Interface Contracts (LO 1.4)
// ============================================================

Console.WriteLine("\n=== Exercise 3B: Grade Report ===");

void PrintGradeReport(IEnumerable<IGradable> assessments)
{
    Console.WriteLine("--- Grade Report ---");
    foreach (var item in assessments)
    {
        Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
    }
}

IGradable[] cohortAssessments = [
    new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
    new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
];

PrintGradeReport(cohortAssessments);
