# توثيق مشروع نظام تحويل العملات (Currency Converter Application)

مساق البرمجة المرئية – نظم المعلومات الإدارية – جامعة الأقصى
التقنية: C# – Windows Forms – .NET Framework 4.8 – Visual Studio

---

## 1. فكرة المشروع
تطبيق مكتبي يعمل دون إنترنت ودون قاعدة بيانات، يقرأ أسعار الصرف اليومية من ملفات JSON (الدولار هو العملة المرجعية)، ويعرضها حسب التاريخ، ويحوّل المبالغ بين أي عملتين، ويحفظ الأزواج المفضلة مؤقتاً في الذاكرة، ويرسم تغير سعر الدولار مقابل عملة خلال فترة زمنية.

## 2. هيكل المشروع

```
CurrencyConverter/
├── Program.cs                 نقطة البداية: دخول → جلسة → خروج
├── Data/                      ملفات JSON الخمسة (تُنسخ مع البرنامج عند البناء)
├── Models/                    أصناف تمثل البيانات فقط
├── Services/                  المنطق: قراءة الملفات، الأرشيف، التحويل، المفضلة، التحليل
└── Forms/                     الواجهات (النوافذ)
```

## 3. شرح الأصناف (Classes)

### Models
| الصنف | الوظيفة |
|---|---|
| `ExchangeRateDay` | أسعار يوم واحد: التاريخ، العملة المرجعية، قاموس الرموز والأسعار (خاص ويُكشف للقراءة فقط). |
| `RateRow` | صف في جدول الأسعار (الرمز، الاسم، السعر). |
| `FavoriteRow` | صف في جدول المفضلة (من، إلى). |
| `ChartPoint` | نقطة الرسم (التاريخ، السعر). |
| `HistoryStats` | نتيجة الإحصاء (عدد الأيام، أدنى، أعلى، متوسط). |

### Services
| الصنف / الواجهة | الوظيفة |
|---|---|
| `IRateParser` (Interface) | عقد قراءة ملف الأسعار. |
| `JsonRateParser` | ينفذ `IRateParser`: يقرأ JSON ويتحقق من التاريخ والعملة المرجعية والأسعار الموجبة ووجود USD = 1. |
| `RateFileException` | استثناء مخصص لأخطاء الملفات. |
| `ImportResult` | عدد الملفات الناجحة وقائمة الأخطاء. |
| `RateArchive` | الأرشيف الزمني (SortedList): إضافة/استبدال يوم، أحدث يوم، تحميل ملفات أو مجلد. |
| `CurrencyNames` | أسماء العملات بالعربية (Dictionary). |
| `IConversionService` / `ConversionService` | حساب التحويل: `الناتج = المبلغ × (سعر الهدف ÷ سعر المصدر)`، منفصل عن أحداث الأزرار. |
| `IFavoritesService` / `FavoritesService` | المفضلة المؤقتة (List<Tuple>) مع منع التكرار. |
| `HistoryAnalyzer` | تجهيز نقاط الرسم وحساب الإحصاءات دون اختلاق قيم للأيام الناقصة. |
| `AppState` | حالة الجلسة الواحدة (أرشيف + مفضلة + خدمات)؛ يُنشأ جديد عند كل دخول فتُمسح المفضلة عند الخروج. |

### Forms
| الصنف | الوظيفة |
|---|---|
| `LoginForm` | شاشة الدخول (Admin / 123) وكلمة المرور مخفية. |
| `MainForm` | النافذة الرئيسية: قائمة جانبية يمينية قابلة للطي + Panel لعرض الشاشات الفرعية. |
| `INavigator` (Interface) | تتيح للشاشات الفرعية طلب فتح شاشة التحويل دون معرفة `MainForm`. |
| `BaseChildForm` (Abstract) | الأب لكل الشاشات الفرعية (RTL، إخفاء الإطار، Dock). |
| `HomeForm` / `RatesForm` / `ConvertForm` / `FavoritesForm` / `HistoryForm` | الشاشات الفرعية. |
| `UiHelper` | ألوان وتنسيقات وأزرار وجداول ورسائل RTL مشتركة. |

## 4. مبادئ البرمجة كائنية التوجه (OOP) وأين طُبقت

- **التغليف (Encapsulation):** القاموس داخل `ExchangeRateDay` خاص ويُكشف عبر `IReadOnlyDictionary`؛ قائمة المفضلة خاصة داخل `FavoritesService`؛ الخصائص `get` فقط.
- **التجريد (Abstraction):** الشاشات تتعامل مع `IConversionService` و`IFavoritesService` و`IRateParser` دون معرفة التفاصيل الداخلية.
- **الوراثة (Inheritance):** كل الشاشات الفرعية ترث من `BaseChildForm` التي ترث من `Form`.
- **تعدد الأشكال (Polymorphism):** `BaseChildForm.OnPageActivated()` دالة مجردة، وكل شاشة تعيد تعريفها بطريقتها، و`MainForm` تستدعيها دون معرفة نوع الشاشة.
- **الواجهات (Interfaces):** `IRateParser`، `IConversionService`، `IFavoritesService`، `INavigator`.

## 5. تراكيب البيانات المستخدمة ولماذا

