using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AttendanceRepository> _logger;

        public AttendanceRepository(AppDbContext context, ILogger<AttendanceRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Attendance attendance)
        {
            _logger.LogInformation("Создание записи посещаемости: StudentId={StudentId}, LessonId={LessonId}",
                attendance.StudentId, attendance.LessonId);

            // Транзакция для атомарности операции (Требование ЛР2, пункт 5)
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                _context.Attendances.Add(attendance);
                _context.SaveChanges();

                transaction.Commit();
                _logger.LogInformation("Запись посещаемости успешно создана");
            }
            catch (System.Exception ex)
            {
                transaction.Rollback();
                _logger.LogError(ex, "Ошибка при создании записи посещаемости, транзакция откатана");
                throw;
            }
        }

        public IEnumerable<Attendance> ReadAllByLesson(int lessonId)
        {
            _logger.LogInformation("Запрос посещаемости для урока Id={LessonId}", lessonId);
            var list = _context.Attendances
                .Where(a => a.LessonId == lessonId)
                .AsNoTracking()
                .ToList();

            _logger.LogInformation("Найдено {Count} записей", list.Count);
            return list;
        }
    }
}