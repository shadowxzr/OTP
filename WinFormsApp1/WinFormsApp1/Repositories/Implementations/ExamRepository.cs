using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class ExamRepository : IExamRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ExamRepository> _logger;

        public ExamRepository(AppDbContext context, ILogger<ExamRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Exam entity)
        {
            _logger.LogInformation("Создание экзамена: StudentId={StudentId}, Type={ExamType}, Grade={Grade}",
                entity.StudentId, entity.ExamType, entity.Grade);
            _context.Exams.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Экзамен создан с Id={Id}", entity.Id);
        }

        public IEnumerable<Exam> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех экзаменов");
            return _context.Exams.AsNoTracking().ToList();
        }

        public IEnumerable<Exam> ReadByStudent(int studentId)
        {
            _logger.LogInformation("Запрос экзаменов для студента Id={StudentId}", studentId);
            return _context.Exams.Where(e => e.StudentId == studentId).AsNoTracking().ToList();
        }
    }
}