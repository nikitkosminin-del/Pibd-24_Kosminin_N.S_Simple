using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ProjectItCompanyTimeTracking.Reports
{
	/// <summary>
	/// Строитель Word-документов (паттерн Builder).
	/// </summary>
	public class WordBuilder
	{
		private readonly Body _body;

		public WordBuilder()
		{
			_body = new Body();
		}

		public void AddMainTitle(string text)
		{
			var paragraphProperties = new ParagraphProperties(
				new Justification { Val = JustificationValues.Center }
			);

			var runProperties = new RunProperties(
				new Bold(),
				new FontSize { Val = "36" } // 36 half-points = 18 pt
			);

			var paragraph = new Paragraph(
				paragraphProperties,
				new Run(
					runProperties,
					new Text(text)
				)
			);

			_body.Append(paragraph);
		}

		public void AddTitle(string text)
		{
			var paragraph = new Paragraph(
				new Run(
					new RunProperties(new Bold()),
					new Text(text)
				)
			);
			_body.Append(paragraph);
		}

		public void AddText(string text)
		{
			_body.Append(new Paragraph(new Run(new Text(text))));
		}

		public void AddTable<T>(IEnumerable<T> data, string[] headers, Func<T, string[]> rowSelector)
		{
			var table = new Table();

			// Настройки таблицы: границы + ширина 100% (растягивание по странице)
			var tableProperties = new TableProperties(
				new TableBorders(
					new TopBorder { Val = BorderValues.Single },
					new BottomBorder { Val = BorderValues.Single },
					new LeftBorder { Val = BorderValues.Single },
					new RightBorder { Val = BorderValues.Single },
					new InsideHorizontalBorder { Val = BorderValues.Single },
					new InsideVerticalBorder { Val = BorderValues.Single }
				),
				new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct } // 5000 = 100% (50 * 100)
			);
			table.AppendChild(tableProperties);

			// Заголовочная строка
			var headerRow = new TableRow();
			foreach (var header in headers)
			{
				headerRow.Append(new TableCell(new Paragraph(new Run(new Text(header)))));
			}
			table.Append(headerRow);

			// Строки данных
			foreach (var item in data)
			{
				var row = new TableRow();
				var values = rowSelector(item);
				foreach (var value in values)
				{
					row.Append(new TableCell(new Paragraph(new Run(new Text(value)))));
				}
				table.Append(row);
			}

			_body.Append(table);
		}

		public void Save(string filePath)
		{
			using (var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
			{
				var mainPart = doc.AddMainDocumentPart();
				mainPart.Document = new Document(_body);
				mainPart.Document.Save();
			}
		}
	}
}