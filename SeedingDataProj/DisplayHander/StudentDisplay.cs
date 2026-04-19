using SeedingDataProj.Model;
using SeedingDataProj.Services;

namespace SeedingDataProj.DisplayHander;

public static class StudentDisplay
{
    static StudentService _studentService = new StudentService();

    public static void Display()
    {
        // Keep showing menu until user chooses to exit
        while (true)
        {
            Console.WriteLine("\n==== STUDENT MENU ====");
            Console.WriteLine("1. Score > 70");
            Console.WriteLine("2. Computer Students");
            Console.WriteLine("3. Name & Score");
            Console.WriteLine("4. Sorted by Score");
            Console.WriteLine("5. Top 3 Students");
            Console.WriteLine("6. Any Below 50");
            Console.WriteLine("7. Count Math Students");
            Console.WriteLine("8. Group by Department");
            Console.WriteLine("9. Average per Department");
            Console.WriteLine("10. Highest Score");
            Console.WriteLine("11. Age 20–23");
            Console.WriteLine("12. Department Summary");
            Console.WriteLine("13. Above Avg & Age > 21");
            Console.WriteLine("14. Grades");
            Console.WriteLine("15. Exit");
            Console.Write("Select option: ");

            var choice = Console.ReadLine(); // collect user input

            // each case just calls a method 
            switch (choice)
            {
                case "1": ScoreAbove70(); 
                    break;
                case "2": ComputerStudents(); 
                    break;
                case "3": NameAndScore();
                    break;
                case "4": SortedByScore(); 
                    break;
                case "5": Top3(); 
                    break;
                case "6": AnyBelow50();
                    break;
                case "7": CountMath(); 
                    break;
                case "8": GroupByDepartment();
                    break;
                case "9": AvgPerDepartment();
                    break;
                case "10": HighestScore();
                    break;
                case "11": AgeRange(); 
                    break;
                case "12": DepartmentSummary();
                    break;
                case "13": AboveAverage();
                    break;
                case "14": Grades(); 
                    break;
                case "15":
                    return; // exit program
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    private static void ScoreAbove70()
    {
        // Get students with score > 70 and display them
        var students = _studentService.GetScoreAbove70();
        ShowStudents(students);
    }

    private static void ComputerStudents()
    {
        // Filter students in Computer department
        var students = _studentService.GetComputerStudents();
        ShowStudents(students);
    }

    private static void NameAndScore()
    {
        // Returns only Name & Score 
        var data = _studentService.GetNameAndScore();
        ShowSimple(data);
    }

    private static void SortedByScore()
    {
        // Sort students by score (descending)
        var students = _studentService.GetSortedByScore();
        ShowStudents(students);
    }

    private static void Top3()
    {
        // Get top 3 highest scoring students
        var students = _studentService.GetTop3();
        ShowStudents(students);
    }

    private static void AnyBelow50()
    {
        // Just checking condition → returns true/false
        var result = _studentService.AnyBelow50();
 
        // Convert to user-friendly output
        Console.WriteLine(result ? "Yes" : "No");
    }

    private static void CountMath()
    {
        // Count students in Math department
        var count = _studentService.CountMathStudents();
        Console.WriteLine($"Math Students: {count}");
    }

    private static void GroupByDepartment()
    {
        // Group students by department
        var groups = _studentService.GroupByDepartment();

        Console.WriteLine("\n---- Grouped by Department ----");

        // Loop through each group
        foreach (var group in groups)
        {
            // group.Key = department name
            Console.WriteLine($"\n{group.Key}:");

            // Loop through students inside the group
            foreach (var student in group)
            {
                Console.WriteLine(student.Name);
            }
        }
    }

    private static void AvgPerDepartment()
    {
        // Get average score per department
        var data = _studentService.AvgPerDepartment();
        ShowSimple(data);
    }

    private static void HighestScore()
    {
        // Get student with highest score
        var student = _studentService.HighestScore();
        Console.WriteLine($"{student.Name} - {student.Score}");
    }

    private static void AgeRange()
    {
        // Filter students between age 20 and 23
        var students = _studentService.AgeBetween20And23();
        ShowStudents(students);
    }

    private static void DepartmentSummary()
    {
        // Shows department + count + average
        var data = _studentService.DepartmentSummary();
        ShowSimple(data);
    }

    private static void AboveAverage()
    {
        // Students above overall average and older than 21
        var students = _studentService.AboveAverageAndOlderThan21();
        ShowStudents(students);
    }

    private static void Grades()
    {
        // Assign grades (A, B, F) using ternary operator
        var data = _studentService.GetGrades();
        ShowSimple(data);
    }

    //  Reusable display methods (avoid repeating code)

    private static void ShowStudents(List<Student> students)
    {
        Console.WriteLine("\n---- Students ----");

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Department} - {s.Score} - Age: {s.Age}");
        }
    }

    private static void ShowSimple(List<object> data)
    {
        Console.WriteLine("\n---- Result ----");

        foreach (var item in data)
        {
            // This prints anonymous objects like { Name = Abbey, Score = 85 }
            Console.WriteLine(item);
        }
    }
}
