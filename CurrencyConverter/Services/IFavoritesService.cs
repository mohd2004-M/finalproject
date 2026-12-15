using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>واجهة المفضلة المؤقتة (في الذاكرة فقط).</summary>
    public interface IFavoritesService
    {
        IReadOnlyList<Tuple<string, string>> Items { get; }

        /// <summary>يضيف الزوج؛ يعيد false إذا كان موجوداً مسبقاً.</summary>
        bool Add(string from, string to);

        void RemoveAt(int index);
        void Clear();
    }
}
