namespace ProjectItCompanyTimeTracking.Forms
{
	partial class ProjectAssignmentListForm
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
			dgvAssignments = new DataGridView();
			btnAdd = new Button();
			btnDelete = new Button();
			btnRefresh = new Button();
			((System.ComponentModel.ISupportInitialize)dgvAssignments).BeginInit();
			SuspendLayout();
			// 
			// dgvAssignments
			// 
			dgvAssignments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvAssignments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvAssignments.Location = new Point(50, 106);
			dgvAssignments.Name = "dgvAssignments";
			dgvAssignments.RowHeadersWidth = 62;
			dgvAssignments.Size = new Size(703, 225);
			dgvAssignments.TabIndex = 0;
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
			// btnDelete
			// 
			btnDelete.Location = new Point(248, 404);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(112, 34);
			btnDelete.TabIndex = 2;
			btnDelete.Text = "Удалить";
			btnDelete.UseVisualStyleBackColor = true;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnRefresh
			// 
			btnRefresh.Location = new Point(130, 404);
			btnRefresh.Name = "btnRefresh";
			btnRefresh.Size = new Size(112, 34);
			btnRefresh.TabIndex = 3;
			btnRefresh.Text = "Обновить";
			btnRefresh.UseVisualStyleBackColor = true;
			btnRefresh.Click += btnRefresh_Click;
			// 
			// ProjectAssignmentListForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnRefresh);
			Controls.Add(btnDelete);
			Controls.Add(btnAdd);
			Controls.Add(dgvAssignments);
			Name = "ProjectAssignmentListForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Назначения на проекты";
			((System.ComponentModel.ISupportInitialize)dgvAssignments).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView dgvAssignments;
		private Button btnAdd;
		private Button btnDelete;
		private Button btnRefresh;
	}
}