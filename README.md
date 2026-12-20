# Currency Converter Application (Windows Forms - C#)

## نظرة عامة على المشروع
تطبيق سطح مكتب مبني بلغة C# وإطار Windows Forms لتحويل العملات، يتيح للمستخدم:
- استعراض أسعار العملات حسب التاريخ من ملفات JSON.
- تحويل المبالغ المالية بدقة باستخدام `decimal` مع دعم النقطة والفاصلة العشرية.
- إدارة أزواج العملات المفضلة وعرضها في جدول (`dgvFavorites`) مع دعم اختيار الزوج واستخدامه في التحويل.
- عرض التحليل التاريخي للعملات مقابل الدولار مع رسم بياني وحساب الإحصاءات (عدد الأيام، الأدنى، الأعلى، المتوسط).
****
## الأصناف وتراكيب البيانات المستخدمة
- **`Form2`**: الواجهة الرئيسية للتطبيق؛ تدير التنقل بين اللوحات (`pnlMain`, `pnlRates`, `pnlConvert`, `pnlFavorites`, `pnlHistory`) عبر `ShowPanel` مع مراعاة `RightToLeft` ومعالجة أحداث الواجهة.
- **`DailyRatesData`**: نموذج بيانات يمثل بنية ملف JSON اليومي (التاريخ وقاموس الأسعار).
- **`HistoryPoint`**: نموذج بيانات يمثل نقطة زمنية (التاريخ وسعر الصرف) للرسم البياني والإحصاءات.
- **`Dictionary<string, decimal>`**: قراءة أسعار العملات والوصول السريع إليها حسب رمز العملة.
- **`List<Tuple<string, string>>`**: تخزين أزواج العملات المفضلة (`من عملة` → `إلى عملة`).
- **`SortedList<string, decimal>`**: ترتيب أسعار العملات أبجدياً حسب رمز العملة عند العرض.
- **`decimal`**: استخدامه في الحسابات المالية والتحويل لتجنب أخطاء التقريب في `double`.
****
## المصادر والمراجع التعليمية
- **Microsoft Learn – Windows Forms:** توثيق أدوات الواجهة (`Panel`, `DataGridView`, `ComboBox`, `RightToLeft`).  
  https://learn.microsoft.com/en-us/dotnet/desktop/winforms/
- **Microsoft Learn – `JavaScriptSerializer`:** توثيق تحويل JSON إلى كائنات C# (فئة موروثة في .NET Framework).  
  https://learn.microsoft.com/en-us/dotnet/api/system.web.script.serialization.javascriptserializer
- **Microsoft Learn – `decimal.TryParse`:** التحقق من القيم الرقمية مع `CultureInfo` و`NumberStyles`.  
  https://learn.microsoft.com/en-us/dotnet/api/system.decimal.tryparse
- **Microsoft Learn – `SortedList<TKey, TValue>`:** توثيق التراكيب المرتبة تلقائياً حسب المفتاح.  
  https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sortedlist-2
- **Git و GitHub:** الدليل التوضيحي وفيديو الشرح المرفقان في وثيقة المساق لرفع مشاريع Visual Studio.
****
## حالات الاختبار (Test Cases)

| الحالة | الإدخال | النتيجة المتوقعة | النتيجة الفعلية |
| :--- | :--- | :--- | :--- |
| تحويل مبلغ صحيح | `100` أو `12.5` أو `12,5` من `USD` إلى `ILS` | حساب النتيجة بدقة دون رفض بسبب اللغة | مطابقة للمتوقع |
| إدخال غير صالح | `-50` أو `abc` | عرض رسالة تنبيه وتفريغ حقل النتيجة | مطابقة للمتوقع |
| المفضلة واستخدام الزوج | اختيار زوج من `dgvFavorites` واستخدامه | فتح `pnlConvert` وتعبئة العملتين تلقائياً | مطابقة للمتوقع |
| التحليل التاريخي | اختيار عملة ونطاق تاريخي ثم «عرض الرسم» | رسم النقاط وعرض عدد الأيام، الأدنى، الأعلى، والمتوسط | مطابقة للمتوقع |
| ملف JSON تالف | ملف غير صالح ضمن مجلد `Data` | تجاهل الملف التالف وعرض تنبيه واحد إذا فشلت كل الملفات | مطابقة للمتوقع |

