using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Enums;
using ProjectItCompanyTimeTracking.Models;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма создания и редактирования проекта.
	/// </summary>
	public partial class ProjectEditForm : Form
	{
		public Project Project { get; private set; }

		public ProjectEditForm(Project project)
		{
			InitializeComponent();
			Project = project;

			LoadProjectTypes();

			if (project != null)
			{
				txtName.Text = project.Name;
				cmbType.SelectedItem = project.Type;
			}
		}

		private void LoadProjectTypes()
		{
			// Заполняем ComboBox значениями из перечисления ProjectType
			cmbType.DataSource = Enum.GetValues(typeof(ProjectType));
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (cmbType.SelectedItem == null)
				{
					MessageBox.Show("Выберите тип проекта.", "Ошибка проверки данных",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				int id = Project != null
					? Project.Id
					: new Random().Next(1, int.MaxValue);

				var selectedType = (ProjectType)cmbType.SelectedItem;

				var created = Project.Create(id, txtName.Text, selectedType);
				Project = created;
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