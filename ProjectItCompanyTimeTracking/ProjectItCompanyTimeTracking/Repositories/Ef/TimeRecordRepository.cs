using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;
using Serilog;

namespace ProjectItCompanyTimeTracking.Repositories.Ef
{
	/// <summary>
	/// Репозиторий записей учета времени через Entity Framework Core.
	/// </summary>
	public class TimeRecordRepository : ITimeRecordRepository
	{
		private readonly AppDbContext _context;

		public TimeRecordRepository(AppDbContext context)
		{
			_context = context;
		}

		public IReadOnlyList<TimeRecord> GetAll()
		{
			Log.Information("Получение списка записей учета времени");
			return _context.TimeRecords.AsNoTracking().ToList();
		}

		public void Add(TimeRecord record)
		{
			using (var transaction = _context.Database.BeginTransaction())
			{
				try
				{
					_context.TimeRecords.Add(record);
					_context.SaveChanges();
					transaction.Commit();
					Log.Information("Добавлена запись учета времени: Специалист {SpecialistId}, Проект {ProjectId}, Дата {Date}, Часы {Hours}",
						record.SpecialistId, record.ProjectId, record.WorkDate, record.Hours);
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Log.Error(ex, "Ошибка при добавлении записи учета времени: Специалист {SpecialistId}, Проект {ProjectId}",
						record.SpecialistId, record.ProjectId);
					throw;
				}
			}
		}
	}
}