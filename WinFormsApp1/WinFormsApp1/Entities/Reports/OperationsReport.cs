using System;
using System.Collections.Generic;
using System.Linq;
using DrivingSchool.Repositories.Interfaces;
using DrivingSchool.Reports.Builders;
using Microsoft.Extensions.Logging;

namespace DrivingSchool.Reports
{
	public class OperationsReport
	{
		private readonly IExamRepository _examRepository;
		private readonly IPaymentRepository _paymentRepository;
		private readonly IStudentRepository _studentRepository;
		private readonly ILogger<OperationsReport> _logger;

		public OperationsReport(
			IExamRepository examRepository,
			IPaymentRepository paymentRepository,
			IStudentRepository studentRepository,
			ILogger<OperationsReport> logger)
		{
			_examRepository = examRepository;
			_paymentRepository = paymentRepository;
			_studentRepository = studentRepository;
			_logger = logger;
		}

		public void Generate(string filePath, DateTime startDate, DateTime endDate)
		{
			_logger.LogInformation("Начало генерации отчета операций в Excel");
			_logger.LogInformation("Период: {Start} - {End}", startDate, endDate);

			try
			{
				var builder = new ExcelBuilder(filePath);
				builder.Create();
				builder.AddHeader("Отчет по операциям");
				builder.AddText($"Период: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}");
				builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
				builder.AddText("");

				// Получаем данные
				var exams = _examRepository.ReadAll()
					.Where(e => e.Date >= startDate && e.Date <= endDate)
					.ToList();
				var payments = _paymentRepository.ReadAll()
					.Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate)
					.ToList();
				var students = _studentRepository.ReadAll().ToList();

				// Создаем таблицу
				var headers = new List<string> { "Студент", "Экзамены", "Сумма платежей" };
				var rows = new List<List<string>>();

				foreach (var student in students)
				{
					var studentExams = exams.Count(e => e.StudentId == student.Id);
					var studentPayments = payments
						.Where(p => p.StudentId == student.Id)
						.Sum(p => p.Amount);

					rows.Add(new List<string>
					{
						$"{student.LastName} {student.FirstName}",
						studentExams.ToString(),
						studentPayments.ToString("F2")
					});
				}

				builder.AddTable(headers, rows);

				// Строка "Итого"
				var totalExams = exams.Count;
				var totalPayments = payments.Sum(p => p.Amount);
				builder.AddTotalRow(new List<string> { "ИТОГО", totalExams.ToString(), totalPayments.ToString("F2") });

				builder.Save();
				_logger.LogInformation("Отчет операций успешно сгенерирован в {Path}", filePath);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при генерации отчета операций");
				throw;
			}
		}
	}
}