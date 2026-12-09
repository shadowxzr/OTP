namespace DrivingSchool.Forms.Reports
{
	partial class CategoryReportForm
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.CheckBox checkBoxCategories;
		private System.Windows.Forms.CheckBox checkBoxGroups;
		private System.Windows.Forms.CheckBox checkBoxInstructors;
		private System.Windows.Forms.CheckBox checkBoxLessonTypes;
		private System.Windows.Forms.Button buttonGenerate;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.checkBoxCategories = new System.Windows.Forms.CheckBox();
			this.checkBoxGroups = new System.Windows.Forms.CheckBox();
			this.checkBoxInstructors = new System.Windows.Forms.CheckBox();
			this.checkBoxLessonTypes = new System.Windows.Forms.CheckBox();
			this.buttonGenerate = new System.Windows.Forms.Button();

			this.checkBoxCategories.AutoSize = true;
			this.checkBoxCategories.Location = new System.Drawing.Point(12, 12);
			this.checkBoxCategories.Text = "Категории";
			this.checkBoxCategories.Checked = true;

			this.checkBoxGroups.AutoSize = true;
			this.checkBoxGroups.Location = new System.Drawing.Point(12, 35);
			this.checkBoxGroups.Text = "Учебные группы";
			this.checkBoxGroups.Checked = true;

			this.checkBoxInstructors.AutoSize = true;
			this.checkBoxInstructors.Location = new System.Drawing.Point(12, 58);
			this.checkBoxInstructors.Text = "Инструкторы";
			this.checkBoxInstructors.Checked = true;

			this.checkBoxLessonTypes.AutoSize = true;
			this.checkBoxLessonTypes.Location = new System.Drawing.Point(12, 81);
			this.checkBoxLessonTypes.Text = "Типы занятий";
			this.checkBoxLessonTypes.Checked = true;

			this.buttonGenerate.Location = new System.Drawing.Point(12, 110);
			this.buttonGenerate.Size = new System.Drawing.Size(260, 25);
			this.buttonGenerate.Text = "Сгенерировать отчет";
			this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);

			this.ClientSize = new System.Drawing.Size(284, 150);
			this.Controls.Add(this.checkBoxCategories);
			this.Controls.Add(this.checkBoxGroups);
			this.Controls.Add(this.checkBoxInstructors);
			this.Controls.Add(this.checkBoxLessonTypes);
			this.Controls.Add(this.buttonGenerate);
			this.Text = "Отчет: Справочники";
		}
	}
}