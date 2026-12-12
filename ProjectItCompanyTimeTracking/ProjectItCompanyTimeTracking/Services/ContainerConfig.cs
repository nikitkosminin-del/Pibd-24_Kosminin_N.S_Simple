using Autofac;
using Microsoft.EntityFrameworkCore;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Repositories.Ef;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Services
{
	/// <summary>
	/// Конфигурация IoC-контейнера Autofac: регистрация всех зависимостей.
	/// </summary>
	public static class ContainerConfig
	{
		/// <summary>
		/// Создает и настраивает контейнер, возвращает готовый экземпляр.
		/// </summary>
		public static IContainer Build()
		{
			var builder = new ContainerBuilder();

			// 1. Регистрация DbContext (строка подключения к LocalDB)
			// ВАЖНО: Если используешь PostgreSQL, замени UseSqlServer на UseNpgsql
			var connectionString = @"Server=(localdb)\mssqllocaldb;Database=ItCompanyDb;Trusted_Connection=True;";

			builder.Register(c =>
			{
				var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
				optionsBuilder.UseSqlServer(connectionString);
				return new AppDbContext(optionsBuilder.Options);
			}).InstancePerDependency();
			// InstancePerDependency означает: создавать новый контекст при каждом запросе.
			// Это правильно для Windows Forms, чтобы не держать одно соединение открытым.

			// 2. Регистрация репозиториев (теперь используем EF-версии, а не заглушки)
			// ВНИМАНИЕ: Эти классы мы создадим на Шаге 6, но регистрацию пишем сейчас.
			builder.RegisterType<PositionRepository>().As<IPositionRepository>().InstancePerDependency();
			builder.RegisterType<SpecialistRepository>().As<ISpecialistRepository>().InstancePerDependency();
			builder.RegisterType<ProjectRepository>().As<IProjectRepository>().InstancePerDependency();
			builder.RegisterType<ProjectAssignmentRepository>().As<IProjectAssignmentRepository>().InstancePerDependency();
			builder.RegisterType<TimeRecordRepository>().As<ITimeRecordRepository>().InstancePerDependency();

			return builder.Build();
		}
	}
}
