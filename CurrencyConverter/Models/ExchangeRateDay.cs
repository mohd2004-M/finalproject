using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>
    /// يمثل أسعار الصرف ليوم واحد (محتوى ملف JSON واحد).
    /// التغليف: القاموس الداخلي خاص، ويُكشف للقراءة فقط.
    /// </summary>
    public class ExchangeRateDay
    {
        private readonly Dictionary<string, decimal> _rates;

        public DateTime Date { get; }
        public string BaseCurrency { get; }
        public IReadOnlyDictionary<string, decimal> Rates { get { return _rates; } }
        public int Count { get { return _rates.Count; } }

        public ExchangeRateDay(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (rates == null) throw new ArgumentNullException("rates");
            Date = date.Date;
            BaseCurrency = baseCurrency;
            _rates = new Dictionary<string, decimal>(rates);
        }

        public bool TryGetRate(string code, out decimal rate)
        {
            rate = 0m;
            return code != null && _rates.TryGetValue(code, out rate);
        }
    }
}
