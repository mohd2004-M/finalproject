namespace CurrencyConverter.Models
{
    /// <summary>صف في جدول أسعار العملات (الرمز، العملة، لكل دولار).</summary>
    public class RateRow
    {
        public string Code { get; }
        public string Name { get; }
        public decimal Rate { get; }

        public RateRow(string code, string name, decimal rate)
        {
            Code = code;
            Name = name;
            Rate = rate;
        }
    }
}
