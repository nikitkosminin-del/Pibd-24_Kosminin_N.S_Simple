using Autofac;
using ProjectItCompanyTimeTracking.Forms;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;
using ProjectItCompanyTimeTracking.Services;
using System;
using System.Windows.Forms;

namespace ProjectItCompanyTimeTracking
{
	/// <summary>
	/// Главная форма приложения с меню навигации.
	/// </summary>
	public partial class MainForm : Form
	{
		private readonly IContainer _container;

		public MainForm()
		{
			InitializeComponent();
			_container = ContainerConfig.Build();
		}

		private void menuPositions_Click(object sender, EventArgs e)
		{
			var repository = _container.Resolve<IPositionRepository>();
			var form = new PositionListForm(repository);
			form.ShowDialog();
		}

		private void menuSpecialists_Click(object sender, EventArgs e)
		{
			var specialistRepository = _container.Resolve<ISpecialistRepository>();
			var positionRepository = _container.Resolve<IPositionRepository>();
			var form = new SpecialistListForm(specialistRepository, positionRepository);
			form.ShowDialog();
		}

		private void menuProjects_Click(object sender, EventArgs e)
		{
			var repository = _container.Resolve<IProjectRepository>();
			var form = new ProjectListForm(repository);
			form.ShowDialog();
		}

		private void menuAssignments_Click(object sender, EventArgs e)
		{
			var assignmentRepository = _container.Resolve<IProjectAssignmentRepository>();
			var specialistRepository = _container.Resolve<ISpecialistRepository>();
			var projectRepository = _container.Resolve<IProjectRepository>();
			var form = new ProjectAssignmentListForm(assignmentRepository, specialistRepository, projectRepository);
			form.ShowDialog();
		}

		private void menuTimeRecords_Click(object sender, EventArgs e)
		{
			var timeRecordRepository = _container.Resolve<ITimeRecordRepository>();
			var specialistRepository = _container.Resolve<ISpecialistRepository>();
			var projectRepository = _container.Resolve<IProjectRepository>();
			var form = new TimeRecordListForm(timeRecordRepository, specialistRepository, projectRepository);
			form.ShowDialog();
		}

		private void menuReports_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Раздел отчетов находится в разработке.", "Отчеты",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}
}
