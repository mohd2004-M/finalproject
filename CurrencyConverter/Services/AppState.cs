using System;
using System.IO;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// حالة الجلسة الواحدة: الأرشيف والمفضلة والخدمات.
    /// يُنشأ كائن جديد عند كل تسجيل دخول، فتُمسح المفضلة تلقائياً بعد الخروج.
    /// </summary>
    public class AppState
    {
        public RateArchive Archive { get; } = new RateArchive();
        public IFavoritesService Favorites { get; } = new FavoritesService();
        public IConversionService Converter { get; } = new ConversionService();
        public IRateParser Parser { get; } = new JsonRateParser();
        public HistoryAnalyzer Analyzer { get; } = new HistoryAnalyzer();
        public ImportResult StartupResult { get; }

        public AppState()
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            StartupResult = Archive.LoadFolder(folder, Parser);
        }
    }
}
