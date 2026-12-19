namespace ProjectItCompanyTimeTracking.Forms
{
	partial class ProjectEditForm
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
			lblName = new Label();
			txtName = new TextBox();
			lblType = new Label();
			cmbType = new ComboBox();
			btnSave = new Button();
			btnCancel = new Button();
			SuspendLayout();
			// 
			// lblName
			// 
			lblName.AutoSize = true;
			lblName.Location = new Point(14, 11);
			lblName.Name = "lblName";
			lblName.Size = new Size(94, 25);
			lblName.TabIndex = 0;
			lblName.Text = "Название:";
			// 
			// txtName
			// 
			txtName.Location = new Point(114, 12);
			txtName.Name = "txtName";
			txtName.Size = new Size(150, 31);
			txtName.TabIndex = 1;
			// 
			// lblType
			// 
			lblType.AutoSize = true;
			lblType.Location = new Point(10, 76);
			lblType.Name = "lblType";
			lblType.Size = new Size(116, 25);
			lblType.TabIndex = 2;
			lblType.Text = "Тип проекта:";
			// 
			// cmbType
			// 
			cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbType.FormattingEnabled = true;
			cmbType.Location = new Point(132, 73);
			cmbType.Name = "cmbType";
			cmbType.Size = new Size(182, 33);
			cmbType.TabIndex = 3;
			// 
			// btnSave
			// 
			btnSave.Location = new Point(14, 404);
			btnSave.Name = "btnSave";
			btnSave.Size = new Size(112, 34);
			btnSave.TabIndex = 4;
			btnSave.Text = "Сохранить";
			btnSave.UseVisualStyleBackColor = true;
			btnSave.Click += btnSave_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(676, 404);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(112, 34);
			btnCancel.TabIndex = 5;
			btnCancel.Text = "Отмена";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// ProjectEditForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnSave);
			Controls.Add(cmbType);
			Controls.Add(lblType);
			Controls.Add(txtName);
			Controls.Add(lblName);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "ProjectEditForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Проект";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblName;
		private TextBox txtName;
		private Label lblType;
		private ComboBox cmbType;
		private Button btnSave;
		private Button btnCancel;
	}
}