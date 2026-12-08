using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class InstructorRepository : IInstructorRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<InstructorRepository> _logger;

        public InstructorRepository(AppDbContext context, ILogger<InstructorRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Instructor entity)
        {
            _logger.LogInformation("Создание инструктора: {FirstName} {LastName}", entity.FirstName, entity.LastName);
            _context.Instructors.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Инструктор создан с Id={Id}", entity.Id);
        }

        public IEnumerable<Instructor> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех инструкторов");
            return _context.Instructors.AsNoTracking().ToList();
        }

        public Instructor ReadById(int id)
        {
            _logger.LogInformation("Поиск инструктора по Id={Id}", id);
            var entity = _context.Instructors.Find(id);
            if (entity == null) _logger.LogWarning("Инструктор с Id={Id} не найден", id);
            return entity;
        }

        public void Update(Instructor entity)
        {
            _logger.LogInformation("Обновление инструктора Id={Id}", entity.Id);
            _context.Instructors.Update(entity);
            _context.SaveChanges();
            _logger.LogInformation("Инструктор Id={Id} обновлен", entity.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление инструктора Id={Id}", id);
            var entity = _context.Instructors.Find(id);
            if (entity != null)
            {
                _context.Instructors.Remove(entity);
                _context.SaveChanges();
                _logger.LogInformation("Инструктор Id={Id} удален", id);
            }
            else
            {
                _logger.LogWarning("Попытка удаления несуществующего инструктора Id={Id}", id);
            }
        }
    }
}