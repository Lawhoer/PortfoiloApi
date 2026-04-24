namespace Portfoilo.Entities.Helpers
{
    public static class TimeHelper
    {
        private static readonly TimeZoneInfo _istanbul =
            TimeZoneInfo.FindSystemTimeZoneById(
                OperatingSystem.IsWindows() ? "Turkey Standard Time" : "Europe/Istanbul");

        public static DateTime NowIstanbul =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _istanbul);
    }
}
