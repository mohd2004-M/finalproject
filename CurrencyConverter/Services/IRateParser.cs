using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// واجهة (Interface) لقراءة ملف أسعار وتحويله إلى كائن.
    /// يمكن لاحقاً إضافة صنف آخر (مثل XmlRateParser) دون تغيير بقية النظام.
    /// </summary>
    public interface IRateParser
    {
        ExchangeRateDay ParseFile(string path);
        ExchangeRateDay ParseText(string content);
    }
}
