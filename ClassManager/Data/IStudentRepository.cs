using ClassManager.Models;

namespace ClassManager.Data;

public interface IStudentRepository
{
    public IEnumerable<Student> GetAllStudents();
    public void AddStudent(string studentName, string teacher, string grade);
    public void UpdateStudentInfo(int studentId, string studentName, string teacher, string grade);
    public void DeleteStudent(int studentId);
}