#:property PublishAot=false
using system 
using System.Reflection.Metadata.Ecma335;
  class Program
  {
static void Main ()
{
    var StudentService = new StudentService();
    // Query 1 - Filter - 
    // Goal 
    StudentService.FilterData();

}
  }

     public class StudentService
     
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        };
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    public List<Student> FilterData()
    
    {
        
        //var students = GetStudents();
        //query1

        // var csStudents = students.Where(s => s.Department == "CS");
        //QUERY2

        // var csStudents = students.Where( s=> s.Department == "CS" && s.GPA > 8.5);
        //QUERY3

        // var csStudents = students.Select(s => s.Name);
        // QUERY4

        // var sumaries = students.Select( s=> new
        // {
        //     Fullname = s.Name.ToUpper(),
        //     IsHonors = s.GPA >= 8.5

        // }).ToList();
        // QUERY5
        var csStudents = students.Where(s => s.Department == "CS");
        return new List<Student>();
        var sortedByDept = students.OrderBy(s=> s.Department))
                                            .ThenByDescending(s => s.GPA);      
        return csStudents.ToList();
    }


}