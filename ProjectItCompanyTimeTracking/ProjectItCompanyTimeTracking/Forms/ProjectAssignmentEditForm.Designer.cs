namespace ProjectItCompanyTimeTracking.Forms
{
	partial class ProjectAssignmentEditForm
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
			lblRole = new Label();
			clbRoles = new CheckedListBox();
			btnSave = new Button();
			btnCancel = new Button();
			SuspendLayout();
			// 
			// lblSpecialist
			// 
			lblSpecialist.AutoSize = true;
			lblSpecialist.Location = new Point(20, 17);
			lblSpecialist.Name = "lblSpecialist";
			lblSpecialist.Size = new Size(110, 25);
			lblSpecialist.TabIndex = 0;
			lblSpecialist.Text = "Специалист:";
			// 
			// cmbSpecialist
			// 
			cmbSpecialist.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSpecialist.FormattingEnabled = true;
			cmbSpecialist.Location = new Point(136, 17);
			cmbSpecialist.Name = "cmbSpecialist";
			cmbSpecialist.Size = new Size(182, 33);
			cmbSpecialist.TabIndex = 1;
			// 
			// lblProject
			// 
			lblProject.AutoSize = true;
			lblProject.Location = new Point(26, 77);
			lblProject.Name = "lblProject";
			lblProject.Size = new Size(76, 25);
			lblProject.TabIndex = 2;
			lblProject.Text = "Проект:";
			// 
			// cmbProject
			// 
			cmbProject.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbProject.FormattingEnabled = true;
			cmbProject.Location = new Point(108, 77);
			cmbProject.Name = "cmbProject";
			cmbProject.Size = new Size(182, 33);
			cmbProject.TabIndex = 3;
			// 
			// lblRole
			// 
			lblRole.AutoSize = true;
			lblRole.Location = new Point(26, 135);
			lblRole.Name = "lblRole";
			lblRole.Size = new Size(55, 25);
			lblRole.TabIndex = 4;
			lblRole.Text = "Роль:";
			// 
			// clbRoles
			// 
			clbRoles.CheckOnClick = true;
			clbRoles.FormattingEnabled = true;
			clbRoles.Location = new Point(87, 135);
			clbRoles.Name = "clbRoles";
			clbRoles.Size = new Size(180, 144);
			clbRoles.TabIndex = 5;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(21, 402);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(112, 34);
			btnSave.TabIndex = 6;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(676, 404);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(112, 34);
			btnCancel.TabIndex = 7;
			btnCancel.Text = "Отмена";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// ProjectAssignmentEditForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(clbRoles);
			Controls.Add(lblRole);
			Controls.Add(cmbProject);
			Controls.Add(lblProject);
			Controls.Add(cmbSpecialist);
			Controls.Add(lblSpecialist);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "ProjectAssignmentEditForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Назначение на проект";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblSpecialist;
		private ComboBox cmbSpecialist;
		private Label lblProject;
		private ComboBox cmbProject;
		private Label lblRole;
		private CheckedListBox clbRoles;
		private Button btnSave;
		private Button btnCancel;
	}
}