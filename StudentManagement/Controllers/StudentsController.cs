using Microsoft.AspNetCore.Mvc;
using StudentManagement.Api.Data;
using StudentManagement.Api.Models;
using System.Linq;

namespace StudentManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(StudentDataStore.Students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = StudentDataStore.Students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found");

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent([FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(student.Name))
                return BadRequest("Student name is required");

            student.Id = StudentDataStore.Students.Any()
                ? StudentDataStore.Students.Max(s => s.Id) + 1
                : 1;

            StudentDataStore.Students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, [FromBody] Student updatedStudent)
        {
            var existingStudent = StudentDataStore.Students
                .FirstOrDefault(s => s.Id == id);

            if (existingStudent == null)
                return NotFound("Student not found");

            existingStudent.Name = updatedStudent.Name;
            existingStudent.Age = updatedStudent.Age;
            existingStudent.Course = updatedStudent.Course;
            existingStudent.Email = updatedStudent.Email;
            existingStudent.PhoneNumber = updatedStudent.PhoneNumber;

            return Ok(existingStudent);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = StudentDataStore.Students
                .FirstOrDefault(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found");

            StudentDataStore.Students.Remove(student);
            return NoContent();
        }
    }
}
