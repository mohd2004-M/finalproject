namespace CurrencyConverter.Models
{
    /// <summary>إحصاءات الفترة: عدد الأيام وأدنى وأعلى سعر والمتوسط.</summary>
    public class HistoryStats
    {
        public int Days { get; }
        public decimal Min { get; }
        public decimal Max { get; }
        public decimal Average { get; }

        public HistoryStats(int days, decimal min, decimal max, decimal average)
        {
            Days = days;
            Min = min;
            Max = max;
            Average = average;
        }
    }
}
