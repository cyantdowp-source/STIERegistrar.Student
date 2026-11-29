namespace STIERegistrar.Helpers
{

    public static class TrackingNumberHelper
    {

        public static bool IsValidFormat(string text)
        {
            return !string.IsNullOrWhiteSpace(text)
                && System.Text.RegularExpressions.Regex.IsMatch(text.Trim().ToUpper(), @"^OSDR-\d{4}-\d{5}$");
        }
    }
}
