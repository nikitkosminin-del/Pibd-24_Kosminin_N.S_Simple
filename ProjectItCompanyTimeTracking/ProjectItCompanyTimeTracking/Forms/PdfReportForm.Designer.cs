namespace ProjectItCompanyTimeTracking.Forms
{
	partial class PdfReportForm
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
			lblDate = new Label();
			dtpDate = new DateTimePicker();
			btnGenerate = new Button();
			btnCancel = new Button();
			SuspendLayout();
			// 
			// lblDate
			// 
			lblDate.AutoSize = true;
			lblDate.Location = new Point(14, 30);
			lblDate.Name = "lblDate";
			lblDate.Size = new Size(53, 25);
			lblDate.TabIndex = 0;
			lblDate.Text = "Дата:";
			// 
			// dtpDate
			// 
			dtpDate.Location = new Point(98, 30);
			dtpDate.Name = "dtpDate";
			dtpDate.Size = new Size(300, 31);
			dtpDate.TabIndex = 1;
			// 
			// btnGenerate
			// 
			btnGenerate.Location = new Point(14, 404);
			btnGenerate.Name = "btnGenerate";
			btnGenerate.Size = new Size(154, 34);
			btnGenerate.TabIndex = 2;
			btnGenerate.Text = "Сформировать";
			btnGenerate.UseVisualStyleBackColor = true;
			btnGenerate.Click += btnGenerate_Click;
			// 
			// btnCancel
			// 
			btnCancel.Location = new Point(676, 404);
			btnCancel.Name = "btnCancel";
			btnCancel.Size = new Size(112, 34);
			btnCancel.TabIndex = 3;
			btnCancel.Text = "Отмена";
			btnCancel.UseVisualStyleBackColor = true;
			btnCancel.Click += btnCancel_Click;
			// 
			// PdfReportForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCancel);
			Controls.Add(btnGenerate);
			Controls.Add(dtpDate);
			Controls.Add(lblDate);
			Name = "PdfReportForm";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Отчёт: Диаграмма в PDF";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblDate;
		private DateTimePicker dtpDate;
		private Button btnGenerate;
		private Button btnCancel;
	}
}