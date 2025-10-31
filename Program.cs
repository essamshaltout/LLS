using LLS;

using (var context = new AppDbContext())
{
    var students = context.Students.ToList();
    var courses = context.Courses.ToList();
    var enrollments = context.Enrollments.ToList();

    Console.WriteLine("Students:");
    students.ForEach(s => Console.WriteLine(s));

    Console.WriteLine("\nCourses:");
    courses.ForEach(c => Console.WriteLine(c));

    Console.WriteLine("\nEnrollments:");
    enrollments.ForEach(e => Console.WriteLine(e));
}
