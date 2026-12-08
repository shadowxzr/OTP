using DrivingSchool.Data;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace DrivingSchool.Repositories.Implementations
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(AppDbContext context, ILogger<PaymentRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public void Create(Payment entity)
        {
            _logger.LogInformation("Создание платежа: StudentId={StudentId}, Amount={Amount}", entity.StudentId, entity.Amount);
            _context.Payments.Add(entity);
            _context.SaveChanges();
            _logger.LogInformation("Платеж создан с Id={Id}", entity.Id);
        }

        public IEnumerable<Payment> ReadAll()
        {
            _logger.LogInformation("Запрос списка всех платежей");
            return _context.Payments.AsNoTracking().ToList();
        }

        public IEnumerable<Payment> ReadByStudent(int studentId)
        {
            _logger.LogInformation("Запрос платежей для студента Id={StudentId}", studentId);
            return _context.Payments.Where(p => p.StudentId == studentId).AsNoTracking().ToList();
        }
    }
}