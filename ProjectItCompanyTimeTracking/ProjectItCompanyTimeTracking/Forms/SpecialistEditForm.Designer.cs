namespace ProjectItCompanyTimeTracking.Forms
{
	partial class SpecialistEditForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			lblId = new Label();
			txtId = new TextBox();
			lblFullName = new Label();
			txtFullName = new TextBox();
			lblPosition = new Label();
			cmbPosition = new ComboBox();
			lblBonus = new Label();
			numBonusPercent = new NumericUpDown();
			btnSave = new Button();
			btnCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numBonusPercent).BeginInit();
			SuspendLayout();
			// 
			// lblId
			// 
			lblId.AutoSize = true;
			lblId.Location = new Point(21, 24);
			lblId.Name = "lblId";
			lblId.Size = new Size(34, 25);
			lblId.TabIndex = 0;
			lblId.Text = "ID:";
			// 
			// txtId
			// 
			txtId.Location = new Point(61, 24);
			txtId.Name = "txtId";
			txtId.ReadOnly = true;
			txtId.Size = new Size(150, 31);
			txtId.TabIndex = 1;
			// 
			// lblFullName
			// 
			lblFullName.AutoSize = true;
			lblFullName.Location = new Point(18, 79);
			lblFullName.Name = "lblFullName";
			lblFullName.Size = new Size(56, 25);
			lblFullName.TabIndex = 2;
			lblFullName.Text = "ФИО:";
			// 
			// txtFullName
			// 
			txtFullName.Location = new Point(80, 76);
			txtFullName.Name = "txtFullName";
			txtFullName.Size = new Size(150, 31);
			txtFullName.TabIndex = 3;
			// 
			// lblPosition
			// 
			lblPosition.AutoSize = true;
			lblPosition.Location = new Point(12, 130);
			lblPosition.Name = "lblPosition";
			lblPosition.Size = new Size(106, 25);
			lblPosition.TabIndex = 4;
			lblPosition.Text = "Должность:";
			// 
			// cmbPosition
			// 
			cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbPosition.FormattingEnabled = true;
			cmbPosition.Location = new Point(124, 130);
			cmbPosition.Name = "cmbPosition";
			cmbPosition.Size = new Size(182, 33);
			cmbPosition.TabIndex = 5;
			// 
			// lblBonus
			// 
			lblBonus.AutoSize = true;
			lblBonus.Location = new Point(12, 191);
			lblBonus.Name = "lblBonus";
			lblBonus.Size = new Size(125, 25);
			lblBonus.TabIndex = 6;
			lblBonus.Text = "Надбавка (%):";
			// 
			// numBonusPercent
			// 
			numBonusPercent.DecimalPlaces = 2;
			numBonusPercent.Location = new Point(143, 191);
			numBonusPercent.Name = "numBonusPercent";
			numBonusPercent.Size = new Size(180, 31);
			numBonusPercent.TabIndex = 7;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(12, 404);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(112, 34);
			btnSave.TabIndex = 8;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(676, 404);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(112, 34);
			btnCancel.TabIndex = 9;
			btnCancel.Text = "Отмена";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// SpecialistEditForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(numBonusPercent);
			Controls.Add(lblBonus);
			Controls.Add(cmbPosition);
			Controls.Add(lblPosition);
			Controls.Add(txtFullName);
			Controls.Add(lblFullName);
			Controls.Add(txtId);
			Controls.Add(lblId);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "SpecialistEditForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Специалист";
			((System.ComponentModel.ISupportInitialize)numBonusPercent).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblId;
		private TextBox txtId;
		private Label lblFullName;
		private TextBox txtFullName;
		private Label lblPosition;
		private ComboBox cmbPosition;
		private Label lblBonus;
		private NumericUpDown numBonusPercent;
		private Button btnSave;
		private Button btnCancel;
	}
}