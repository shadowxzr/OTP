namespace DrivingSchool.Forms.Reports
{
	partial class ChartReportForm
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label labelDate;
		private System.Windows.Forms.DateTimePicker dateTimePickerDate;
		private System.Windows.Forms.Button buttonGenerate;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.labelDate = new System.Windows.Forms.Label();
			this.dateTimePickerDate = new System.Windows.Forms.DateTimePicker();
			this.buttonGenerate = new System.Windows.Forms.Button();

			this.labelDate.AutoSize = true;
			this.labelDate.Location = new System.Drawing.Point(12, 15);
			this.labelDate.Text = "Дата отчета:";

			this.dateTimePickerDate.Location = new System.Drawing.Point(12, 35);
			this.dateTimePickerDate.Size = new System.Drawing.Size(260, 23);
			this.dateTimePickerDate.Value = System.DateTime.Now;

			this.buttonGenerate.Location = new System.Drawing.Point(12, 70);
			this.buttonGenerate.Size = new System.Drawing.Size(260, 25);
			this.buttonGenerate.Text = "Сгенерировать отчет";
			this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);

			this.ClientSize = new System.Drawing.Size(284, 110);
			this.Controls.Add(this.labelDate);
			this.Controls.Add(this.dateTimePickerDate);
			this.Controls.Add(this.buttonGenerate);
			this.Text = "Отчет: Диаграмма";
		}
	}
}