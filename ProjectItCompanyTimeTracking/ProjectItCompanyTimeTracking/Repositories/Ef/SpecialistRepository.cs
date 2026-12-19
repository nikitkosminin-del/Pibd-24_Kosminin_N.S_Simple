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
			Log.Information("Получение списка специалистов");
			return _context.Specialists.AsNoTracking().ToList();
		}

		public Specialist GetById(int id)
		{
			Log.Information("Получение специалиста с Id = {Id}", id);
			return _context.Specialists.AsNoTracking().FirstOrDefault(s => s.Id == id);
		}

		public void Add(Specialist specialist)
		{
			try
			{
				_context.Specialists.Add(specialist);
				_context.SaveChanges();
				Log.Information("Добавлен специалист: {FullName}, надбавка: {Bonus}%", specialist.FullName, specialist.BonusPercent);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при добавлении специалиста: {FullName}", specialist.FullName);
				throw;
			}
		}

		public void Update(Specialist specialist)
		{
			try
			{
				var tracked = _context.Specialists.Local.FirstOrDefault(s => s.Id == specialist.Id);
				if (tracked != null)
				{
					_context.Entry(tracked).State = EntityState.Detached;
				}

				_context.Specialists.Update(specialist);
				_context.SaveChanges();
				Log.Information("Обновлён специалист с Id = {Id}: {FullName}", specialist.Id, specialist.FullName);
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при обновлении специалиста с Id = {Id}", specialist.Id);
				throw;
			}
		}

		public void Delete(int id)
		{
			try
			{
				var specialist = _context.Specialists.FirstOrDefault(s => s.Id == id);
				if (specialist != null)
				{
					_context.Specialists.Remove(specialist);
					_context.SaveChanges();
					Log.Information("Удалён специалист с Id = {Id}: {FullName}", id, specialist.FullName);
				}
			}
			catch (Exception ex)
			{
				Log.Error(ex, "Ошибка при удалении специалиста с Id = {Id}", id);
				throw;
			}
		}
	}
}