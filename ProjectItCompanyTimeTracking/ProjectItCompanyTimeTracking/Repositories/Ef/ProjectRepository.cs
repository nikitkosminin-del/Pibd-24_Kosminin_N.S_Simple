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
	/// Репозиторий проектов через Entity Framework Core.
	/// </summary>
	public class ProjectRepository : IProjectRepository
	{
		private readonly AppDbContext _context;

		public ProjectRepository(AppDbContext context)
		{
			_context = context;
		}

		public IReadOnlyList<Project> GetAll()
		{
			Log.Information("Получение списка проектов");
			return _context.Projects.AsNoTracking().ToList();
		}

		public Project GetById(int id)
		{
			Log.Information("Получение проекта с Id = {Id}", id);
			return _context.Projects.AsNoTracking().FirstOrDefault(p => p.Id == id);
		}

		public void Add(Project project)
		{
			try
			{
				_context.Projects.Add(project);
				_context.SaveChanges();
				Log.Information("Добавлен проект: {Name}, тип: {Type}", project.Name, project.Type);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при добавлении проекта: {Name}", project.Name);
				throw;
			}
		}

		public void Update(Project project)
		{
			try
			{
				var tracked = _context.Projects.Local.FirstOrDefault(p => p.Id == project.Id);
				if (tracked != null)
				{
					_context.Entry(tracked).State = EntityState.Detached;
				}

				_context.Projects.Update(project);
				_context.SaveChanges();
				Log.Information("Обновлён проект с Id = {Id}: {Name}", project.Id, project.Name);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при обновлении проекта с Id = {Id}", project.Id);
				throw;
			}
		}

		public void Delete(int id)
		{
			try
			{
				var project = _context.Projects.FirstOrDefault(p => p.Id == id);
				if (project != null)
				{
					_context.Projects.Remove(project);
					_context.SaveChanges();
					Log.Information("Удалён проект с Id = {Id}: {Name}", id, project.Name);
				}
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при удалении проекта с Id = {Id}", id);
				throw;
			}
		}
	}
}