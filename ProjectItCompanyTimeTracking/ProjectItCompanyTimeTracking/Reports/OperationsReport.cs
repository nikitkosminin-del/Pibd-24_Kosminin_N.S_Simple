using System;
using System.Linq;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;
using Serilog;

namespace ProjectItCompanyTimeTracking.Reports
{
	public class OperationsReport
	{
		private readonly ITimeRecordRepository _timeRecordRepository;
		private readonly ISpecialistRepository _specialistRepository;

		public OperationsReport(
			ITimeRecordRepository timeRecordRepository,
			ISpecialistRepository specialistRepository)
		{
			_timeRecordRepository = timeRecordRepository;
			_specialistRepository = specialistRepository;
		}

		public void Generate(string filePath, DateTime from, DateTime to, int? specialistId = null)
		{
			try
			{
				var fromDate = from.Date;
				var toDate = to.Date.AddDays(1).AddTicks(-1);

				// LINQ: фильтрация по дате и (опционально) по специалисту
				var records = _timeRecordRepository.GetAll()
					.Where(r => r.WorkDate >= fromDate && r.WorkDate <= toDate)
					.Where(r => specialistId == null || r.SpecialistId == specialistId)
					.ToList();

				var specialists = _specialistRepository.GetAll().ToDictionary(s => s.Id, s => s.FullName);

				var builder = new ExcelBuilder();
				builder.AddTitle($"Отчёт по учёту времени за {from:dd.MM.yyyy} — {to:dd.MM.yyyy}");

				var rows = records.Select(r => new
				{
					Specialist = specialists.TryGetValue(r.SpecialistId, out var name) ? name : $"ID {r.SpecialistId}",
					Date = r.WorkDate.ToString("dd.MM.yyyy"),
					Hours = r.Hours
				}).ToList();

				var totalHours = rows.Sum(r => r.Hours);

				builder.AddTable(
					rows,
					new[] { "Специалист", "Дата", "Часы" },
					r => new object[] { r.Specialist, r.Date, r.Hours },
					new object[] { "", totalHours.ToString("F2") });

				builder.Save(filePath);
				Log.Information("Сформирован Excel-отчёт: {FilePath}", filePath);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при формировании Excel-отчёта");
				throw;
			}
		}
	}
}