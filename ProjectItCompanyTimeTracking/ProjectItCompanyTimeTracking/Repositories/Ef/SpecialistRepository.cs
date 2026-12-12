using System.Collections.Generic;
using System.Linq;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Repositories.Ef
{
	/// <summary>
	/// Репозиторий специалистов через Entity Framework Core.
	/// </summary>
	public class SpecialistRepository : ISpecialistRepository
	{
		private readonly AppDbContext _context;

		public SpecialistRepository(AppDbContext context)
		{
			_context = context;
		}

		public IReadOnlyList<Specialist> GetAll()
		{
			return _context.Specialists.ToList();
		}

		public Specialist GetById(int id)
		{
			return _context.Specialists.FirstOrDefault(s => s.Id == id);
		}

		public void Add(Specialist specialist)
		{
			_context.Specialists.Add(specialist);
			_context.SaveChanges();
		}

		public void Update(Specialist specialist)
		{
			_context.Specialists.Update(specialist);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var specialist = GetById(id);
			if (specialist != null)
			{
				_context.Specialists.Remove(specialist);
				_context.SaveChanges();
			}
		}
	}
}
