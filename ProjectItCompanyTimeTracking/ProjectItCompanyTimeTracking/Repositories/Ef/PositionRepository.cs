using System.Collections.Generic;
using System.Linq;
using ProjectItCompanyTimeTracking.Data;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Repositories.Ef
{
	/// <summary>
	/// Репозиторий должностей через Entity Framework Core.
	/// </summary>
	public class PositionRepository : IPositionRepository
	{
		private readonly AppDbContext _context;

		public PositionRepository(AppDbContext context)
		{
			_context = context;
		}

		public IReadOnlyList<Position> GetAll()
		{
			return _context.Positions.ToList();
		}

		public Position GetById(int id)
		{
			return _context.Positions.FirstOrDefault(p => p.Id == id);
		}

		public void Add(Position position)
		{
			_context.Positions.Add(position);
			_context.SaveChanges();
		}

		public void Update(Position position)
		{
			_context.Positions.Update(position);
			_context.SaveChanges();
		}

		public void Delete(int id)
		{
			var position = GetById(id);
			if (position != null)
			{
				_context.Positions.Remove(position);
				_context.SaveChanges();
			}
		}
	}
}