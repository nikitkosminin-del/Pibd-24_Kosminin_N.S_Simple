using System;
using System.Linq;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Enums;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма создания назначения специалиста на проект.
	/// </summary>
	public partial class ProjectAssignmentEditForm : Form
	{
		public ProjectAssignment Assignment { get; private set; }

		public ProjectAssignmentEditForm(
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			InitializeComponent();

			LoadSpecialists(specialistRepository);
			LoadProjects(projectRepository);
			LoadRoles();
		}

		private void LoadSpecialists(ISpecialistRepository specialistRepository)
		{
			cmbSpecialist.DataSource = specialistRepository.GetAll();
			cmbSpecialist.DisplayMember = "FullName";
			cmbSpecialist.ValueMember = "Id";
		}

		private void LoadProjects(IProjectRepository projectRepository)
		{
			cmbProject.DataSource = projectRepository.GetAll();
			cmbProject.DisplayMember = "Name";
			cmbProject.ValueMember = "Id";
		}

		private void LoadRoles()
		{
			// Загружаем все значения флагового перечисления, кроме None
			var roles = Enum.GetValues(typeof(SpecialistRole))
				.Cast<SpecialistRole>()
				.Where(role => role != SpecialistRole.None)
				.ToList();

			clbRoles.DataSource = roles;
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (cmbSpecialist.SelectedValue == null)
				{
					MessageBox.Show("Выберите специалиста.", "Ошибка проверки данных",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				if (cmbProject.SelectedValue == null)
				{
					MessageBox.Show("Выберите проект.", "Ошибка проверки данных",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				if (clbRoles.CheckedItems.Count == 0)
				{
					MessageBox.Show("Выберите хотя бы одну роль.", "Ошибка проверки данных",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				SpecialistRole selectedRole = SpecialistRole.None;
				foreach (var item in clbRoles.CheckedItems)
				{
					selectedRole |= (SpecialistRole)item;
				}

				int id = 0; // Для новой записи всегда 0, при редактировании мы ее не редактируем
				int specialistId = (int)cmbSpecialist.SelectedValue;
				int projectId = (int)cmbProject.SelectedValue;

				var created = ProjectAssignment.Create(id, specialistId, projectId, selectedRole);
				Assignment = created;
				DialogResult = DialogResult.OK;
				Close();
			}
			catch (ArgumentException ex)
			{
				MessageBox.Show(ex.Message, "Ошибка проверки данных",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}
	}
}