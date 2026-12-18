using System;
using System.Linq;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;
using Serilog;

namespace ProjectItCompanyTimeTracking.Reports
{
	public class ChartReport
	{
		private readonly ITimeRecordRepository _timeRecordRepository;
		private readonly ISpecialistRepository _specialistRepository;

		public ChartReport(
			ITimeRecordRepository timeRecordRepository,
			ISpecialistRepository specialistRepository)
		{
			_timeRecordRepository = timeRecordRepository;
			_specialistRepository = specialistRepository;
		}

		public void Generate(string filePath, DateTime date)
		{
			try
			{
				var records = _timeRecordRepository.GetAll()
					.Where(r => r.WorkDate.Date == date.Date)
					.ToList();

				var specialists = _specialistRepository.GetAll().ToDictionary(s => s.Id, s => s.FullName);

				var data = records
					.GroupBy(r => r.SpecialistId)
					.Select(g => new
					{
						Label = specialists.TryGetValue(g.Key, out var name) ? name : $"ID {g.Key}",
						Value = g.Sum(r => (double)r.Hours)
					})
					.ToList();

				var builder = new PdfBuilder();
				builder.AddTitle($"Распределение часов за {date:dd.MM.yyyy}");
				builder.AddText($"Всего записей: {records.Count}");

				if (data.Any())
				{
					builder.AddPieChart("Часы по специалистам", data.Select(d => (d.Label, d.Value)));
				}
				else
				{
					builder.AddText("Нет данных за выбранную дату.");
				}

				builder.Save(filePath);
				Log.Information("Сформирован PDF-отчёт: {FilePath}", filePath);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при формировании PDF-отчёта");
				throw;
			}
		}
	}
}