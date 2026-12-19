using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма добавления записи учета рабочего времени.
	/// </summary>
	public partial class TimeRecordEditForm : Form
	{
		public TimeRecord TimeRecord { get; private set; }

		public TimeRecordEditForm(
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			InitializeComponent();

			LoadSpecialists(specialistRepository);
			LoadProjects(projectRepository);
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

				int id = 0; // Записи учета времени только создаются
				int specialistId = (int)cmbSpecialist.SelectedValue;
				int projectId = (int)cmbProject.SelectedValue;
				DateTime workDate = dtpWorkDate.Value;
				decimal hours = numHours.Value;

				var created = TimeRecord.Create(id, specialistId, projectId, workDate, hours);
				TimeRecord = created;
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