using System.Data;
using ClassManager.Data;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace ClassManager;

class Program
{
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder().
            SetBasePath(Directory.GetCurrentDirectory()).
            AddJsonFile("appsettings.json").
            Build();
        
        var connectionString = config.GetConnectionString("DefaultConnection");
        
        IDbConnection connection = new MySqlConnection(connectionString);
        
        var studentRepository = new StudentRepository(connection);
        
        //studentRepository.AddStudent("Garrett Chitwood", "Mr. Bowman", "A");
        //studentRepository.UpdateStudentInfo(4, "Martin Septim", "Mr. Rogers", "B");
        //studentRepository.DeleteStudent(4);
        
        var students = studentRepository.GetAllStudents();

        foreach (var student in students)
        {
            Console.WriteLine($"ID : {student.StudentId} | Name: {student.StudentName} | Teacher: {student.Teacher} | Grade: {student.Grade}");
        }
    }
}