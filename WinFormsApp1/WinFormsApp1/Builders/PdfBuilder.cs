using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SixLabors.ImageSharp;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace DrivingSchool.Reports.Builders
{
	public class PdfBuilder
	{
		private readonly string _filePath;
		private string _header;
		private string _text;
		private List<(string Title, List<string> Labels, List<double> Values)> _charts;

		public PdfBuilder(string filePath)
		{
			_filePath = filePath;
			_charts = new List<(string, List<string>, List<double>)>();
		}

		public PdfBuilder Create()
		{
			QuestPDF.Settings.License = LicenseType.Community;
			return this;
		}

		public PdfBuilder AddHeader(string text) { _header = text; return this; }
		public PdfBuilder AddText(string text) { _text = text; return this; }

		public PdfBuilder AddPieChart(string title, List<string> labels, List<double> values)
		{
			_charts.Add((title, labels, values));
			return this;
		}

		public void Save()
		{
			Document.Create(container =>
			{
				container.Page(page =>
				{
					page.Size(PageSizes.A4);
					page.Margin(2, Unit.Centimetre);
					page.DefaultTextStyle(x => x.FontSize(12));

					page.Content().Column(column =>
					{
						column.Spacing(10);

						if (!string.IsNullOrEmpty(_header))
							column.Item().Text(_header).FontSize(16).Bold();

						if (!string.IsNullOrEmpty(_text))
							column.Item().Text(_text);

						foreach (var chart in _charts)
						{
							column.Item().PaddingTop(10).Text(chart.Title).FontSize(14).Bold();

							// Создаём PNG с диаграммой через SkiaSharp
							var chartImage = CreatePieChartImage(chart.Labels, chart.Values, 400, 300);

							column.Item().Image(chartImage);

							// Легенда
							column.Item().PaddingTop(10).Column(legend =>
							{
								legend.Spacing(5);
								var total = chart.Values.Sum();
								var colors = new[]
								{
									Colors.Blue.Medium, Colors.Red.Medium, Colors.Green.Medium,
									Colors.Orange.Medium, Colors.Purple.Medium, Colors.Yellow.Medium
								};

								for (int i = 0; i < chart.Labels.Count; i++)
								{
									var percent = total > 0 ? chart.Values[i] / total * 100 : 0;
									legend.Item().Text($"{chart.Labels[i]}: {chart.Values[i]:F2} ({percent:F1}%)");
								}
							});
						}
					});
				});
			}).GeneratePdf(_filePath);
		}

		private byte[] CreatePieChartImage(List<string> labels, List<double> values, int width, int height)
		{
			var info = new SKImageInfo(width, height);
			using var surface = SKSurface.Create(info);
			var canvas = surface.Canvas;
			canvas.Clear(SKColors.White);

			var total = values.Sum();
			if (total <= 0) return surface.Snapshot().Encode().ToArray();

			float cx = width / 2f;
			float cy = height / 2f;
			float radius = Math.Min(cx, cy) * 0.9f;

			var colors = new[]
			{
				SKColors.Blue, SKColors.Red, SKColors.Green,
				SKColors.Orange, SKColors.Purple, SKColors.Yellow
			};

			float startAngle = 0;
			for (int i = 0; i < values.Count; i++)
			{
				float sweepAngle = (float)(values[i] / total * 360);

				var path = new SKPath();
				path.MoveTo(cx, cy);

				int steps = Math.Max(20, (int)(sweepAngle));
				for (int s = 0; s <= steps; s++)
				{
					float angle = startAngle + sweepAngle * s / steps;
					double rad = angle * Math.PI / 180.0;
					path.LineTo(
						cx + radius * (float)Math.Cos(rad),
						cy + radius * (float)Math.Sin(rad));
				}

				path.Close();

				var paint = new SKPaint
				{
					Color = colors[i % colors.Length],
					Style = SKPaintStyle.Fill,
					IsAntialias = true
				};

				canvas.DrawPath(path, paint);
				startAngle += sweepAngle;
			}

			using var image = surface.Snapshot();
			using var data = image.Encode(SKEncodedImageFormat.Png, 100);
			return data.ToArray();
		}
	}
}