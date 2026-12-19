namespace ProjectItCompanyTimeTracking.Forms
{
	partial class TimeRecordEditForm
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
			lblSpecialist = new Label();
			cmbSpecialist = new ComboBox();
			lblProject = new Label();
			cmbProject = new ComboBox();
			lblDate = new Label();
			dtpWorkDate = new DateTimePicker();
			lblHours = new Label();
			numHours = new NumericUpDown();
			btnSave = new Button();
			btnCancel = new Button();
			((System.ComponentModel.ISupportInitialize)numHours).BeginInit();
			SuspendLayout();
			// 
			// lblSpecialist
			// 
			lblSpecialist.AutoSize = true;
			lblSpecialist.Location = new Point(16, 24);
			lblSpecialist.Name = "lblSpecialist";
			lblSpecialist.Size = new Size(110, 25);
			lblSpecialist.TabIndex = 0;
			lblSpecialist.Text = "Специалист:";
			// 
			// cmbSpecialist
			// 
			cmbSpecialist.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSpecialist.FormattingEnabled = true;
			cmbSpecialist.Location = new Point(132, 21);
			cmbSpecialist.Name = "cmbSpecialist";
			cmbSpecialist.Size = new Size(182, 33);
			cmbSpecialist.TabIndex = 1;
			// 
			// lblProject
			// 
			lblProject.AutoSize = true;
			lblProject.Location = new Point(16, 88);
			lblProject.Name = "lblProject";
			lblProject.Size = new Size(76, 25);
			lblProject.TabIndex = 2;
			lblProject.Text = "Проект:";
			// 
			// cmbProject
			// 
			cmbProject.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbProject.FormattingEnabled = true;
			cmbProject.Location = new Point(98, 85);
			cmbProject.Name = "cmbProject";
			cmbProject.Size = new Size(182, 33);
			cmbProject.TabIndex = 3;
			// 
			// lblDate
			// 
			lblDate.AutoSize = true;
			lblDate.Location = new Point(16, 156);
			lblDate.Name = "lblDate";
			lblDate.Size = new Size(53, 25);
			lblDate.TabIndex = 4;
			lblDate.Text = "Дата:";
			// 
			// dtpWorkDate
			// 
			dtpWorkDate.Location = new Point(75, 156);
			dtpWorkDate.Name = "dtpWorkDate";
			dtpWorkDate.Size = new Size(300, 31);
			dtpWorkDate.TabIndex = 5;
			// 
			// lblHours
			// 
			lblHours.AutoSize = true;
			lblHours.Location = new Point(16, 219);
			lblHours.Name = "lblHours";
			lblHours.Size = new Size(164, 25);
			lblHours.TabIndex = 6;
			lblHours.Text = "Количество часов:";
			// 
			// numHours
			// 
			numHours.DecimalPlaces = 2;
			numHours.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
			numHours.Location = new Point(186, 219);
			numHours.Maximum = new decimal(new int[] { 24, 0, 0, 0 });
			numHours.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
			numHours.Name = "numHours";
			numHours.Size = new Size(180, 31);
			numHours.TabIndex = 7;
			numHours.Value = new decimal(new int[] { 5, 0, 0, 65536 });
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
			// TimeRecordEditForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(numHours);
			Controls.Add(lblHours);
			Controls.Add(dtpWorkDate);
			Controls.Add(lblDate);
			Controls.Add(cmbProject);
			Controls.Add(lblProject);
			Controls.Add(cmbSpecialist);
			Controls.Add(lblSpecialist);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "TimeRecordEditForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Добавление записи учета времени";
			((System.ComponentModel.ISupportInitialize)numHours).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblSpecialist;
		private ComboBox cmbSpecialist;
		private Label lblProject;
		private ComboBox cmbProject;
		private Label lblDate;
		private DateTimePicker dtpWorkDate;
		private Label lblHours;
		private NumericUpDown numHours;
		private Button btnSave;
		private Button btnCancel;
	}
}