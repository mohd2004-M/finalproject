using System;

namespace CurrencyConverter.Services
{
    /// <summary>استثناء مخصص يُرمى عند فشل قراءة أو التحقق من ملف الأسعار.</summary>
    public class RateFileException : Exception
    {
        public RateFileException(string message) : base(message)
        {
        }
    }
}
