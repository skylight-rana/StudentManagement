using StudentManagement.Api.Models;

namespace StudentManagement.Api.Data
{
    public static class StudentDataStore
    {
        public static List<Student> Students = new()
        {
            new Student { Id = 1, Name = "Amit Sharma", Age = 21, Course = "C#", Email = "amit@gmail.com", PhoneNumber ="60345216" },
            new Student { Id = 2, Name = "Neha Singh", Age = 22, Course = "ASP.NET", Email = "neha@gmail.com", PhoneNumber ="9468512" }
        };
    }
}
