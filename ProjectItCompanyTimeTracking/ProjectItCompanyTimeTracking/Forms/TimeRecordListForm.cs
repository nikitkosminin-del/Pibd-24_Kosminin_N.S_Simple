using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма списка записей учета рабочего времени.
	/// </summary>
	public partial class TimeRecordListForm : Form
	{
		private readonly ITimeRecordRepository _timeRecordRepository;
		private readonly ISpecialistRepository _specialistRepository;
		private readonly IProjectRepository _projectRepository;

		public TimeRecordListForm(
			ITimeRecordRepository timeRecordRepository,
			ISpecialistRepository specialistRepository,
			IProjectRepository projectRepository)
		{
			InitializeComponent();
			_timeRecordRepository = timeRecordRepository;
			_specialistRepository = specialistRepository;
			_projectRepository = projectRepository;
			LoadTimeRecords();
		}

		private void LoadTimeRecords()
		{
			dgvTimeRecords.DataSource = null;
			dgvTimeRecords.DataSource = _timeRecordRepository.GetAll();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var form = new TimeRecordEditForm(_specialistRepository, _projectRepository))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_timeRecordRepository.Add(form.TimeRecord);
					LoadTimeRecords();
				}
			}
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			LoadTimeRecords();
		}
	}
}