using System;
using System.Windows.Forms;
using DrivingSchool.Reports;
using Microsoft.Extensions.Logging;

namespace DrivingSchool.Forms.Reports
{
	public partial class ChartReportForm : Form
	{
		private readonly ChartReport _report;
		private readonly ILogger<ChartReportForm> _logger;

		public ChartReportForm(ChartReport report, ILogger<ChartReportForm> logger)
		{
			InitializeComponent();
			_report = report ?? throw new ArgumentNullException(nameof(report));
			_logger = logger;
		}

		private void buttonGenerate_Click(object sender, EventArgs e)
		{
			using var dialog = new SaveFileDialog
			{
				Filter = "PDF Documents (*.pdf)|*.pdf",
				FileName = $"Диаграмма_{DateTime.Now:yyyyMMdd}.pdf"
			};

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					_report.Generate(dialog.FileName, dateTimePickerDate.Value);

					MessageBox.Show("Отчет успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
					_logger.LogInformation("Отчет с диаграммой создан пользователем");
					Close();
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					_logger.LogError(ex, "Ошибка при создании отчета с диаграммой");
				}
			}
		}
	}
}