using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class LessonRepository : ILessonRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<LessonRepository> _logger;

        public LessonRepository(AppDbContext context, ILogger<LessonRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Lesson entity)
        {
            _logger.LogInformation("Создание занятия: Date={Date}, GroupId={GroupId}, InstructorId={InstructorId}",
                entity.Date, entity.GroupId, entity.InstructorId);
            _context.Lessons.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Занятие создано с Id={Id}", entity.Id);
        }

        public IEnumerable<Lesson> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех занятий");
            return _context.Lessons.AsNoTracking().ToList();
        }

        public IEnumerable<Lesson> ReadByGroup(int groupId)
        {
            _logger.LogInformation("Запрос занятий для группы Id={GroupId}", groupId);
            return _context.Lessons.Where(l => l.GroupId == groupId).AsNoTracking().ToList();
        }
    }
}