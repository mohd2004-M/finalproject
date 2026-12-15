using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>تجهيز نقاط الرسم البياني وحساب الإحصاءات. لا يخترع قيماً للأيام الناقصة.</summary>
    public class HistoryAnalyzer
    {
        public List<ChartPoint> BuildPoints(RateArchive archive, DateTime from, DateTime to, string code)
        {
            List<ChartPoint> points = new List<ChartPoint>();
            foreach (DateTime date in archive.Dates) // مرتبة زمنياً أصلاً (SortedList)
            {
                if (date < from.Date || date > to.Date) continue;

                decimal rate;
                if (archive.Get(date).TryGetRate(code, out rate))
                    points.Add(new ChartPoint(date, rate));
            }
            return points;
        }

        /// <summary>يعيد null إذا لم توجد بيانات.</summary>
        public HistoryStats Analyze(List<ChartPoint> points)
        {
            if (points == null || points.Count == 0) return null;

            return new HistoryStats(
                points.Count,
                points.Min(p => p.Rate),
                points.Max(p => p.Rate),
                points.Average(p => p.Rate));
        }
    }
}
