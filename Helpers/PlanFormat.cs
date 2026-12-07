using System.Globalization;

namespace GymManagement2.Helpers
{
    public class PlanFormat
    {
        public static string DurationText(int days)
        {
            if (days == 360 || days == 365) return "1 year";

            if (days >= 30 && days % 30 == 0)
            {
                var months = days / 30;
                return months == 1 ? "1 month" : $"{months} months";
            }

            return days == 1 ? "1 day" : $"{days} days";
        }

        // 1200 -> "1,200"  |  99.5 -> "99.5"
        public static string Money(decimal value, string format = "#,##0.##")
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }

}

