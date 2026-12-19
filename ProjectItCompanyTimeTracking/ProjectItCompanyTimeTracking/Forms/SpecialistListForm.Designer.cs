namespace ProjectItCompanyTimeTracking.Forms
{
	partial class SpecialistListForm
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
			dgvSpecialists = new DataGridView();
			btnAdd = new Button();
			btnEdit = new Button();
			btnDelete = new Button();
			btnRefresh = new Button();
			((System.ComponentModel.ISupportInitialize)dgvSpecialists).BeginInit();
			SuspendLayout();
			// 
			// dgvSpecialists
			// 
			dgvSpecialists.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			dgvSpecialists.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			dgvSpecialists.Location = new Point(39, 34);
			dgvSpecialists.Name = "dgvSpecialists";
			dgvSpecialists.RowHeadersWidth = 62;
			dgvSpecialists.Size = new Size(718, 254);
			dgvSpecialists.TabIndex = 0;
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
			// btnEdit
			// 
			btnEdit.Location = new Point(142, 404);
			btnEdit.Name = "btnEdit";
			btnEdit.Size = new Size(153, 34);
			btnEdit.TabIndex = 2;
			btnEdit.Text = "Редактировать";
			btnEdit.UseVisualStyleBackColor = true;
			btnEdit.Click += btnEdit_Click;
			// 
			// btnDelete
			// 
			btnDelete.Location = new Point(432, 404);
			btnDelete.Name = "btnDelete";
			btnDelete.Size = new Size(112, 34);
			btnDelete.TabIndex = 3;
			btnDelete.Text = "Удалить";
			btnDelete.UseVisualStyleBackColor = true;
			btnDelete.Click += btnDelete_Click;
			// 
			// btnRefresh
			// 
			btnRefresh.Location = new Point(314, 404);
			btnRefresh.Name = "btnRefresh";
			btnRefresh.Size = new Size(112, 34);
			btnRefresh.TabIndex = 4;
			btnRefresh.Text = "Обновить";
			btnRefresh.UseVisualStyleBackColor = true;
			btnRefresh.Click += btnRefresh_Click;
			// 
			// SpecialistListForm
			// 
			AutoScaleDimensions = new SizeF(10F, 25F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnRefresh);
			Controls.Add(btnDelete);
			Controls.Add(btnEdit);
			Controls.Add(btnAdd);
			Controls.Add(dgvSpecialists);
			Name = "SpecialistListForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Специалисты";
			((System.ComponentModel.ISupportInitialize)dgvSpecialists).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private DataGridView dgvSpecialists;
		private Button btnAdd;
		private Button btnEdit;
		private Button btnDelete;
		private Button btnRefresh;
	}
}