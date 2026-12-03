using System.Windows.Forms.DataVisualization.Charting;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Forms
{
    /// <summary>
    /// Fills the WinForms Chart control (Column series, count by document type).
    /// Used by the dashboard and the Reports page, so the code lives in one place.
    /// </summary>
    public static class ChartHelper
    {
        public static void ShowDocumentCounts(Chart chart, List<DocumentCount> counts)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Legends.Clear();

            var series = new Series("Requests")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = UiHelper.Blue,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                LabelForeColor = UiHelper.TextDark
            };
            series["PointWidth"] = "0.6";

            for (int i = 0; i < counts.Count; i++)
            {
                int index = series.Points.AddXY(counts[i].DocumentName, counts[i].Count);
                // The tallest bar (first one) is yellow, like the design.
                series.Points[index].Color = i == 0 ? UiHelper.Yellow : UiHelper.Blue;
            }
            chart.Series.Add(series);

            // Look of the axes
            var area = chart.ChartAreas[0];
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisX.LineColor = UiHelper.LightLine;
            area.AxisY.MajorGrid.LineColor = UiHelper.LightLine;
            area.AxisY.LineColor = Color.White;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisY.LabelStyle.ForeColor = UiHelper.TextMuted;
            area.AxisY.Minimum = 0;
            chart.BackColor = Color.White;

            // Show a message when there is no data.
            if (counts.Count == 0)
            {
                chart.Titles.Add(new Title("No requests yet", Docking.Top,
                    new Font("Segoe UI", 10f), UiHelper.TextMuted));
            }
        }
    }
}
