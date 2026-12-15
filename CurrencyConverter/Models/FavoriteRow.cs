namespace CurrencyConverter.Models
{
    /// <summary>صف في جدول المفضلة (من عملة، إلى عملة).</summary>
    public class FavoriteRow
    {
        public string From { get; }
        public string To { get; }

        public FavoriteRow(string from, string to)
        {
            From = from;
            To = to;
        }
    }
}
