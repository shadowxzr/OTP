using System;
using System.Collections.Generic;
using System.Linq;
using DrivingSchool.Repositories.Interfaces;
using DrivingSchool.Reports.Builders;
using Microsoft.Extensions.Logging;

namespace DrivingSchool.Entities.Reports
{
	public class CategoryReport
	{
		private readonly ICategoryRepository _categoryRepository;
		private readonly IStudyGroupRepository _studyGroupRepository;
		private readonly IInstructorRepository _instructorRepository;
		private readonly ILessonTypeRepository _lessonTypeRepository;
		private readonly ILogger<CategoryReport> _logger;

		public CategoryReport(
			ICategoryRepository categoryRepository,
			IStudyGroupRepository studyGroupRepository,
			IInstructorRepository instructorRepository,
			ILessonTypeRepository lessonTypeRepository,
			ILogger<CategoryReport> logger)
		{
			_categoryRepository = categoryRepository;
			_studyGroupRepository = studyGroupRepository;
			_instructorRepository = instructorRepository;
			_lessonTypeRepository = lessonTypeRepository;
			_logger = logger;
		}

		public void Generate(string filePath, bool includeCategories, bool includeGroups,
							bool includeInstructors, bool includeLessonTypes)
		{
			_logger.LogInformation("Начало генерации отчета справочников в Word");
			_logger.LogInformation("Параметры: Categories={Cat}, Groups={Grp}, Instructors={Ins}, LessonTypes={LT}",
				includeCategories, includeGroups, includeInstructors, includeLessonTypes);

			try
			{
				var builder = new WordBuilder(filePath);
				builder.Create();
				builder.AddHeader("Справочники автошколы");
				builder.AddText($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
				builder.AddText("");

				if (includeCategories)
				{
					var categories = _categoryRepository.ReadAll().ToList();
					builder.AddHeader("Категории");
					builder.AddTable(
						new List<string> { "ID", "Тип" },
						categories.Select(c => new List<string> { c.Id.ToString(), c.Type.ToString() }).ToList(),
						new float[] { 2f, 5f }
					);
					builder.AddText("");
				}

				if (includeGroups)
				{
					var groups = _studyGroupRepository.ReadAll().ToList();
					builder.AddHeader("Учебные группы");
					builder.AddTable(
						new List<string> { "ID", "Название", "Категория" },
						groups.Select(g => new List<string> { g.Id.ToString(), g.Name, g.Category.Type.ToString() }).ToList(),
						new float[] { 2f, 5f, 3f }
					);
					builder.AddText("");
				}

				if (includeInstructors)
				{
					var instructors = _instructorRepository.ReadAll().ToList();
					builder.AddHeader("Инструкторы");
					builder.AddTable(
						new List<string> { "ID", "Имя", "Фамилия", "Телефон", "Опыт (лет)" },
						instructors.Select(i => new List<string> { i.Id.ToString(), i.FirstName, i.LastName, i.Phone, i.ExperiensYears.ToString() }).ToList(),
						new float[] { 2f, 3f, 3f, 3f, 2f }
					);
					builder.AddText("");
				}

				if (includeLessonTypes)
				{
					var lessonTypes = _lessonTypeRepository.ReadAll().ToList();
					builder.AddHeader("Типы занятий");
					builder.AddTable(
						new List<string> { "ID", "Название", "Теория" },
						lessonTypes.Select(lt => new List<string> { lt.Id.ToString(), lt.Name, lt.IsTheory ? "Да" : "Нет" }).ToList(),
						new float[] { 2f, 5f, 3f }
					);
				}

				builder.Save();
				_logger.LogInformation("Отчет справочников успешно сгенерирован в {Path}", filePath);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Ошибка при генерации отчета справочников");
				throw;
			}
		}
	}
}