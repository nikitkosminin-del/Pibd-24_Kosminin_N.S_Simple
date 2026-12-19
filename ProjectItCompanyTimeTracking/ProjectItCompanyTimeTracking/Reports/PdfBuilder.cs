using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using PdfSharp;

namespace ProjectItCompanyTimeTracking.Reports
{
	/// <summary>
	/// Строитель PDF-документов с круговой диаграммой (паттерн Builder).
	/// </summary>
	public class PdfBuilder
	{
		private readonly Document _document = new Document();
		private readonly Section _section;

		public PdfBuilder()
		{
			_section = _document.AddSection();
		}

		public void AddTitle(string text)
		{
			var paragraph = _section.AddParagraph(text);
			paragraph.Format.Font.Bold = true;
			paragraph.Format.Font.Size = 16;
		}

		public void AddText(string text)
		{
			_section.AddParagraph(text);
		}

		public void AddPieChart(string title, IEnumerable<(string Label, double Value)> data)
		{
			var chart = _section.AddChart(ChartType.Pie2D);
			chart.Width = Unit.FromCentimeter(14);
			chart.Height = Unit.FromCentimeter(10);

			var series = chart.SeriesCollection.AddSeries();
			series.Name = title;

			// 1. Добавляем числовые значения
			foreach (var (label, value) in data)
			{
				series.Add(value);
			}

			// 2. Добавляем подписи (категории)
			var xSeries = chart.XValues.AddXSeries();
			foreach (var (label, value) in data)
			{
				xSeries.Add(label);
			}

			// 3. Добавляем легенду справа от диаграммы
			var legend = chart.RightArea.AddLegend();
			legend.Format.Font.Size = 8; // размер шрифта легенды
			legend.LineFormat.Color = Colors.DarkGray;
			legend.LineFormat.Width = Unit.FromPoint(1);

			// 4. Настраиваем отображение процентов на секторах
			chart.DataLabel.Type = DataLabelType.Percent;
			chart.DataLabel.Position = DataLabelPosition.OutsideEnd;
		}

		public void Save(string filePath)
		{
			var renderer = new PdfDocumentRenderer();
			renderer.Document = _document;
			PdfSharpLicense.SetAgplLicense();
			renderer.RenderDocument();
			renderer.PdfDocument.Save(filePath);
		}
	}
}
