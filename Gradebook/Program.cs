using System;
using System.Linq;

namespace Gradebook
{
    class Program
    {
        static void Main()
        {
            using var db = new GradebookContext();

            while (true)
            {
                Console.WriteLine("\n--- Gradebook Menu ---");
                Console.WriteLine("1) Add Student");
                Console.WriteLine("2) Add Subject");
                Console.WriteLine("3) Assign Grade");
                Console.WriteLine("4) List Students & Grades");
                Console.WriteLine("5) Show Average Grades per Student");
                Console.WriteLine("6) Show Subject Averages");
                Console.WriteLine("7) Show Top Students");
                Console.WriteLine("0) Exit");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Student Name: ");
                        var studentName = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(studentName))
                        {
                            db.Students.Add(new Student { Name = studentName.Trim() });
                            db.SaveChanges();
                            Console.WriteLine("Student added!");
                        }
                        break;

                    case "2":
                        Console.Write("Subject Name: ");
                        var subjectName = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(subjectName))
                        {
                            db.Subjects.Add(new Subject { Name = subjectName.Trim() });
                            db.SaveChanges();
                            Console.WriteLine("Subject added!");
                        }
                        break;

                    case "3":
                        var students = db.Students.ToList();
                        var subjects = db.Subjects.ToList();

                        if (!students.Any() || !subjects.Any())
                        {
                            Console.WriteLine("Add at least one student and one subject first.");
                            break;
                        }

                        Console.WriteLine("\nStudents:");
                        foreach (var s in students)
                            Console.WriteLine($"{s.Id}) {s.Name}");
                        Console.Write("Select Student ID: ");
                        int studentId = int.Parse(Console.ReadLine());

                        Console.WriteLine("\nSubjects:");
                        foreach (var sub in subjects)
                            Console.WriteLine($"{sub.Id}) {sub.Name}");
                        Console.Write("Select Subject ID: ");
                        int subjectId = int.Parse(Console.ReadLine());

                        Console.Write("Enter Grade (0-100): ");
                        int gradeValue = int.Parse(Console.ReadLine());

                        db.Grades.Add(new Grade
                        {
                            StudentId = studentId,
                            SubjectId = subjectId,
                            Value = gradeValue
                        });
                        db.SaveChanges();
                        Console.WriteLine("Grade assigned!");
                        break;

                    case "4":
                        var studentsWithGrades = db.Students
                            .Select(s => new
                            {
                                s.Name,
                                Grades = s.Grades.Select(g => new { g.Value, g.Subject.Name }).ToList()
                            })
                            .ToList();

                        foreach (var s in studentsWithGrades)
                        {
                            Console.WriteLine($"\n{s.Name}:");
                            if (!s.Grades.Any())
                            {
                                Console.WriteLine("  No grades yet.");
                                continue;
                            }
                            foreach (var g in s.Grades)
                                Console.WriteLine($"  {g.Name}: {g.Value}");
                        }
                        break;

                    case "5":
                        var averages = db.Students
                            .Select(s => new
                            {
                                s.Name,
                                Average = s.Grades.Any() ? s.Grades.Average(g => g.Value) : 0
                            })
                            .ToList();

                        Console.WriteLine("\nStudent Average Grades:");
                        foreach (var s in averages)
                            Console.WriteLine($"{s.Name} — Average Grade: {s.Average:F2}");
                        break;

                    case "6":
                        var subjectsWithAvg = db.Subjects
                            .Select(sub => new
                            {
                                sub.Name,
                                Average = sub.Grades.Any() ? sub.Grades.Average(g => g.Value) : 0
                            })
                            .ToList();

                        Console.WriteLine("\nSubject Average Grades:");
                        foreach (var s in subjectsWithAvg)
                            Console.WriteLine($"{s.Name} — Average Grade: {s.Average:F2}");
                        break;

                    case "7":
                        var topStudents = db.Students
                            .Select(s => new
                            {
                                s.Name,
                                Average = s.Grades.Any() ? s.Grades.Average(g => g.Value) : 0
                            })
                            .OrderByDescending(s => s.Average)
                            .Take(5) // Top 5 students
                            .ToList();

                        Console.WriteLine("\nTop Students:");
                        foreach (var s in topStudents)
                            Console.WriteLine($"{s.Name} — Average Grade: {s.Average:F2}");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
