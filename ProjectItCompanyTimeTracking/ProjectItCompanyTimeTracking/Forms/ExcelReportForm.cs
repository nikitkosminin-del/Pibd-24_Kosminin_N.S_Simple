using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Reports;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма настройки отчёта 2: выгрузка операций в Excel за период.
	/// </summary>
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
						var report = new OperationsReport(_timeRecordRepository, _specialistRepository);
						report.Generate(dialog.FileName, dtpFrom.Value, dtpTo.Value);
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