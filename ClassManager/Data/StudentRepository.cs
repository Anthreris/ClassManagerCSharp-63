using System.Data;
using ClassManager.Models;
using Dapper;

namespace ClassManager.Data;

public class StudentRepository : IStudentRepository
{
    private readonly IDbConnection _connection;

    public StudentRepository(IDbConnection connection)
    {
        _connection = connection;
    }
    
    public IEnumerable<Student> GetAllStudents()
    {
        return _connection.Query<Student>("SELECT * FROM Students;");
    }

    public void AddStudent(string studentName, string teacher, string grade)
    {
        _connection.Execute("INSERT INTO Students (StudentName, Teacher, Grade) VALUES (@studentName, @teacher, @grade)", 
            new { studentName, teacher, grade });
    }

    public void UpdateStudentInfo(int studentId, string studentName, string teacher, string grade)
    {
        _connection.Execute("UPDATE Students Set StudentName = @studentName, Teacher = @teacher, Grade = @grade WHERE StudentID = @studentId;",
            new {studentId, studentName, teacher, grade});
    }

    public void DeleteStudent(int studentId)
    {
        _connection.Execute("DELETE FROM Students WHERE StudentID = @studentId;", new { studentId });
    }
}