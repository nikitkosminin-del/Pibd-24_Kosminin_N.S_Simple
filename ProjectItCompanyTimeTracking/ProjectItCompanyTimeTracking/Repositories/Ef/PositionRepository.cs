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
			Log.Information("Получение списка должностей");
			return _context.Positions.AsNoTracking().ToList();
		}

		public Position GetById(int id)
		{
			Log.Information("Получение должности с Id = {Id}", id);
			return _context.Positions.AsNoTracking().FirstOrDefault(p => p.Id == id);
		}

		public void Add(Position position)
		{
			try
			{
				_context.Positions.Add(position);
				_context.SaveChanges();
				Log.Information("Добавлена должность: {Title}, ставка: {Rate}", position.Title, position.BaseHourlyRate);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при добавлении должности: {Title}", position.Title);
				throw;
			}
		}

		public void Update(Position position)
		{
			try
			{
				var tracked = _context.Positions.Local.FirstOrDefault(p => p.Id == position.Id);
				if (tracked != null)
				{
					_context.Entry(tracked).State = EntityState.Detached;
				}

				_context.Positions.Update(position);
				_context.SaveChanges();
				Log.Information("Обновлена должность с Id = {Id}: {Title}", position.Id, position.Title);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при обновлении должности с Id = {Id}", position.Id);
				throw;
			}
		}

		public void Delete(int id)
		{
			try
			{
				var position = _context.Positions.FirstOrDefault(p => p.Id == id);
				if (position != null)
				{
					_context.Positions.Remove(position);
					_context.SaveChanges();
					Log.Information("Удалена должность с Id = {Id}: {Title}", id, position.Title);
				}
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при удалении должности с Id = {Id}", id);
				throw;
			}
		}
	}
}