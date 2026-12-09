using DrivingSchool.Entities.Reports;
using DrivingSchool.Reports;
using Microsoft.Extensions.Logging;
using System;
using System.Windows.Forms;

namespace DrivingSchool.Forms.Reports
{
	public partial class CategoryReportForm : Form
	{
		private readonly CategoryReport _report;
		private readonly ILogger<CategoryReportForm> _logger;

		public CategoryReportForm(CategoryReport report, ILogger<CategoryReportForm> logger)
		{
			InitializeComponent();
			_report = report ?? throw new ArgumentNullException(nameof(report));
			_logger = logger;
		}

		private void buttonGenerate_Click(object sender, EventArgs e)
		{
			using var dialog = new SaveFileDialog
			{
				Filter = "Word Documents (*.docx)|*.docx",
				FileName = $"Справочники_{DateTime.Now:yyyyMMdd}.docx"
			};

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				try
				{
					_report.Generate(
						dialog.FileName,
						checkBoxCategories.Checked,
						checkBoxGroups.Checked,
						checkBoxInstructors.Checked,
						checkBoxLessonTypes.Checked);

					MessageBox.Show("Отчет успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
					_logger.LogInformation("Отчет справочников создан пользователем");
					Close();
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
					_logger.LogError(ex, "Ошибка при создании отчета справочников");
				}
			}
		}
	}
}