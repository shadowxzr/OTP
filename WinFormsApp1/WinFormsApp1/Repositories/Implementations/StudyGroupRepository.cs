using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class StudyGroupRepository : IStudyGroupRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<StudyGroupRepository> _logger;

        public StudyGroupRepository(AppDbContext context, ILogger<StudyGroupRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(StudyGroup entity)
        {
            _logger.LogInformation("Создание группы: Name={Name}", entity.Name);
            _context.StudyGroups.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Группа создана с Id={Id}", entity.Id);
        }

        public IEnumerable<StudyGroup> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех групп");
            return _context.StudyGroups.AsNoTracking().ToList();
        }

        public StudyGroup ReadById(int id)
        {
            _logger.LogInformation("Поиск группы по Id={Id}", id);
            var entity = _context.StudyGroups.Find(id);
            if (entity == null) _logger.LogWarning("Группа с Id={Id} не найдена", id);
            return entity;
        }

        public void Update(StudyGroup entity)
        {
            _logger.LogInformation("Обновление группы Id={Id}", entity.Id);
            _context.StudyGroups.Update(entity);
            _context.SaveChanges();
            _logger.LogInformation("Группа Id={Id} обновлена", entity.Id);
        }

        public void Delete(int id)
        {
            _logger.LogInformation("Удаление группы Id={Id}", id);
            var entity = _context.StudyGroups.Find(id);
            if (entity != null)
            {
                _context.StudyGroups.Remove(entity);
                _context.SaveChanges();
                _logger.LogInformation("Группа Id={Id} удалена", id);
            }
            else
            {
                _logger.LogWarning("Попытка удаления несуществующей группы Id={Id}", id);
            }
        }
    }
}