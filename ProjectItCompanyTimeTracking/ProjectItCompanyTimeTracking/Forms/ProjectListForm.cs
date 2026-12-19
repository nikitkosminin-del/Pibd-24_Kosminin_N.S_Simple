using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма списка проектов с возможностью добавления, редактирования и удаления.
	/// </summary>
	public partial class ProjectListForm : Form
	{
		private readonly IProjectRepository _projectRepository;

		public ProjectListForm(IProjectRepository projectRepository)
		{
			InitializeComponent();
			_projectRepository = projectRepository;
			LoadProjects();
		}

		private void LoadProjects()
		{
			dgvProjects.DataSource = null;
			dgvProjects.DataSource = _projectRepository.GetAll();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var form = new ProjectEditForm(null))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_projectRepository.Add(form.Project);
					LoadProjects();
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (dgvProjects.CurrentRow == null)
			{
				MessageBox.Show("Выберите проект для редактирования.", "Предупреждение",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var selected = (Project)dgvProjects.CurrentRow.DataBoundItem;
			using (var form = new ProjectEditForm(selected))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_projectRepository.Update(form.Project);
					LoadProjects();
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (dgvProjects.CurrentRow == null)
			{
				MessageBox.Show("Выберите проект для удаления.", "Предупреждение",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var selected = (Project)dgvProjects.CurrentRow.DataBoundItem;
			var result = MessageBox.Show($"Удалить проект «{selected.Name}»?", "Подтверждение",
				MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				_projectRepository.Delete(selected.Id);
				LoadProjects();
			}
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			LoadProjects();
		}
	}
}
