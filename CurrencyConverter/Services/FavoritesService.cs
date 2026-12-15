using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// المفضلة: List من Tuple (من، إلى). لا يُحفظ المبلغ ولا الناتج ولا التاريخ.
    /// تُمسح عند تسجيل الخروج لأن AppState جديد يُنشأ لكل جلسة.
    /// </summary>
    public class FavoritesService : IFavoritesService
    {
        private readonly List<Tuple<string, string>> _items = new List<Tuple<string, string>>();

        public IReadOnlyList<Tuple<string, string>> Items { get { return _items; } }

        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (_items.Contains(pair)) return false; // Tuple تقارن القيم وليس المراجع
            _items.Add(pair);
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index >= 0 && index < _items.Count)
                _items.RemoveAt(index);
        }

        public void Clear()
        {
            _items.Clear();
        }
    }
}
