using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class LessonTypeRepository : ILessonTypeRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LessonTypeRepository> _logger;

        public LessonTypeRepository(AppDbContext context, ILogger<LessonTypeRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(LessonType entity)
        {
            _logger.LogInformation("Создание типа занятия: Name={Name}, IsTheory={IsTheory}", entity.Name, entity.IsTheory);
            _context.LessonTypes.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Тип занятия создан с Id={Id}", entity.Id);
        }

        public IEnumerable<LessonType> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех типов занятий");
            return _context.LessonTypes.AsNoTracking().ToList();
        }

        public LessonType ReadById(int id)
        {
            _logger.LogInformation("Поиск типа занятия по Id={Id}", id);
            var entity = _context.LessonTypes.Find(id);
            if (entity == null) _logger.LogWarning("Тип занятия с Id={Id} не найден", id);
            return entity;
        }

        public void Update(LessonType entity)
        {
            _logger.LogInformation("Обновление типа занятия Id={Id}", entity.Id);
            _context.LessonTypes.Update(entity);
            _context.SaveChanges();
            _logger.LogInformation("Тип занятия Id={Id} обновлен", entity.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление типа занятия Id={Id}", id);
            var entity = _context.LessonTypes.Find(id);
            if (entity != null)
            {
                _context.LessonTypes.Remove(entity);
                _context.SaveChanges();
                _logger.LogInformation("Тип занятия Id={Id} удален", id);
            }
            else
            {
                _logger.LogWarning("Попытка удаления несуществующего типа занятия Id={Id}", id);
            }
        }
    }
}