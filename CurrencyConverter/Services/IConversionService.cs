using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>واجهة خدمة التحويل: منطق الحساب منفصل تماماً عن أحداث الأزرار.</summary>
    public interface IConversionService
    {
        /// <summary>سعر وحدة واحدة من العملة المصدر بالعملة الهدف.</summary>
        decimal GetUnitRate(string from, string to, ExchangeRateDay day);

        /// <summary>الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر).</summary>
        decimal ConvertAmount(decimal amount, string from, string to, ExchangeRateDay day);
    }
}
