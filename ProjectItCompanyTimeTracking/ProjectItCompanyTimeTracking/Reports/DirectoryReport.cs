using System;
using System.Linq;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;
using Serilog;

namespace ProjectItCompanyTimeTracking.Reports
{
	public class DirectoryReport
	{
		private readonly IPositionRepository _positionRepository;
		private readonly ISpecialistRepository _specialistRepository;
		private readonly IProjectRepository _projectRepository;

		public DirectoryReport(
			IPositionRepository positionRepository,
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			_positionRepository = positionRepository;
			_specialistRepository = specialistRepository;
			_projectRepository = projectRepository;
		}

		public void Generate(string filePath, bool includePositions, bool includeSpecialists, bool includeProjects)
		{
			try
			{
				var builder = new WordBuilder();

				builder.AddMainTitle("Отчёт по справочникам");

				if (includePositions)
				{
					var positions = _positionRepository.GetAll().ToList();
					builder.AddTitle("Должности");
					builder.AddTable(positions,
						new[] { "ID", "Название", "Ставка" },
						p => new[] { p.Id.ToString(), p.Title, p.BaseHourlyRate.ToString("F2") });
				}

				if (includeSpecialists)
				{
					var specialists = _specialistRepository.GetAll().ToList();
					builder.AddTitle("Специалисты");
					builder.AddTable(specialists,
						new[] { "ID", "ФИО", "Надбавка" },
						s => new[] { s.Id.ToString(), s.FullName, s.BonusPercent.ToString("F2") });
				}

				if (includeProjects)
				{
					var projects = _projectRepository.GetAll().ToList();
					builder.AddTitle("Проекты");
					builder.AddTable(projects,
						new[] { "ID", "Название", "Тип" },
						p => new[] { p.Id.ToString(), p.Name, p.Type.ToString() });
				}

				builder.Save(filePath);
				Log.Information("Сформирован Word-отчёт: {FilePath}", filePath);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при формировании Word-отчёта");
				throw;
			}
		}
	}
}