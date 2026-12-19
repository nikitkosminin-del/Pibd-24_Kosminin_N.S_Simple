using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Reports;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	public partial class ExcelReportForm : Form
	{
		private readonly ITimeRecordRepository _timeRecordRepository;
		private readonly ISpecialistRepository _specialistRepository;

		public ExcelReportForm(
			ITimeRecordRepository timeRecordRepository,
			ISpecialistRepository specialistRepository)
		{
			InitializeComponent();
			_timeRecordRepository = timeRecordRepository;
			_specialistRepository = specialistRepository;

			dtpFrom.Value = DateTime.Today.AddMonths(-1);
			dtpTo.Value = DateTime.Today;

			LoadSpecialists();
		}

		private void LoadSpecialists()
		{
			// Добавляем пункт «Все специалисты»
			var specialists = _specialistRepository.GetAll();
			cmbSpecialist.Items.Clear();
			cmbSpecialist.Items.Add("Все специалисты");

			foreach (var specialist in specialists)
			{
				cmbSpecialist.Items.Add(specialist);
			}

			cmbSpecialist.DisplayMember = "FullName";
			cmbSpecialist.SelectedIndex = 0;
		}

		private void btnGenerate_Click(object sender, EventArgs e)
		{
			using (var dialog = new SaveFileDialog())
			{
				dialog.Filter = "Excel документ (*.xlsx)|*.xlsx";
				dialog.FileName = "Учет времени.xlsx";

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						int? specialistId = null;
						if (cmbSpecialist.SelectedIndex > 0 && cmbSpecialist.SelectedItem is Models.Specialist selected)
						{
							specialistId = selected.Id;
						}

						var report = new OperationsReport(_timeRecordRepository, _specialistRepository);
						report.Generate(dialog.FileName, dtpFrom.Value, dtpTo.Value, specialistId);
						MessageBox.Show("Отчёт сформирован.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
					}
					catch (Exception ex)
					{
						MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}

		private void btnCancel_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}