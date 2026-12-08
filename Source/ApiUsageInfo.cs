using System.Globalization;

namespace ShowTimes
{
    public sealed class ApiUsageInfo
    {
        public string PlanName { get; set; }
        public int SearchesLeft { get; set; }
        public int SearchesPerMonth { get; set; }
        public int ThisMonthUsage { get; set; }
        public string Error { get; set; }

        public ApiUsageInfo()
        {
            PlanName = string.Empty;
            Error = string.Empty;
        }

        public string Summary
        {
            get
            {
                if (!string.IsNullOrEmpty(Error))
                {
                    return "n/a";
                }
                string plan = string.IsNullOrEmpty(PlanName) ? string.Empty : PlanName + ": ";
                if (SearchesPerMonth > 0)
                {
                    return plan + SearchesLeft.ToString(CultureInfo.InvariantCulture) + "/"
                        + SearchesPerMonth.ToString(CultureInfo.InvariantCulture) + " searches left";
                }
                return plan + SearchesLeft.ToString(CultureInfo.InvariantCulture) + " searches left";
            }
        }
    }
}
