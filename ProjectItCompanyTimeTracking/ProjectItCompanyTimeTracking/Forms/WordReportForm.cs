using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Reports;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма настройки отчёта 1: выгрузка справочников в Word.
	/// </summary>
	public partial class WordReportForm : Form
	{
		private readonly IPositionRepository _positionRepository;
		private readonly ISpecialistRepository _specialistRepository;
		private readonly IProjectRepository _projectRepository;

		public WordReportForm(
			IPositionRepository positionRepository,
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			InitializeComponent();
			_positionRepository = positionRepository;
			_specialistRepository = specialistRepository;
			_projectRepository = projectRepository;
		}

		private void btnGenerate_Click(object sender, EventArgs e)
		{
			using (var dialog = new SaveFileDialog())
			{
				dialog.Filter = "Word документ (*.docx)|*.docx";
				dialog.FileName = "Справочники.docx";

				if (dialog.ShowDialog() == DialogResult.OK)
				{
					try
					{
						var report = new DirectoryReport(_positionRepository, _specialistRepository, _projectRepository);
						report.Generate(dialog.FileName, chkPositions.Checked, chkSpecialists.Checked, chkProjects.Checked);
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