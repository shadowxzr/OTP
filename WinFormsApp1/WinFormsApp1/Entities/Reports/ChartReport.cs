using System;
using System.Collections.Generic;
using System.Linq;
using DrivingSchool.Repositories.Interfaces;
using DrivingSchool.Reports.Builders;
using Microsoft.Extensions.Logging;

namespace DrivingSchool.Reports
{
	public class ChartReport
	{
		private readonly IPaymentRepository _paymentRepository;
		private readonly ICategoryRepository _categoryRepository;
		private readonly ILogger<ChartReport> _logger;

		public ChartReport(
			IPaymentRepository paymentRepository,
			ICategoryRepository categoryRepository,
			ILogger<ChartReport> logger)
		{
			_paymentRepository = paymentRepository;
			_categoryRepository = categoryRepository;
			_logger = logger;
		}

		public void Generate(string filePath, DateTime reportDate)
		{
			_logger.LogInformation("Начало генерации отчета с диаграммой в PDF");
			_logger.LogInformation("Дата отчета: {Date}", reportDate);

			try
			{
				var builder = new PdfBuilder(filePath);
				builder.Create();
				builder.AddHeader("Распределение платежей по категориям");
				builder.AddText($"Дата отчета: {reportDate:dd.MM.yyyy}");
				builder.AddText("");

				// Получаем данные
				var payments = _paymentRepository.ReadAll()
					.Where(p => p.PaymentDate.Date == reportDate.Date)
					.ToList();

				// Группируем по категориям через LINQ
				var paymentsByCategory = payments
					.GroupBy(p => p.Student.Group.Category.Type)
					.Select(g => new
					{
						Category = g.Key.ToString(),
						TotalAmount = g.Sum(p => p.Amount)
					})
					.ToList();

				if (paymentsByCategory.Any())
				{
					var labels = paymentsByCategory.Select(x => x.Category).ToList();
					var values = paymentsByCategory.Select(x => (double)x.TotalAmount).ToList();

					builder.AddPieChart("Платежи по категориям", labels, values);
				}
				else
				{
					builder.AddText("Нет данных для отображения диаграммы");
				}

				builder.Save();
				_logger.LogInformation("Отчет с диаграммой успешно сгенерирован в {Path}", filePath);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при генерации отчета с диаграммой");
				throw;
			}
		}
	}
}