using Autofac;
using Autofac.Extensions.DependencyInjection;
using DrivingSchool.Data;
using DrivingSchool.Entities.Reports;
using DrivingSchool.Forms;
using DrivingSchool.Forms.Reports;
using DrivingSchool.Reports;
using DrivingSchool.Repositories.Implementations;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.IO;

namespace DrivingSchool.Infrastructure
{
	public static class ContainerConfig
	{
		public static IContainer CreateContainer()
		{
			var builderConfig = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

			IConfiguration configuration = builderConfig.Build();

			Log.Logger = new LoggerConfiguration()
				.ReadFrom.Configuration(configuration)
				.CreateLogger();

			try
			{
				Log.Information("Контейнер зависимостей настраивается...");

				var containerBuilder = new ContainerBuilder();

				var services = new ServiceCollection();
				services.AddLogging(loggingBuilder =>
				{
					loggingBuilder.ClearProviders();
					loggingBuilder.AddSerilog(dispose: true);
				});
				containerBuilder.Populate(services);

				containerBuilder.RegisterType<AppDbContext>()
					.AsSelf()
					.InstancePerLifetimeScope();

				// Справочники
				containerBuilder.RegisterType<CategoryRepository>().As<ICategoryRepository>().InstancePerLifetimeScope();
				containerBuilder.RegisterType<StudyGroupRepository>().As<IStudyGroupRepository>().InstancePerLifetimeScope();
				containerBuilder.RegisterType<InstructorRepository>().As<IInstructorRepository>().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonTypeRepository>().As<ILessonTypeRepository>().InstancePerLifetimeScope();

				// Операции
				containerBuilder.RegisterType<ExamRepository>().As<IExamRepository>().InstancePerLifetimeScope();
				containerBuilder.RegisterType<PaymentRepository>().As<IPaymentRepository>().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonRepository>().As<ILessonRepository>().InstancePerLifetimeScope();

				// ⚠️ ДОБАВЛЕН StudentRepository
				containerBuilder.RegisterType<StudentRepository>().As<IStudentRepository>().InstancePerLifetimeScope();

				// Связь M:N
				containerBuilder.RegisterType<AttendanceRepository>().As<IAttendanceRepository>().InstancePerLifetimeScope();

				// Формы
				containerBuilder.RegisterType<MainForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<CategoryListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<CategoryEditForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<StudyGroupListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<StudyGroupEditForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<InstructorListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<InstructorEditForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonTypeListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonTypeEditForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<LessonAddForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<ExamListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<ExamAddForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<PaymentListForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<PaymentAddForm>().AsSelf().InstancePerLifetimeScope();

				// Отчеты
				containerBuilder.RegisterType<CategoryReport>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<OperationsReport>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<ChartReport>().AsSelf().InstancePerLifetimeScope();

				// Формы отчетов
				containerBuilder.RegisterType<CategoryReportForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<OperationsReportForm>().AsSelf().InstancePerLifetimeScope();
				containerBuilder.RegisterType<ChartReportForm>().AsSelf().InstancePerLifetimeScope();

				return containerBuilder.Build();
			}
			catch (Exception ex)
			{
				Log.Fatal(ex, "Ошибка при настройке контейнера зависимостей");
				throw;
			}
		}
	}
}