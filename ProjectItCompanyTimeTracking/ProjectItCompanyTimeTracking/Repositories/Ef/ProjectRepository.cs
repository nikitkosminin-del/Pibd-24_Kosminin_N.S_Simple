using System.Collections.Generic;
using System.Linq;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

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
			return _context.Projects.ToList();
		}

		public Project GetById(int id)
		{
			return _context.Projects.FirstOrDefault(p => p.Id == id);
		}

		public void Add(Project project)
		{
			_context.Projects.Add(project);
			_context.SaveChanges();
		}

		public void Update(Project project)
		{
			_context.Projects.Update(project);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var project = GetById(id);
			if (project != null)
			{
				_context.Projects.Remove(project);
				_context.SaveChanges();
			}
		}
	}
}