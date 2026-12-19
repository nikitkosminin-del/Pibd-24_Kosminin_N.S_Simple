namespace ProjectItCompanyTimeTracking.Forms
{
	partial class WordReportForm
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
			chkPositions = new CheckBox();
			chkSpecialists = new CheckBox();
			chkProjects = new CheckBox();
			btnGenerate = new Button();
			btnCancel = new Button();
			SuspendLayout();
			// 
			// chkPositions
			// 
			chkPositions.AutoSize = true;
			chkPositions.Location = new Point(48, 42);
			chkPositions.Name = "chkPositions";
			chkPositions.Size = new Size(129, 29);
			chkPositions.TabIndex = 0;
			chkPositions.Text = "Должности";
			chkPositions.UseVisualStyleBackColor = true;
			// 
			// chkSpecialists
			// 
			chkSpecialists.AutoSize = true;
			chkSpecialists.Location = new Point(48, 96);
			chkSpecialists.Name = "chkSpecialists";
			chkSpecialists.Size = new Size(145, 29);
			chkSpecialists.TabIndex = 1;
			chkSpecialists.Text = "Специалисты";
			chkSpecialists.UseVisualStyleBackColor = true;
			// 
			// chkProjects
			// 
			chkProjects.AutoSize = true;
			chkProjects.Location = new Point(48, 146);
			chkProjects.Name = "chkProjects";
			chkProjects.Size = new Size(111, 29);
			chkProjects.TabIndex = 2;
			chkProjects.Text = "Проекты";
			chkProjects.UseVisualStyleBackColor = true;
			// 
			// btnGenerate
			// 
			btnGenerate.Location = new Point(12, 404);
			btnGenerate.Name = "btnGenerate";
			btnGenerate.Size = new Size(150, 34);
			btnGenerate.TabIndex = 3;
			btnGenerate.Text = "Сформировать";
			btnGenerate.UseVisualStyleBackColor = true;
			btnGenerate.Click += btnGenerate_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(676, 404);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(112, 34);
			btnCancel.TabIndex = 4;
			btnCancel.Text = "Отмена";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// WordReportForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnGenerate);
			Controls.Add(chkProjects);
			Controls.Add(chkSpecialists);
			Controls.Add(chkPositions);
			Name = "WordReportForm";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Отчёт: Справочники в Word";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private CheckBox chkPositions;
		private CheckBox chkSpecialists;
		private CheckBox chkProjects;
		private Button btnGenerate;
		private Button btnCancel;
	}
}