namespace ResearchTrace.Foundation
{
    // The visualization and record views share these offline example values.
    internal static class AirQualityStudy
    {
        internal const float HmmAccuracy = .74f;
        internal const float PersistenceAccuracy = .67f;
        internal const float HmmF1 = .71f;
        internal const float PersistenceF1 = .63f;

        internal static readonly string[] Months =
            { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        internal static readonly float[] MonthlyPm25 =
            { 26, 24, 29, 31, 35, 40, 43, 46, 42, 39, 32, 27 };
    }
}
