using System;
using System.IO;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using DrivingSchool.Data;
using DrivingSchool.Forms;
using DrivingSchool.Repositories.Implementations;
using DrivingSchool.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace DrivingSchool.Infrastructure
{
    public static class ContainerConfig
    {
        public static IContainer CreateContainer()
        {
            // 1. Чтение конфигурации Serilog из appsettings.json
            var builderConfig = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builderConfig.Build();

            // Инициализация глобального логгера Serilog
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            try
            {
                Log.Information("Контейнер зависимостей настраивается...");

                var containerBuilder = new ContainerBuilder();

                // 2. Интеграция Serilog с Autofac через Microsoft.Extensions.Logging
                var services = new ServiceCollection();
                services.AddLogging(loggingBuilder =>
                {
                    loggingBuilder.ClearProviders();
                    loggingBuilder.AddSerilog(dispose: true);
                });
                containerBuilder.Populate(services);

                // 3. Регистрация AppDbContext
                containerBuilder.RegisterType<AppDbContext>()
                    .AsSelf()
                    .InstancePerLifetimeScope();

                // 4. Регистрация ВСЕХ репозиториев (по списку Implementations)
                containerBuilder.RegisterType<CategoryRepository>().As<ICategoryRepository>().InstancePerLifetimeScope();
                containerBuilder.RegisterType<StudyGroupRepository>().As<IStudyGroupRepository>().InstancePerLifetimeScope();
                containerBuilder.RegisterType<InstructorRepository>().As<IInstructorRepository>().InstancePerLifetimeScope();
                containerBuilder.RegisterType<LessonTypeRepository>().As<ILessonTypeRepository>().InstancePerLifetimeScope();

                // Репозитории операций
                containerBuilder.RegisterType<ExamRepository>().As<IExamRepository>().InstancePerLifetimeScope();
                containerBuilder.RegisterType<PaymentRepository>().As<IPaymentRepository>().InstancePerLifetimeScope();
                containerBuilder.RegisterType<LessonRepository>().As<ILessonRepository>().InstancePerLifetimeScope();

                // Связь M:N
                containerBuilder.RegisterType<AttendanceRepository>().As<IAttendanceRepository>().InstancePerLifetimeScope();

                // 5. Регистрация ВСЕХ форм (точно по твоему скриншоту)
                // Главная форма
                containerBuilder.RegisterType<MainForm>().AsSelf().InstancePerLifetimeScope();

                // Категории
                containerBuilder.RegisterType<CategoryListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<CategoryEditForm>().AsSelf().InstancePerLifetimeScope();

                // Учебные группы
                containerBuilder.RegisterType<StudyGroupListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<StudyGroupEditForm>().AsSelf().InstancePerLifetimeScope();

                // Инструкторы
                containerBuilder.RegisterType<InstructorListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<InstructorEditForm>().AsSelf().InstancePerLifetimeScope();

                // Типы занятий
                containerBuilder.RegisterType<LessonTypeListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<LessonTypeEditForm>().AsSelf().InstancePerLifetimeScope();

                // Занятия (Уроки)
                containerBuilder.RegisterType<LessonListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<LessonAddForm>().AsSelf().InstancePerLifetimeScope();

                // Экзамены
                containerBuilder.RegisterType<ExamListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<ExamAddForm>().AsSelf().InstancePerLifetimeScope();

                // Платежи
                containerBuilder.RegisterType<PaymentListForm>().AsSelf().InstancePerLifetimeScope();
                containerBuilder.RegisterType<PaymentAddForm>().AsSelf().InstancePerLifetimeScope();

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