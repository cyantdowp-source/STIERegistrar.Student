namespace STIERegistrar.Models
{
    public class DocumentCount
    {
        public string DocumentName { get; set; }
        public int Count { get; set; }
    }

    public class StatusCount
    {
        public string Status { get; set; }
        public int Count { get; set; }
    }

    public class ReportSummary
    {
        public int TotalRequests { get; set; }
        public decimal TotalFeesCollected { get; set; }
        public string MostRequestedDocument { get; set; } = "-";
        public int MostRequestedCount { get; set; }
    }
}
