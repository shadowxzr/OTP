using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace DrivingSchool.Reports.Builders
{
	public class WordBuilder
	{
		private readonly string _filePath;
		private WordprocessingDocument _document;
		private Body _body;

		public WordBuilder(string filePath)
		{
			_filePath = filePath;
		}

		public WordBuilder Create()
		{
			_document = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
			var mainPart = _document.AddMainDocumentPart();
			mainPart.Document = new Document();
			_body = mainPart.Document.AppendChild(new Body());
			return this;
		}

		public WordBuilder AddHeader(string text)
		{
			var paragraph = new Paragraph();
			var run = new Run(new Text(text));
			run.RunProperties = new RunProperties(new Bold());
			paragraph.Append(run);
			_body.Append(paragraph);
			return this;
		}

		public WordBuilder AddText(string text)
		{
			var paragraph = new Paragraph();
			var run = new Run(new Text(text));
			paragraph.Append(run);
			_body.Append(paragraph);
			return this;
		}

		public WordBuilder AddTable(List<string> headers, List<List<string>> rows, float[] columnWidths)
		{
			var table = new Table();

			// Настройка ширины колонок
			var tableGrid = new TableGrid();
			foreach (var width in columnWidths)
			{
				tableGrid.Append(new GridColumn { Width = (width * 1000).ToString() });
			}
			table.Append(tableGrid);

			// Заголовок таблицы
			var headerRow = new TableRow();
			foreach (var header in headers)
			{
				var cell = new TableCell(new Paragraph(new Run(new Text(header))));
				cell.TableCellProperties = new TableCellProperties(new Bold());
				headerRow.Append(cell);
			}
			table.Append(headerRow);

			// Данные таблицы
			foreach (var row in rows)
			{
				var tableRow = new TableRow();
				foreach (var cell in row)
				{
					tableRow.Append(new TableCell(new Paragraph(new Run(new Text(cell)))));
				}
				table.Append(tableRow);
			}

			_body.Append(table);
			return this;
		}

		public void Save()
		{
			_document.Save();
			_document.Dispose();
		}
	}
}