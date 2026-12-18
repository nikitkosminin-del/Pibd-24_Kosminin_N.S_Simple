using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ProjectItCompanyTimeTracking.Reports
{
	/// <summary>
	/// Строитель Excel-документов (паттерн Builder).
	/// </summary>
	public class ExcelBuilder
	{
		private readonly SheetData _sheetData = new SheetData();
		private readonly List<Row> _rows = new List<Row>();

		public void AddTitle(string text)
		{
			var row = new Row();
			row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(text) });
			_rows.Add(row);
		}

		public void AddText(string text)
		{
			var row = new Row();
			row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(text) });
			_rows.Add(row);
		}

		public void AddTable<T>(IEnumerable<T> data, string[] headers, Func<T, object[]> rowSelector, string totalLabel = "Итого")
		{
			var headerRow = new Row();
			foreach (var header in headers)
			{
				headerRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(header) });
			}
			_rows.Add(headerRow);

			var dataList = data.ToList();
			foreach (var item in dataList)
			{
				var row = new Row();
				foreach (var value in rowSelector(item))
				{
					row.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(value?.ToString() ?? "") });
				}
				_rows.Add(row);
			}

			if (dataList.Any())
			{
				var totalRow = new Row();
				totalRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(totalLabel) });
				_rows.Add(totalRow);
			}
		}

		public void Save(string filePath)
		{
			using (var doc = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
			{
				var workbookPart = doc.AddWorkbookPart();
				workbookPart.Workbook = new Workbook();

				var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
				worksheetPart.Worksheet = new Worksheet(_sheetData);

				var sheets = workbookPart.Workbook.AppendChild(new Sheets());
				sheets.Append(new Sheet
				{
					Id = workbookPart.GetIdOfPart(worksheetPart),
					SheetId = 1,
					Name = "Отчёт"
				});

				foreach (var row in _rows)
				{
					_sheetData.Append(row);
				}

				workbookPart.Workbook.Save();
			}
		}
	}
}