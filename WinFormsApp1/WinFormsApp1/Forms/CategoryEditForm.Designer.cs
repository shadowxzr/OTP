namespace DrivingSchool.Forms
{
	partial class CategoryEditForm
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button buttonSave;
		private System.Windows.Forms.ComboBox comboBoxCategoryType;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.buttonSave = new System.Windows.Forms.Button();
			this.comboBoxCategoryType = new System.Windows.Forms.ComboBox();

			// ComboBox для типа категории
			this.comboBoxCategoryType.FormattingEnabled = true;
			this.comboBoxCategoryType.Location = new System.Drawing.Point(12, 12);
			this.comboBoxCategoryType.Name = "comboBoxCategoryType";
			this.comboBoxCategoryType.Size = new System.Drawing.Size(260, 23);
			this.comboBoxCategoryType.TabIndex = 0;

			// Кнопка "Сохранить"
			this.buttonSave.Location = new System.Drawing.Point(12, 45);
			this.buttonSave.Name = "buttonSave";
			this.buttonSave.Size = new System.Drawing.Size(260, 25);
			this.buttonSave.TabIndex = 1;
			this.buttonSave.Text = "Сохранить";
			this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

			// Настройка формы
			this.ClientSize = new System.Drawing.Size(284, 85);
			this.Controls.Add(this.comboBoxCategoryType);
			this.Controls.Add(this.buttonSave);
			this.Name = "CategoryEditForm";
			this.Text = "Категория";
			this.Load += new System.EventHandler(this.CategoryEditForm_Load);
		}
	}
}