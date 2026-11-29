namespace STIERegistrar.Models
{
    public static class RequestStatus
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Processing = "Processing";
        public const string ReadyForPickup = "Ready for Pick-up";
        public const string Released = "Released";
        public const string Rejected = "Rejected";

        public static readonly string[] Flow =
        {
            Pending, Approved, Processing, ReadyForPickup, Released
        };

        public static readonly string[] All =
        {
            Pending, Approved, Processing, ReadyForPickup, Released, Rejected
        };

        public static string GetNext(string current)
        {
            int index = Array.IndexOf(Flow, current);
            if (index < 0 || index >= Flow.Length - 1) return null;
            return Flow[index + 1];
        }
    }
}
