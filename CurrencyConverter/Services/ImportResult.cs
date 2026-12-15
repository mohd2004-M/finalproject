using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>نتيجة تحميل مجموعة ملفات: عدد الناجح وقائمة الأخطاء.</summary>
    public class ImportResult
    {
        public int Loaded { get; set; }
        public List<string> Errors { get; } = new List<string>();
        public bool HasErrors { get { return Errors.Count > 0; } }
    }
}
