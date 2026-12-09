using System;
using System.Windows.Forms;
using DrivingSchool.Reports;
using Microsoft.Extensions.Logging;

namespace DrivingSchool.Forms.Reports
{
	public partial class OperationsReportForm : Form
	{
		private readonly OperationsReport _report;
		private readonly ILogger<OperationsReportForm> _logger;

		public OperationsReportForm(OperationsReport report, ILogger<OperationsReportForm> logger)
		{
			InitializeComponent();
			_report = report ?? throw new ArgumentNullException(nameof(report));
			_logger = logger;
		}

		private void buttonGenerate_Click(object sender, EventArgs e)
		{
			using var dialog = new SaveFileDialog
			{
				Filter = "Excel Documents (*.xlsx)|*.xlsx",
				FileName = $"Операции_{DateTime.Now:yyyyMMdd}.xlsx"
			};

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					_report.Generate(
						dialog.FileName,
						dateTimePickerStart.Value,
						dateTimePickerEnd.Value);

					MessageBox.Show("Отчет успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
					_logger.LogInformation("Отчет операций создан пользователем");
					Close();
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					_logger.LogError(ex, "Ошибка при создании отчета операций");
				}
			}
		}
	}
}