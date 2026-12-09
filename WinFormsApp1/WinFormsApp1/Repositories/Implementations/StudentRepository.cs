using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
	public class StudentRepository : IStudentRepository
	{
		private readonly AppDbContext _context;
		private readonly ILogger<StudentRepository> _logger;

		public StudentRepository(AppDbContext context, ILogger<StudentRepository> logger)
		{
			_context = context;
			_logger = logger;
		}

		public void Create(Student entity)
		{
			_logger.LogInformation("Регистрация студента: {FirstName} {LastName}", entity.FirstName, entity.LastName);
			_context.Students.Add(entity);
			_context.SaveChanges();
			_logger.LogInformation("Студент зарегистрирован с Id={Id}", entity.Id);
		}

		public IEnumerable<Student> ReadAll()
		{
			_logger.LogInformation("Запрос списка всех студентов");
			return _context.Students.AsNoTracking().ToList();
		}

		public Student ReadById(int id)
		{
			_logger.LogInformation("Поиск студента по Id={Id}", id);
			return _context.Students.Find(id);
		}
	}
}