| التركيب | المكان | السبب |
|---|---|---|
| `Dictionary<string, decimal>` | أسعار اليوم في `ExchangeRateDay` | بحث سريع عن سعر العملة بالرمز. |
| `SortedList<DateTime, ExchangeRateDay>` | `RateArchive` | ترتيب زمني تلقائي، وآخر عنصر هو أحدث يوم. |
| `List<Tuple<string,string>>` | `FavoritesService` | زوج (من، إلى)، و`Tuple` تقارن القيم فيسهل منع التكرار بـ `Contains`. |
| `List<RateRow>` / `BindingList<FavoriteRow>` | مصدر بيانات `DataGridView` | ربط الجداول بالبيانات. |
| `List<ChartPoint>` | الرسم البياني | نقاط مرتبة زمنياً. |
| `decimal` | كل المبالغ والأسعار | دقة حسابية في العمليات المالية (بخلاف `double`). |

## 6. معالجة الأخطاء والتحقق
- ملف JSON غير صالح، تاريخ خاطئ، عملة مرجعية غير USD، سعر غير رقمي أو غير موجب، غياب USD أو سعره ≠ 1 → `RateFileException` برسالة واضحة بدل انهيار البرنامج.
- المبلغ: فارغ / غير رقمي / سالب → رسالة وعلامة خطأ (`ErrorProvider`).
- تاريخ البداية بعد النهاية في التحليل → رسالة.
- عدم وجود بيانات في الفترة → رسالة دون اختلاق قيم.

## 7. حالات الاختبار (Test Cases)

| # | الحالة | المدخلات | النتيجة المتوقعة |
|---|---|---|---|
| 1 | دخول صحيح | Admin / 123 | تفتح الشاشة الرئيسية |
| 2 | دخول خاطئ | Admin / 1234 | رسالة خطأ، مسح كلمة المرور، لا يفتح النظام |
| 3 | إغلاق نافذة الدخول | زر الإغلاق | ينتهي البرنامج |
| 4 | تغيير التاريخ | 2026-12-01 ثم 2026-12-05 | ILS من 3.2482 إلى 3.2839 |
| 5 | عدد العملات | أي يوم | 11 عملة |
| 6 | تحويل مباشر | 100 USD → ILS (12-01) | 324.82 ILS |
| 7 | تحويل عكسي | 100 ILS → USD (12-01) | 30.79 USD |
| 8 | تحويل متقاطع | 1000 ILS → JOD (12-01) | 218.27 JOD |
| 9 | مبلغ سالب | -5 | رسالة خطأ ولا ناتج |
| 10 | مبلغ نصي | abc | رسالة خطأ ولا ناتج |
| 11 | تبديل العملات | USD/ILS ثم "تبديل" | تتبادل العملتان ويُعاد الحساب |
| 12 | منع التكرار | إضافة USD→ILS مرتين | صف واحد فقط في المفضلة |
| 13 | استخدام الزوج | نقر مزدوج على صف | تفتح شاشة التحويل بالزوج الصحيح |
| 14 | حذف من المفضلة | تحديد صف ثم "حذف المحدد" | يُحذف الصف |
| 15 | تحليل تاريخي | ILS من 12-01 إلى 12-05 | 5 نقاط، أدنى 3.2482، أعلى 3.2904 |
| 16 | فترة مقلوبة | من 12-05 إلى 12-01 | رسالة خطأ |
| 17 | تسجيل الخروج | زر تسجيل الخروج | العودة للدخول ومسح المفضلة |
| 18 | استيراد ملف تالف | ملف JSON غير صالح | رسالة بالخطأ وبقاء البيانات السابقة |

## 8. المصادر والمراجع التعليمية
> **ملاحظة للطالب:** أبقِ هنا فقط المصادر التي استعنت بها فعلاً، وأضف أي مصدر آخر استخدمته (فيديوهات، مواقع…).

- Microsoft Learn – `JavaScriptSerializer` (قراءة JSON): https://learn.microsoft.com/dotnet/api/system.web.script.serialization.javascriptserializer
- Microsoft Learn – `DataGridView` (الجداول): https://learn.microsoft.com/dotnet/api/system.windows.forms.datagridview
- Microsoft Learn – `Chart` (الرسم البياني): https://learn.microsoft.com/dotnet/api/system.windows.forms.datavisualization.charting.chart
- Microsoft Learn – `SortedList<TKey,TValue>`: https://learn.microsoft.com/dotnet/api/system.collections.generic.sortedlist-2
- Microsoft Learn – `Tuple`: https://learn.microsoft.com/dotnet/api/system.tuple
- Microsoft Learn – `Form.RightToLeftLayout` (دعم العربية): https://learn.microsoft.com/dotnet/api/system.windows.forms.form.righttoleftlayout
- دليل Git/GitHub المرفق من محاضر المساق.

## 9. أفكار جديدة يجب أن تكون قادراً على شرحها في المناقشة
1. **قراءة JSON:** `JavaScriptSerializer.Deserialize` يحول النص إلى `Dictionary<string, object>` ثم نحول كل قيمة إلى `decimal` ونتحقق منها (`JsonRateParser`).
2. **عرض Form داخل Panel:** نضبط `TopLevel = false` و`FormBorderStyle = None` و`Dock = Fill` ثم نضيفها إلى `Panel.Controls` (`BaseChildForm` و`MainForm.ShowPage`).
3. **تنسيق التاريخ في ComboBox:** `FormattingEnabled = true` و`FormatString = "yyyy-MM-dd"` مع مصدر بيانات من نوع `DateTime`.
4. **النقر المزدوج في DataGridView:** حدث `CellDoubleClick` ونتجاهل `RowIndex < 0` (رؤوس الأعمدة).
5. **الرسم البياني:** `Chart` + `Series` من نوع `Line` ونضيف النقاط بـ `Points.AddXY(date, value)`.
6. **ترتيب الإضافة مع Dock:** العنصر الأخير إضافةً يُضم أولاً، لذلك يُضاف عنصر `Fill` أولاً.
