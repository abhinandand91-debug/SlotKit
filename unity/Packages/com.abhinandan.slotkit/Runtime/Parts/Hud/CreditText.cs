using System.Globalization;

namespace SlotKit
{
    /// <summary>Writes credits the same way everywhere: 12500 becomes "12,500".</summary>
    public static class CreditText
    {
        public static string Format(long credits)
        {
            return credits.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}
