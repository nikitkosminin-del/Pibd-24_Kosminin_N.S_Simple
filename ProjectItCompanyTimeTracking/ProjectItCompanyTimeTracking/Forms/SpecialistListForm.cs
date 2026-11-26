using System;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма списка специалистов с возможностью добавления, редактирования и удаления.
	/// </summary>
	public partial class SpecialistListForm : Form
	{
		private readonly ISpecialistRepository _specialistRepository;
		private readonly IPositionRepository _positionRepository;

		public SpecialistListForm(ISpecialistRepository specialistRepository, IPositionRepository positionRepository)
		{
			InitializeComponent();
			_specialistRepository = specialistRepository;
			_positionRepository = positionRepository;
			LoadSpecialists();
		}

		private void LoadSpecialists()
		{
			dgvSpecialists.DataSource = null;
			dgvSpecialists.DataSource = _specialistRepository.GetAll();
		}

		private void btnAdd_Click(object sender, EventArgs e)
		{
			using (var form = new SpecialistEditForm(null, _positionRepository))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_specialistRepository.Add(form.Specialist);
					LoadSpecialists();
				}
			}
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (dgvSpecialists.CurrentRow == null)
			{
				MessageBox.Show("Выберите специалиста для редактирования.", "Предупреждение",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var selected = (Specialist)dgvSpecialists.CurrentRow.DataBoundItem;
			using (var form = new SpecialistEditForm(selected, _positionRepository))
			{
				if (form.ShowDialog() == DialogResult.OK)
				{
					_specialistRepository.Update(form.Specialist);
					LoadSpecialists();
				}
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (dgvSpecialists.CurrentRow == null)
			{
				MessageBox.Show("Выберите специалиста для удаления.", "Предупреждение",
					MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var selected = (Specialist)dgvSpecialists.CurrentRow.DataBoundItem;
			var result = MessageBox.Show($"Удалить специалиста «{selected.FullName}»?", "Подтверждение",
				MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (result == DialogResult.Yes)
			{
				_specialistRepository.Delete(selected.Id);
				LoadSpecialists();
			}
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			LoadSpecialists();
		}
	}
}