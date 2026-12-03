using System.Globalization;
using System.Text;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using STIERegistrar.Models;

namespace STIERegistrar.Helpers
{
    public static class ExportHelper
    {
        public static void ExportCsv(string path, List<Request> list, ReportSummary summary)
        {
            var sb = new StringBuilder();
            sb.AppendLine("STI E-Registrar report");
            sb.AppendLine("Total requests," + summary.TotalRequests);
            sb.AppendLine("Total fees collected (PHP)," + Money(summary.TotalFeesCollected));
            sb.AppendLine("Most requested document," + Csv(summary.MostRequestedDocument));
            sb.AppendLine();
            sb.AppendLine("Tracking number,Student,Document,Copies,Date requested,Priority,Status,Total amount (PHP)");

            foreach (Request r in list)
            {
                sb.AppendLine(string.Join(",",
                    Csv(r.TrackingNumber),
                    Csv(r.StudentName),
                    Csv(r.DocumentName),
                    r.Copies,
                    r.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd"),
                    r.IsRush ? "Rush" : "Standard",
                    Csv(r.Status),
                    Money(r.TotalAmount)));
            }

            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        public static void ExportPdf(string path, List<Request> list, ReportSummary summary,
                                     List<StatusCount> statusCounts, string filterText)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("STI E-Registrar - Requests report").FontSize(16).Bold();
                        col.Item().Text(filterText).FontSize(8).FontColor(Colors.Grey.Darken1);
                    });

                    page.Content().PaddingVertical(12).Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text("Total requests: " + summary.TotalRequests
                            + "     Total fees collected: PHP " + summary.TotalFeesCollected.ToString("N2")
                            + "     Most requested: " + summary.MostRequestedDocument).Bold();

                        col.Item().Text(string.Join("     ", statusCounts.Select(s => s.Status + ": " + s.Count)));

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(105);
                                c.RelativeColumn(2);
                                c.RelativeColumn(2);
                                c.ConstantColumn(75);
                                c.ConstantColumn(70);
                                c.ConstantColumn(95);
                                c.ConstantColumn(75);
                            });

                            table.Header(h =>
                            {
                                foreach (string title in new[] { "Tracking number", "Student", "Document", "Date", "Priority", "Status", "Amount" })
                                    h.Cell().Element(HeaderCell).Text(title).Bold();
                            });

                            foreach (Request r in list)
                            {
                                table.Cell().Element(BodyCell).Text(r.TrackingNumber);
                                table.Cell().Element(BodyCell).Text(r.StudentName);
                                table.Cell().Element(BodyCell).Text(r.DocumentName);
                                table.Cell().Element(BodyCell).Text(r.CreatedAt.ToLocalTime().ToString("dd MMM yyyy"));
                                table.Cell().Element(BodyCell).Text(r.IsRush ? "Rush" : "Standard");
                                table.Cell().Element(BodyCell).Text(r.Status);
                                table.Cell().Element(BodyCell).Text("PHP " + r.TotalAmount.ToString("N2"));
                            }
                        });
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ");
                        t.CurrentPageNumber();
                        t.Span(" of ");
                        t.TotalPages();
                    });
                });
            }).GeneratePdf(path);
        }

        private static IContainer HeaderCell(IContainer c)
        {
            return c.Background(Colors.Blue.Lighten5).Padding(4);
        }

        private static IContainer BodyCell(IContainer c)
        {
            return c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);
        }

        private static string Money(decimal value)
        {
            return value.ToString("F2", CultureInfo.InvariantCulture);
        }

        private static string Csv(string value)
        {
            value ??= "";
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}
