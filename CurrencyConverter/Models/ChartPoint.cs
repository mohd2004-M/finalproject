using System;

namespace CurrencyConverter.Models
{
    /// <summary>نقطة في الرسم البياني: تاريخ وسعر العملة مقابل الدولار.</summary>
    public class ChartPoint
    {
        public DateTime Date { get; }
        public decimal Rate { get; }

        public ChartPoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }
    }
}
