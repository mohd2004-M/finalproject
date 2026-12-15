using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// قراءة ملف JSON يومي والتحقق منه:
    ///  - التاريخ بصيغة yyyy-MM-dd
    ///  - العملة المرجعية USD
    ///  - الأسعار أرقام موجبة
    ///  - USD موجود وسعره 1
    /// </summary>
    public class JsonRateParser : IRateParser
    {
        private const string DateFormat = "yyyy-MM-dd";

        public ExchangeRateDay ParseFile(string path)
        {
            string content;
            try
            {
                content = File.ReadAllText(path);
            }
            catch (Exception ex)
            {
                throw new RateFileException("تعذر قراءة الملف: " + ex.Message);
            }
            return ParseText(content);
        }

        public ExchangeRateDay ParseText(string content)
        {
            Dictionary<string, object> root;
            try
            {
                root = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(content);
            }
            catch (Exception)
            {
                throw new RateFileException("صيغة JSON غير صحيحة.");
            }

            if (root == null || !root.ContainsKey("date") || !root.ContainsKey("base") || !root.ContainsKey("rates"))
                throw new RateFileException("الملف ينقصه أحد الحقول: date, base, rates.");

            // التاريخ
            DateTime date;
            string dateText = root["date"] as string;
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new RateFileException("التاريخ غير صالح (الصيغة المطلوبة yyyy-MM-dd).");

            // العملة المرجعية
            string baseCurrency = root["base"] as string;
            if (!string.Equals(baseCurrency, "USD", StringComparison.OrdinalIgnoreCase))
                throw new RateFileException("العملة المرجعية يجب أن تكون USD.");

            // الأسعار
            Dictionary<string, object> rawRates = root["rates"] as Dictionary<string, object>;
            if (rawRates == null || rawRates.Count == 0)
                throw new RateFileException("قائمة الأسعار فارغة أو غير صحيحة.");

            Dictionary<string, decimal> rates = new Dictionary<string, decimal>();
            foreach (KeyValuePair<string, object> pair in rawRates)
            {
                decimal value;
                try
                {
                    value = Convert.ToDecimal(pair.Value, CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    throw new RateFileException("سعر غير رقمي للعملة " + pair.Key + ".");
                }
                if (value <= 0m)
                    throw new RateFileException("السعر يجب أن يكون موجباً للعملة " + pair.Key + ".");

                rates[pair.Key.Trim().ToUpperInvariant()] = value;
            }

            decimal usd;
            if (!rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new RateFileException("يجب أن يتوفر الدولار USD بسعر 1.");

            return new ExchangeRateDay(date, "USD", rates);
        }
    }
}
