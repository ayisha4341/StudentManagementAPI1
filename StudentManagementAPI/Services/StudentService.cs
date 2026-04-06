using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
            => await _repository.GetAllStudentsAsync();

        public async Task<Student?> GetStudentByIdAsync(int id)
            => await _repository.GetStudentByIdAsync(id);

        public async Task CreateStudentAsync(Student student)
            => await _repository.AddStudentAsync(student);

        public async Task UpdateStudentAsync(Student student)
            => await _repository.UpdateStudentAsync(student);

        public async Task DeleteStudentAsync(int id)
            => await _repository.DeleteStudentAsync(id);
    }
}