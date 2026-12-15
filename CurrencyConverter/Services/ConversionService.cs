using System;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public class ConversionService : IConversionService
    {
        public decimal GetUnitRate(string from, string to, ExchangeRateDay day)
        {
            if (day == null) throw new ArgumentNullException("day");

            decimal rateFrom, rateTo;
            if (!day.TryGetRate(from, out rateFrom))
                throw new ArgumentException("العملة غير متوفرة: " + from);
            if (!day.TryGetRate(to, out rateTo))
                throw new ArgumentException("العملة غير متوفرة: " + to);

            return rateTo / rateFrom;
        }

        public decimal ConvertAmount(decimal amount, string from, string to, ExchangeRateDay day)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException("amount", "المبلغ يجب ألا يكون سالباً.");

            return amount * GetUnitRate(from, to, day);
        }
    }
}
