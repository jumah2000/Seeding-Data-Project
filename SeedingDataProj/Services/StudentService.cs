using SeedingDataProj.Data;
using SeedingDataProj.Model;

namespace SeedingDataProj.Services;

public class StudentService
{
     //  Beginner
     // Returns students whose score is greater than 70
        public List<Student> GetScoreAbove70()  => StudentDataStore.StudentList.Where(s => s.Score > 70).ToList();

        // Returns students in Computer department
        public List<Student> GetComputerStudents()   => StudentDataStore.StudentList.Where(s => s.Department == "Computer").ToList();
        
        // Returns only Name and Score using anonymous type
    
        public List<object> GetNameAndScore()    => StudentDataStore.StudentList.Select(s => new { s.Name, s.Score })
            // Cast<object> is used because anonymous types cannot be returned directly
            .Cast<object>().ToList();

    //  INTERMEDIATE 
    // Sorting, counting, and checking conditions
   
        // Sorts students by score in descending order (highest first)
        public List<Student> GetSortedByScore()  => StudentDataStore.StudentList.OrderByDescending(s => s.Score).ToList();

        // Takes top 3 students with highest scores
        public List<Student> GetTop3()  => StudentDataStore.StudentList.OrderByDescending(s => s.Score).Take(3).ToList();
        
        // Checks if any student scored below 50 and Returns true or false (boolean result)
        public bool AnyBelow50()  => StudentDataStore.StudentList.Any(s => s.Score < 50);
        
        // Counts number of students in Math department
        public int CountMathStudents() => StudentDataStore.StudentList.Count(s => s.Department == "Math");

    //  ADVANCED 

    // Groups students based on their department and Each group has a Key (Department name) and list of students
        public List<IGrouping<string, Student>> GroupByDepartment()  => StudentDataStore.StudentList.GroupBy(s => s.Department).ToList();

   
        // Groups students by department and calculates average score for each group
        public List<object> AvgPerDepartment() => StudentDataStore.StudentList.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key,
                Average = g.Average(s => s.Score)
            })
            .Cast<object>().ToList();
        
        // Returns the student with the highest score
        public Student HighestScore() => StudentDataStore.StudentList.OrderByDescending(s => s.Score).First();
        
        // Filters students whose age is between 20 and 23
        public List<Student> AgeBetween20And23() => StudentDataStore.StudentList.Where(s => s.Age >= 20 && s.Age <= 23).ToList();

    //  EXPERT 
    
        // Groups students by department and returns summary: Department name, total count, and average score
        public List<object> DepartmentSummary() => StudentDataStore.StudentList.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key,
                Count = g.Count(),
                Average = g.Average(s => s.Score)
            })
            .Cast<object>().ToList();

    public List<Student> AboveAverageAndOlderThan21()
    {
        // First calculate overall average score
        var avg = StudentDataStore.StudentList.Average(s => s.Score);

        // Return students above average AND older than 21
        return StudentDataStore.StudentList.Where(s => s.Score > avg && s.Age > 21).ToList();
    }


        // Assigns grade based on score using ternary operator: 80+ = A, 60–79 = B, below 60 = F
        public List<object> GetGrades() => StudentDataStore.StudentList.Select(s => new
            {
                s.Name,
                Grade = s.Score >= 80 ? "A" :
                        s.Score >= 60 ? "B" : "F"
            })
            .Cast<object>().ToList();
}
