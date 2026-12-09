using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;

namespace DrivingSchool.Reports.Builders
{
	public class ExcelBuilder
	{
		private readonly string _filePath;
		private XLWorkbook _workbook;
		private IXLWorksheet _worksheet;
		private int _currentRow;

		public ExcelBuilder(string filePath)
		{
			_filePath = filePath;
		}

		public ExcelBuilder Create()
		{
			_workbook = new XLWorkbook();
			_worksheet = _workbook.Worksheets.Add("Отчет");
			_currentRow = 1;
			return this;
		}

		public ExcelBuilder AddHeader(string text)
		{
			var cell = _worksheet.Cell(_currentRow, 1);
			cell.Value = text;
			cell.Style.Font.Bold = true;
			cell.Style.Font.FontSize = 14;
			_currentRow++;
			return this;
		}

		public ExcelBuilder AddText(string text)
		{
			_worksheet.Cell(_currentRow, 1).Value = text;
			_currentRow++;
			return this;
		}

		public ExcelBuilder AddTable(List<string> headers, List<List<string>> rows)
		{
			// Валидация: все строки должны иметь одинаковое количество колонок
			if (rows.Any(row => row.Count != headers.Count))
			{
				throw new ArgumentException("Все строки должны иметь одинаковое количество колонок");
			}

			// Заголовок таблицы
			for (int i = 0; i < headers.Count; i++)
			{
				var cell = _worksheet.Cell(_currentRow, i + 1);
				cell.Value = headers[i];
				cell.Style.Font.Bold = true;
				cell.Style.Fill.BackgroundColor = XLColor.LightGray;
				cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
			}
			_currentRow++;

			// Данные
			foreach (var row in rows)
			{
				for (int i = 0; i < row.Count; i++)
				{
					var cell = _worksheet.Cell(_currentRow, i + 1);
					cell.Value = row[i];
					cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
				}
				_currentRow++;
			}

			return this;
		}

		public ExcelBuilder AddTotalRow(List<string> totals)
		{
			for (int i = 0; i < totals.Count; i++)
			{
				var cell = _worksheet.Cell(_currentRow, i + 1);
				cell.Value = totals[i];
				cell.Style.Font.Bold = true;
				cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
			}
			_currentRow++;
			return this;
		}

		public void Save()
		{
			_workbook.SaveAs(_filePath);
			_workbook.Dispose();
		}
	}
}