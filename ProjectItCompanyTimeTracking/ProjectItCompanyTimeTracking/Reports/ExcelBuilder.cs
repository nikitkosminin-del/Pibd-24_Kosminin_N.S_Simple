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

		public void AddTable<T>(
	IEnumerable<T> data,
	string[] headers,
	Func<T, object[]> rowSelector,
	object[] totalValues = null,
	string totalLabel = "Итого")
		{
			// Заголовки
			var headerRow = new Row();
			foreach (var header in headers)
			{
				headerRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(header) });
			}
			_rows.Add(headerRow);

			// Данные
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

			// Строка «Итого»
			if (dataList.Any())
			{
				var totalRow = new Row();
				totalRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(totalLabel) });

				if (totalValues != null)
				{
					// Ограничиваем количество ячеек так, чтобы итог попал под нужную колонку.
					// В totalValues передаётся массив из (headers.Length - 1) элементов:
					// пустые ячейки для промежуточных столбцов + само итоговое значение.
					foreach (var value in totalValues)
					{
						totalRow.Append(new Cell { DataType = CellValues.String, CellValue = new CellValue(value?.ToString() ?? "") });
					}
				}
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

				// Настраиваем ширину колонок (автоширина)
				var columns = new Columns();
				columns.Append(new Column { Min = 1, Max = 1, Width = 25, CustomWidth = true }); // Специалист
				columns.Append(new Column { Min = 2, Max = 2, Width = 15, CustomWidth = true }); // Дата
				columns.Append(new Column { Min = 3, Max = 3, Width = 10, CustomWidth = true }); // Часы
				worksheetPart.Worksheet.InsertAt(columns, 0);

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