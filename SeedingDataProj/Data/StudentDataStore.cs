using SeedingDataProj.Model;

namespace SeedingDataProj.Data;

public static class StudentDataStore
{
    public static List<Student> StudentList = new List<Student>
    {
        new Student { Id = 1, Name = "Abbey", Department = "Computer", Age = 22, Score = 85 },
        new Student { Id = 2, Name = "Zainab", Department = "Math", Age = 20, Score = 65 },
        new Student { Id = 3, Name = "Tosin", Department = "Physics", Age = 23, Score = 72 },
        new Student { Id = 4, Name = "Fatima", Department = "Computer", Age = 21, Score = 90 },
        new Student { Id = 5, Name = "Hanny", Department = "Math", Age = 24, Score = 45 },
        new Student { Id = 6, Name = "John", Department = "Physics", Age = 22, Score = 78 },
        new Student { Id = 7, Name = "Aisha", Department = "Computer", Age = 19, Score = 88 },
        new Student { Id = 8, Name = "Michael", Department = "Math", Age = 23, Score = 55 },
        new Student { Id = 9, Name = "Grace", Department = "Physics", Age = 21, Score = 67 },
        new Student { Id = 10, Name = "David", Department = "Computer", Age = 25, Score = 92 }
    };
}