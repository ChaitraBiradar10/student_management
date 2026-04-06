using Microsoft.Extensions.Logging;
using StudentManagement.Core.DTOs;
using StudentManagement.Core.Entities;
using StudentManagement.Repository.Interfaces;
using StudentManagement.Service.Interfaces;

namespace StudentManagement.Service.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentResponseDto>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Fetching all students");
            var students = await _repository.GetAllAsync();
            return students.Select(MapToResponse);
        }

        public async Task<StudentResponseDto?> GetStudentByIdAsync(int id)
        {
            _logger.LogInformation("Fetching student with Id: {Id}", id);
            var student = await _repository.GetByIdAsync(id);
            return student is null ? null : MapToResponse(student);
        }

        public async Task<StudentResponseDto> CreateStudentAsync(StudentCreateDto dto)
        {
            _logger.LogInformation("Creating student with email: {Email}", dto.Email);

            var existing = await _repository.GetByEmailAsync(dto.Email);
            if (existing is not null)
                throw new InvalidOperationException($"A student with email '{dto.Email}' already exists.");

            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Age = dto.Age,
                Course = dto.Course,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddAsync(student);
            _logger.LogInformation("Student created with Id: {Id}", created.Id);
            return MapToResponse(created);
        }

        public async Task<StudentResponseDto?> UpdateStudentAsync(int id, StudentUpdateDto dto)
        {
            _logger.LogInformation("Updating student Id: {Id}", id);

            var student = await _repository.GetByIdAsync(id);
            if (student is null) return null;

            // Check email conflict with a different student
            var emailOwner = await _repository.GetByEmailAsync(dto.Email);
            if (emailOwner is not null && emailOwner.Id != id)
                throw new InvalidOperationException($"Email '{dto.Email}' is already taken by another student.");

            student.Name = dto.Name;
            student.Email = dto.Email;
            student.Age = dto.Age;
            student.Course = dto.Course;

            var updated = await _repository.UpdateAsync(student);
            return MapToResponse(updated);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            _logger.LogInformation("Deleting student Id: {Id}", id);
            return await _repository.DeleteAsync(id);
        }

        private static StudentResponseDto MapToResponse(Student s) => new()
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            Course = s.Course,
            CreatedDate = s.CreatedDate
        };
    }
}
