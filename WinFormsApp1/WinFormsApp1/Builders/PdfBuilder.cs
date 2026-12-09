using System.Collections.Generic;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace DrivingSchool.Reports.Builders
{
	public class PdfBuilder
	{
		private readonly string _filePath;
		private Document _document;
		private Section _section;

		public PdfBuilder(string filePath)
		{
			_filePath = filePath;
		}

		public PdfBuilder Create()
		{
			_document = new Document();
			_document.Info.Title = "Отчет";

			// Явно задаём шрифт, чтобы избежать ошибки Courier New
			_document.Styles["Normal"].Font.Name = "Arial";
			_document.Styles["Normal"].Font.Size = 11;

			// Задаём шрифт для заголовков
			_document.Styles["Heading1"].Font.Name = "Arial";
			_document.Styles["Heading2"].Font.Name = "Arial";

			_section = _document.AddSection();
			return this;
		}

		public PdfBuilder AddHeader(string text)
		{
			var paragraph = _section.AddParagraph();
			paragraph.Format.Font.Bold = true;
			paragraph.Format.Font.Name = "Arial";
			paragraph.Format.Font.Size = 16;
			paragraph.AddFormattedText(text);
			return this;
		}

		public PdfBuilder AddText(string text)
		{
			var paragraph = _section.AddParagraph();
			paragraph.Format.Font.Name = "Arial";
			// ✅ ИСПРАВЛЕНО: используем AddText() вместо Add()
			paragraph.AddText(text);
			return this;
		}

		public PdfBuilder AddPieChart(string title, List<string> labels, List<double> values)
		{
			// Заголовок диаграммы (отдельным параграфом)
			var titleParagraph = _section.AddParagraph();
			titleParagraph.Format.Font.Bold = true;
			titleParagraph.Format.Font.Name = "Arial";
			titleParagraph.Format.Font.Size = 12;
			titleParagraph.Format.SpaceAfter = "0.5cm";
			titleParagraph.AddFormattedText(title);

			// Создаем диаграмму
			var chart = new Chart(ChartType.Pie2D);
			chart.Width = "15cm";
			chart.Height = "10cm";

			// ❌ УДАЛЕНО: chart.Font.Name = "Arial"; — у Chart нет свойства Font

			// Добавляем серию данных
			var series = chart.SeriesCollection.AddSeries();
			series.Name = title;
			series.Add(values.ToArray());

			// Добавляем подписи по осям X
			var xSeries = chart.XValues.AddXSeries();
			xSeries.Add(labels.ToArray());

			// Настройка подписей
			chart.XAxis.TickLabels.Format = "0";
			chart.XAxis.TickLabels.Font.Name = "Arial";

			// Добавляем диаграмму в секцию
			_section.Add(chart);

			return this;
		}

		public void Save()
		{
			var renderer = new PdfDocumentRenderer();
			renderer.Document = _document;
			renderer.RenderDocument();
			renderer.PdfDocument.Save(_filePath);
		}
	}
}