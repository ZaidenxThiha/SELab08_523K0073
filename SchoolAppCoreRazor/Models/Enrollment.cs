using Microsoft.EntityFrameworkCore;

namespace SchoolAppCoreRazor.Models;

public class Enrollment
{
    public int EnrollmentID { get; set; }
    public int CourseID { get; set; }
    public int StudentID { get; set; }
    [Precision(18, 2)]
    public decimal Grade { get; set; }

    public Course Course { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
