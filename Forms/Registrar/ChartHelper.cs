using System.Windows.Forms.DataVisualization.Charting;
using STIERegistrar.Helpers;
using STIERegistrar.Models;

namespace STIERegistrar.Forms
{
    public static class ChartHelper
    {
        public static void ShowDocumentCounts(Chart chart, List<DocumentCount> counts)
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Legends.Clear();
            chart.Annotations.Clear();
            chart.BackColor = Color.White;
            chart.AntiAliasing = AntiAliasingStyles.All;
            chart.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            int max = counts.Count == 0 ? 0 : counts.Max(c => c.Count);
            int total = counts.Sum(c => c.Count);
            int interval = Math.Max(1, (int)Math.Ceiling(max / 5.0));
            int top = (int)Math.Ceiling((max + 0.5) / interval) * interval;
            if (top < 4) top = 4;

            var area = chart.ChartAreas[0];
            area.BackColor = Color.White;
            area.Position.Auto = true;
            area.InnerPlotPosition.Auto = true;

            area.AxisX.Interval = 1;
            area.AxisX.IsMarginVisible = false;
            area.AxisX.Minimum = 0.5;
            area.AxisX.Maximum = counts.Count + 0.5;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LineColor = UiHelper.LightLine;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 9f);
            area.AxisX.LabelStyle.ForeColor = UiHelper.TextDark;
            area.AxisX.LabelStyle.TruncatedLabels = false;
            area.AxisX.LabelAutoFitStyle = LabelAutoFitStyles.WordWrap | LabelAutoFitStyles.DecreaseFont;

            area.AxisY.Minimum = 0;
            area.AxisY.Maximum = top;
            area.AxisY.Interval = interval;
            area.AxisY.LabelStyle.Format = "0";
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.5f);
            area.AxisY.LabelStyle.ForeColor = UiHelper.TextMuted;
            area.AxisY.LineColor = Color.White;
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.MajorGrid.LineColor = UiHelper.LightLine;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            area.AxisY.Title = "Number of requests";
            area.AxisY.TitleFont = new Font("Segoe UI", 8.5f);
            area.AxisY.TitleForeColor = UiHelper.TextMuted;

            if (counts.Count == 0)
            {
                chart.Titles.Add(new Title("No requests yet", Docking.Top,
                    new Font("Segoe UI", 10f), UiHelper.TextMuted));
                return;
            }

            var series = new Series("Requests")
            {
                ChartType = SeriesChartType.Column,
                XValueType = ChartValueType.Int32,
                IsValueShownAsLabel = true,
                LabelFormat = "0",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                LabelForeColor = UiHelper.TextDark,
                BorderWidth = 0
            };
            series["PointWidth"] = counts.Count <= 2 ? "0.35" : counts.Count <= 4 ? "0.5" : "0.65";

            for (int i = 0; i < counts.Count; i++)
            {
                DocumentCount c = counts[i];
                int index = series.Points.AddXY(i + 1, c.Count);
                DataPoint point = series.Points[index];
                point.AxisLabel = c.DocumentName;
                point.Color = c.Count == max ? UiHelper.Yellow : UiHelper.Blue;

                double share = total == 0 ? 0 : c.Count * 100.0 / total;
                point.Label = c.Count + "  ·  " + share.ToString("0") + "%";
                point.ToolTip = c.DocumentName + ": " + c.Count
                    + (c.Count == 1 ? " request" : " requests") + " (" + share.ToString("0.#") + "% of all)";
            }

            series.SmartLabelStyle.Enabled = false;
            chart.Series.Add(series);

            chart.Titles.Add(new Title("Most requested is highlighted in yellow. Hover a bar for details.", Docking.Bottom,
                new Font("Segoe UI", 8f), UiHelper.TextMuted));
        }
    }
}