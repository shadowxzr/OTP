namespace DrivingSchool.Forms.Reports
{
	partial class OperationsReportForm
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label labelStart;
		private System.Windows.Forms.Label labelEnd;
		private System.Windows.Forms.DateTimePicker dateTimePickerStart;
		private System.Windows.Forms.DateTimePicker dateTimePickerEnd;
		private System.Windows.Forms.Button buttonGenerate;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null)) components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.labelStart = new System.Windows.Forms.Label();
			this.labelEnd = new System.Windows.Forms.Label();
			this.dateTimePickerStart = new System.Windows.Forms.DateTimePicker();
			this.dateTimePickerEnd = new System.Windows.Forms.DateTimePicker();
			this.buttonGenerate = new System.Windows.Forms.Button();

			this.labelStart.AutoSize = true;
			this.labelStart.Location = new System.Drawing.Point(12, 15);
			this.labelStart.Text = "Дата начала:";

			this.dateTimePickerStart.Location = new System.Drawing.Point(12, 35);
			this.dateTimePickerStart.Size = new System.Drawing.Size(260, 23);
			this.dateTimePickerStart.Value = System.DateTime.Now.AddMonths(-1);

			this.labelEnd.AutoSize = true;
			this.labelEnd.Location = new System.Drawing.Point(12, 65);
			this.labelEnd.Text = "Дата окончания:";

			this.dateTimePickerEnd.Location = new System.Drawing.Point(12, 85);
			this.dateTimePickerEnd.Size = new System.Drawing.Size(260, 23);
			this.dateTimePickerEnd.Value = System.DateTime.Now;

			this.buttonGenerate.Location = new System.Drawing.Point(12, 115);
			this.buttonGenerate.Size = new System.Drawing.Size(260, 25);
			this.buttonGenerate.Text = "Сгенерировать отчет";
			this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);

			this.ClientSize = new System.Drawing.Size(284, 155);
			this.Controls.Add(this.labelStart);
			this.Controls.Add(this.dateTimePickerStart);
			this.Controls.Add(this.labelEnd);
			this.Controls.Add(this.dateTimePickerEnd);
			this.Controls.Add(this.buttonGenerate);
			this.Text = "Отчет: Операции";
		}
	}
}