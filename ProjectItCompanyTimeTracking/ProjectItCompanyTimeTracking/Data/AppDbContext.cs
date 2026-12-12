using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjectItCompanyTimeTracking.Models;

namespace ProjectItCompanyTimeTracking.Data
{
	/// <summary>
	/// Контекст базы данных для Entity Framework Core.
	/// </summary>
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}

		// Наборы сущностей (таблицы)
		public DbSet<Position> Positions { get; set; }
		public DbSet<Specialist> Specialists { get; set; }
		public DbSet<Project> Projects { get; set; }
		public DbSet<ProjectAssignment> ProjectAssignments { get; set; }
		public DbSet<TimeRecord> TimeRecords { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// 1. Связь Один-ко-многим: Position -> Specialist
			modelBuilder.Entity<Specialist>()
				.HasOne<Position>()
				.WithMany()
				.HasForeignKey(s => s.PositionId)
				.OnDelete(DeleteBehavior.Restrict); // Нельзя удалить должность, если есть специалисты

			// 2. Связь Многие-ко-многим через ProjectAssignment
			// (ProjectAssignment — это промежуточная таблица)
			modelBuilder.Entity<ProjectAssignment>()
				.HasKey(pa => pa.Id); // Первичный ключ

			// Связь Assignment -> Specialist
			modelBuilder.Entity<ProjectAssignment>()
				.HasOne<Specialist>()
				.WithMany()
				.HasForeignKey(pa => pa.SpecialistId);

			// Связь Assignment -> Project
			modelBuilder.Entity<ProjectAssignment>()
				.HasOne<Project>()
				.WithMany()
				.HasForeignKey(pa => pa.ProjectId);

			// 3. Связь Один-ко-многим: TimeRecord -> Specialist
			modelBuilder.Entity<TimeRecord>()
				.HasOne<Specialist>()
				.WithMany()
				.HasForeignKey(tr => tr.SpecialistId);

			// 4. Связь Один-ко-многим: TimeRecord -> Project
			modelBuilder.Entity<TimeRecord>()
				.HasOne<Project>()
				.WithMany()
				.HasForeignKey(tr => tr.ProjectId);
		}
	}
}
