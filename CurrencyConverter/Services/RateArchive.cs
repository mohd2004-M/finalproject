using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// أرشيف الأسعار الزمني. يستخدم SortedList مفتاحها التاريخ،
    /// فتبقى الأيام مرتبة تلقائياً وتتوفر عملية "آخر يوم" بسرعة.
    /// </summary>
    public class RateArchive
    {
        private readonly SortedList<DateTime, ExchangeRateDay> _days = new SortedList<DateTime, ExchangeRateDay>();

        public int Count { get { return _days.Count; } }
        public bool IsEmpty { get { return _days.Count == 0; } }
        public IList<DateTime> Dates { get { return _days.Keys; } }

        public ExchangeRateDay Latest
        {
            get { return _days.Count == 0 ? null : _days.Values[_days.Count - 1]; }
        }

        public ExchangeRateDay Get(DateTime date)
        {
            ExchangeRateDay day;
            return _days.TryGetValue(date.Date, out day) ? day : null;
        }

        /// <summary>إضافة يوم جديد، أو استبدال اليوم إذا كان التاريخ موجوداً مسبقاً.</summary>
        public void AddOrReplace(ExchangeRateDay day)
        {
            _days[day.Date] = day;
        }

        /// <summary>كل رموز العملات الموجودة في أي يوم (بدون تكرار).</summary>
        public List<string> AllCurrencyCodes()
        {
            return _days.Values
                .SelectMany(d => d.Rates.Keys)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
        }

        public ImportResult LoadFiles(IEnumerable<string> paths, IRateParser parser)
        {
            ImportResult result = new ImportResult();
            foreach (string path in paths)
            {
                try
                {
                    ExchangeRateDay day = parser.ParseFile(path);
                    AddOrReplace(day);
                    result.Loaded++;
                }
                catch (RateFileException ex)
                {
                    result.Errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }
            return result;
        }

        public ImportResult LoadFolder(string folder, IRateParser parser)
        {
            if (!Directory.Exists(folder))
            {
                ImportResult missing = new ImportResult();
                missing.Errors.Add("مجلد البيانات غير موجود: " + folder);
                return missing;
            }
            return LoadFiles(Directory.GetFiles(folder, "*.json"), parser);
        }
    }
}
