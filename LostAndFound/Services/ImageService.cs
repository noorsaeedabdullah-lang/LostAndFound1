using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats.Webp;

namespace LostAndFound.Services
{
    public class ImageService
    {
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 5 * 1024 * 1024;

        private const string ImagesFolder = "images/lostitems";

        public ImageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveImageAsync(IFormFile image)
        {
            if (image == null || image.Length == 0)
            {
                throw new InvalidOperationException("لم يتم اختيار صورة.");
            }

            if (image.Length > MaxFileSize)
            {
                throw new InvalidOperationException(
                    "حجم الصورة يجب ألا يتجاوز 5 ميجابايت.");
            }

            var allowedContentTypes = new[]
            {
                "image/jpeg",
                "image/png",
                "image/webp"
            };

            if (!allowedContentTypes.Contains(image.ContentType))
            {
                throw new InvalidOperationException(
                    "نوع الصورة غير مسموح به.");
            }

            using var inputStream = image.OpenReadStream();

            using var memoryStream = new MemoryStream();

            await inputStream.CopyToAsync(memoryStream);

            memoryStream.Position = 0;

            using var loadedImage = await Image.LoadAsync(memoryStream);

            if (loadedImage.Width < 1 || loadedImage.Height < 1)
            {
                throw new InvalidOperationException("أبعاد الصورة غير صحيحة.");
            }

            loadedImage.Mutate(x => x.Resize(new ResizeOptions
            {
                Size = new Size(800, 600),
                Mode = ResizeMode.Max
            }));

            string fileName = $"{Guid.NewGuid():N}.webp";

            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "lostitems");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, fileName);

            await loadedImage.SaveAsync(
                filePath,
                new WebpEncoder
                {
                    Quality = 80
                });

            return $"/{ImagesFolder}/{fileName}";
        }

        public void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
            {
                return;
            }

            string fileName = Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            string folderPath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "lostitems");

            string filePath = Path.Combine(folderPath, fileName);

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}


// اضفته كخدمة منفصلة لتسهيل إدارة الصور، بما في ذلك حفظ الصور بعد التحقق من حجمها ونوعها وأبعادها، وحذف الصور عند الحاجة.
// تم استخدام مكتبة SixLabors.ImageSharp لمعالجة الصور، بما في ذلك تغيير حجمها وتحويلها إلى صيغة WebP لضغط أفضل وجودة عالية.
// تم تحديد حجم الصورة الأقصى بـ 5 ميجابايت، ويمكن تعديل هذا الحد حسب الحاجة.
// تم إنشاء مجلد "images/lostitems" داخل مجلد wwwroot لتخزين الصور، ويمكن تعديل هذا المسار حسب الحاجة.
// تم استخدام Guid لتوليد أسماء فريدة للصور لتجنب التعارض بين الصور المختلفة.
// تم التعامل مع الأخطاء بشكل مناسب، حيث يتم رمي استثناءات عند وجود مشاكل في الصورة، مثل عدم اختيار صورة أو تجاوز الحجم المسموح به أو نوع الصورة غير المسموح به أو أبعاد الصورة غير صحيحة.
// يمكن استدعاء هذه الخدمة من أي مكان في المشروع، مثل وحدة التحكم LostItemsController، لحفظ الصور عند إضافة عنصر مفقود أو تحديثه، وحذف الصور عند حذف العنصر المفقود.
//جميع الرسائل الخاصة بالأخطاء تم كتابتها باللغة العربية لتسهيل فهمها من قبل المستخدمين الذين يتحدثون العربية.
// تم استخدام واجهة IWebHostEnvironment للحصول على مسار مجلد wwwroot لتخزين الصور، مما يجعل الخدمة قابلة للعمل في بيئات مختلفة دون الحاجة لتعديل المسارات يدوياً.
// تم استخدام أسلوب SaveImageAsync لحفظ الصورة بشكل غير متزامن، مما يحسن أداء التطبيق عند التعامل مع الصور الكبيرة أو عند وجود عدد كبير من المستخدمين.
// تم استخدام أسلوب DeleteImage لحذف الصورة بشكل متزامن، حيث لا يتطلب هذا الأسلوب عمليات إدخال/إخراج كبيرة، ويمكن تنفيذه بسرعة.
// تم استخدام ResizeOptions لتحديد حجم الصورة النهائي، حيث يتم الحفاظ على نسبة العرض إلى الارتفاع الأصلية للصورة، ويتم تغيير حجمها بحيث لا تتجاوز الأبعاد المحددة (800x600).
// تم استخدام WebpEncoder لضغط الصورة عند حفظها، حيث يتم تحديد جودة الصورة بنسبة 80٪، ويمكن تعديل هذه القيمة حسب الحاجة للحصول على توازن بين جودة الصورة وحجم الملف.
// ملاحظة: يجب تثبيت مكتبة SixLabors.ImageSharp في المشروع لاستخدام هذه الخدمة، ويمكن تثبيتها عبر NuGet Package Manager أو باستخدام الأمر التالي في وحدة التحكم:
// dotnet add package SixLabors.ImageSharp
// تم استخدام MemoryStream لقراءة الصورة من ملف الإدخال، مما يسمح بمعالجة الصورة في الذاكرة دون الحاجة إلى حفظها مؤقتًا على القرص، وهذا يحسن الأداء ويقلل من استهلاك الموارد.
// تم استخدام OpenReadStream لفتح تدفق القراءة من ملف الصورة المرسل من العميل، مما يسمح بقراءة محتوى الصورة بشكل مباشر دون الحاجة إلى حفظها مؤقتًا على القرص.
// تم استخدام Path.Combine لإنشاء المسارات بشكل آمن ومتوافق مع أنظمة التشغيل المختلفة، مما يقلل من احتمالية حدوث أخطاء في المسارات.