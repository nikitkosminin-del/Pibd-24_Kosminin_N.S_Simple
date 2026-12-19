using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Reports;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма настройки отчёта 3: круговая диаграмма в PDF.
	/// </summary>
	public partial class PdfReportForm : Form
	{
		private readonly ITimeRecordRepository _timeRecordRepository;
		private readonly ISpecialistRepository _specialistRepository;

		public PdfReportForm(
			ITimeRecordRepository timeRecordRepository,
			ISpecialistRepository specialistRepository)
		{
			InitializeComponent();
			_timeRecordRepository = timeRecordRepository;
			_specialistRepository = specialistRepository;
		}

		private void btnGenerate_Click(object sender, EventArgs e)
		{
			using (var dialog = new SaveFileDialog())
			{
				dialog.Filter = "PDF документ (*.pdf)|*.pdf";
				dialog.FileName = "Диаграмма.pdf";

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var report = new ChartReport(_timeRecordRepository, _specialistRepository);
						report.Generate(dialog.FileName, dtpDate.Value);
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