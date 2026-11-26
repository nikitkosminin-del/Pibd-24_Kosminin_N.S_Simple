using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма списка назначений на проекты.
	/// </summary>
	public partial class ProjectAssignmentListForm : Form
	{
		private readonly IProjectAssignmentRepository _assignmentRepository;
		private readonly ISpecialistRepository _specialistRepository;
		private readonly IProjectRepository _projectRepository;

		public ProjectAssignmentListForm(
			IProjectAssignmentRepository assignmentRepository,
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			InitializeComponent();
			_assignmentRepository = assignmentRepository;
			_specialistRepository = specialistRepository;
			_projectRepository = projectRepository;
			LoadAssignments();
		}

		private void LoadAssignments()
		{
			dgvAssignments.DataSource = null;
			dgvAssignments.DataSource = _assignmentRepository.GetAll();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var form = new ProjectAssignmentEditForm(_specialistRepository, _projectRepository))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_assignmentRepository.Add(form.Assignment);
					LoadAssignments();
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (dgvAssignments.CurrentRow == null)
			{
				MessageBox.Show("Выберите назначение для удаления.", "Предупреждение",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var selected = (ProjectAssignment)dgvAssignments.CurrentRow.DataBoundItem;
			var result = MessageBox.Show("Удалить выбранное назначение?", "Подтверждение",
				MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				_assignmentRepository.Delete(selected.Id);
				LoadAssignments();
			}
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			LoadAssignments();
		}
	}
}
