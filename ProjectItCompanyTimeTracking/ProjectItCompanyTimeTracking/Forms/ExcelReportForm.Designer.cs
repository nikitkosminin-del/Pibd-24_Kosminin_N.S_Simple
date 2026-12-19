namespace ProjectItCompanyTimeTracking.Forms
{
	partial class ExcelReportForm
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
			lblFrom = new Label();
			dtpFrom = new DateTimePicker();
			lblTo = new Label();
			dtpTo = new DateTimePicker();
			btnGenerate = new Button();
			btnCancel = new Button();
			lblSpecialist = new Label();
			cmbSpecialist = new ComboBox();
			SuspendLayout();
			// 
			// lblFrom
			// 
			lblFrom.AutoSize = true;
			lblFrom.Location = new Point(12, 151);
			lblFrom.Name = "lblFrom";
			lblFrom.Size = new Size(71, 25);
			lblFrom.TabIndex = 0;
			lblFrom.Text = "С даты:";
			// 
			// dtpFrom
			// 
			dtpFrom.Location = new Point(112, 151);
			dtpFrom.Name = "dtpFrom";
			dtpFrom.Size = new Size(300, 31);
			dtpFrom.TabIndex = 1;
			// 
			// lblTo
			// 
			lblTo.AutoSize = true;
			lblTo.Location = new Point(14, 207);
			lblTo.Name = "lblTo";
			lblTo.Size = new Size(80, 25);
			lblTo.TabIndex = 2;
			lblTo.Text = "По дату:";
			// 
			// dtpTo
			// 
			dtpTo.Location = new Point(112, 201);
			dtpTo.Name = "dtpTo";
			dtpTo.Size = new Size(300, 31);
			dtpTo.TabIndex = 3;
			// 
			// btnGenerate
			// 
			btnGenerate.Location = new Point(12, 404);
			btnGenerate.Name = "btnGenerate";
			btnGenerate.Size = new Size(153, 34);
			btnGenerate.TabIndex = 4;
			btnGenerate.Text = "Сформировать";
			btnGenerate.UseVisualStyleBackColor = true;
			btnGenerate.Click += btnGenerate_Click;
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
			// lblSpecialist
			// 
			lblSpecialist.AutoSize = true;
			lblSpecialist.Location = new Point(12, 42);
			lblSpecialist.Name = "lblSpecialist";
			lblSpecialist.Size = new Size(110, 25);
			lblSpecialist.TabIndex = 6;
			lblSpecialist.Text = "Специалист:";
			// 
			// cmbSpecialist
			// 
			cmbSpecialist.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSpecialist.FormattingEnabled = true;
			cmbSpecialist.Location = new Point(128, 39);
			cmbSpecialist.Name = "cmbSpecialist";
			cmbSpecialist.Size = new Size(182, 33);
			cmbSpecialist.TabIndex = 7;
			// 
			// ExcelReportForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(cmbSpecialist);
			Controls.Add(lblSpecialist);
			Controls.Add(btnCancel);
			Controls.Add(btnGenerate);
			Controls.Add(dtpTo);
			Controls.Add(lblTo);
			Controls.Add(dtpFrom);
			Controls.Add(lblFrom);
			Name = "ExcelReportForm";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Отчёт: Операции в Excel";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblFrom;
		private DateTimePicker dtpFrom;
		private Label lblTo;
		private DateTimePicker dtpTo;
		private Button btnGenerate;
		private Button btnCancel;
		private Label lblSpecialist;
		private ComboBox cmbSpecialist;
	}
}