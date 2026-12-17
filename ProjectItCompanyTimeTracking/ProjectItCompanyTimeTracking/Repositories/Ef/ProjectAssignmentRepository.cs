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
			Log.Information("Получение списка назначений на проекты");
			return _context.ProjectAssignments.AsNoTracking().ToList();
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
					Log.Information("Создано назначение: Специалист {SpecialistId} → Проект {ProjectId}, Роли: {Role}",
						assignment.SpecialistId, assignment.ProjectId, assignment.Role);
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Log.Error(ex, "Ошибка при создании назначения: Специалист {SpecialistId} → Проект {ProjectId}",
						assignment.SpecialistId, assignment.ProjectId);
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
						Log.Information("Удалено назначение с Id = {Id}", id);
					}
					transaction.Commit();
				}
				catch (Exception ex)
				{
					transaction.Rollback();
					Log.Error(ex, "Ошибка при удалении назначения с Id = {Id}", id);
					throw;
				}
			}
		}
	}
}