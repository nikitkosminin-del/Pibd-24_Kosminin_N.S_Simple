using System;
using System.Linq;
using System.Windows.Forms;
using ProjectItCompanyTimeTracking.Models;
using ProjectItCompanyTimeTracking.Repositories.Interfaces;

namespace ProjectItCompanyTimeTracking.Forms
{
	/// <summary>
	/// Форма создания и редактирования специалиста.
	/// </summary>
	public partial class SpecialistEditForm : Form
	{
		public Specialist Specialist { get; private set; }
		private readonly IPositionRepository _positionRepository;

		public SpecialistEditForm(Specialist specialist, IPositionRepository positionRepository)
		{
			InitializeComponent();
			Specialist = specialist;
			_positionRepository = positionRepository;

			LoadPositions();

			if (specialist != null)
			{
				txtId.Text = specialist.Id.ToString();
				txtId.ReadOnly = true;
				txtFullName.Text = specialist.FullName;
				cmbPosition.SelectedValue = specialist.PositionId;
				numBonusPercent.Value = specialist.BonusPercent;
			}
		}

		private void LoadPositions()
		{
			cmbPosition.DataSource = _positionRepository.GetAll();
			cmbPosition.DisplayMember = "Title"; // Показываем название
			cmbPosition.ValueMember = "Id";      // Храним ID
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			try
			{
				if (cmbPosition.SelectedValue == null)
				{
					MessageBox.Show("Выберите должность из списка.", "Ошибка проверки данных",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				int id = Specialist != null
					? Specialist.Id
					: new Random().Next(1, int.MaxValue);

				int positionId = (int)cmbPosition.SelectedValue;

				var created = Specialist.Create(id, txtFullName.Text, positionId, numBonusPercent.Value);
				Specialist = created;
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