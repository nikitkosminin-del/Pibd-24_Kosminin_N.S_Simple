using System;
using System.Collections.Generic;
using System.Linq;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Repositories.Ef
{
	/// <summary>
	/// Репозиторий назначений на проекты через Entity Framework Core (с транзакциями).
	/// </summary>
	public class ProjectAssignmentRepository : IProjectAssignmentRepository
	{
		private readonly AppDbContext _context;

		public ProjectAssignmentRepository(AppDbContext context)
		{
			_context = context;
		}

		public IReadOnlyList<ProjectAssignment> GetAll()
		{
			return _context.ProjectAssignments.ToList();
		}

		public void Add(ProjectAssignment assignment)
		{
			using (var transaction = _context.Database.BeginTransaction())
			{
				try
				{
					_context.ProjectAssignments.Add(assignment);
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

		public void Delete(int id)
		{
			using (var transaction = _context.Database.BeginTransaction())
			{
				try
				{
					var assignment = _context.ProjectAssignments.FirstOrDefault(a => a.Id == id);
					if (assignment != null)
					{
						_context.ProjectAssignments.Remove(assignment);
						_context.SaveChanges();
					}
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