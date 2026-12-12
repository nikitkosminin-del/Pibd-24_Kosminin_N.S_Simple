using System;
using System.Collections.Generic;
using System.Linq;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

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
			return _context.TimeRecords.ToList();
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
				}
				catch
				{
					transaction.Rollback();
					throw;
				}
			}
		}
	}
}