namespace ProjectItCompanyTimeTracking.Forms
{
	partial class TimeRecordListForm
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
			dgvTimeRecords = new DataGridView();
			btnAdd = new Button();
			btnRefresh = new Button();
			((System.ComponentModel.ISupportInitialize)dgvTimeRecords).BeginInit();
			SuspendLayout();
			// 
			// dgvTimeRecords
			// 
			dgvTimeRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvTimeRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvTimeRecords.Location = new Point(12, 67);
			dgvTimeRecords.Name = "dgvTimeRecords";
			dgvTimeRecords.RowHeadersWidth = 62;
			dgvTimeRecords.Size = new Size(776, 225);
			dgvTimeRecords.TabIndex = 0;
			// 
			// btnAdd
			// 
			btnAdd.Location = new Point(12, 404);
			btnAdd.Name = "btnAdd";
			btnAdd.Size = new Size(112, 34);
			btnAdd.TabIndex = 1;
			btnAdd.Text = "Добавить";
			btnAdd.UseVisualStyleBackColor = true;
			btnAdd.Click += btnAdd_Click;
			// 
			// btnRefresh
			// 
			btnRefresh.Location = new Point(130, 404);
			btnRefresh.Name = "btnRefresh";
			btnRefresh.Size = new Size(112, 34);
			btnRefresh.TabIndex = 2;
			btnRefresh.Text = "Обновить";
			btnRefresh.UseVisualStyleBackColor = true;
			btnRefresh.Click += btnRefresh_Click;
			// 
			// TimeRecordListForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnRefresh);
			Controls.Add(btnAdd);
			Controls.Add(dgvTimeRecords);
			Name = "TimeRecordListForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Учет рабочего времени";
			((System.ComponentModel.ISupportInitialize)dgvTimeRecords).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView dgvTimeRecords;
		private Button btnAdd;
		private Button btnRefresh;
	}
}