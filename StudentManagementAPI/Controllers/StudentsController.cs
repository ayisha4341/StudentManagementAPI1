using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [Authorize] // Requirement: JWT Authentication enabled
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetAll()
            => Ok(await _service.GetAllStudentsAsync());

        [HttpPost]
        public async Task<ActionResult> Create(StudentDto dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course
            };

            await _service.CreateStudentAsync(student);
            return Ok(new { message = "Student Created Successfully" });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, StudentDto dto)
        {
            var student = await _service.GetStudentByIdAsync(id);
            if (student == null) return NotFound(new { message = "Student not found" });

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Age = dto.Age;
            student.Course = dto.Course;

            await _service.UpdateStudentAsync(student);
            return Ok(new { message = "Student Updated Successfully" });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var student = await _service.GetStudentByIdAsync(id);
            if (student == null) return NotFound(new { message = "Student not found" });

            await _service.DeleteStudentAsync(id);
            return Ok(new { message = "Student Deleted Successfully" });
        }
    }
}