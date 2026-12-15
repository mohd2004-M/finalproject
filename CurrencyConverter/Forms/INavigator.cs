namespace CurrencyConverter.Forms
{
    /// <summary>
    /// واجهة تتيح للنوافذ الفرعية طلب التنقل دون معرفة صنف MainForm
    /// (تقليل الاعتماد بين الأصناف).
    /// </summary>
    public interface INavigator
    {
        /// <summary>فتح شاشة التحويل، ويمكن تحديد العملتين مسبقاً (من المفضلة).</summary>
        void ShowConvert(string from, string to);
    }
}
