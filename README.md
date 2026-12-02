# MiniShop — Bootcamp Edition

یک فروشگاه کنسولی با C# و .NET 8 برای آموزش OOP، Generic، Lambda، Interface، DI و مقدمات معماری دسترسی به داده‌ها. این نسخه از نو طراحی شده و وابستگی NuGet خارجی ندارد؛ JSON با System.Text.Json خوانده و نوشته می‌شود.

## اجرا

فایل `MiniShop.sln` را در Visual Studio 2022 با SDK .NET 8 باز کنید و Run بزنید؛ یا در پوشه پروژه:

```bash
dotnet build
dotnet run
```

حساب‌های آزمایشی (همگی رمز `1234`): `admin` (مدیر)، `ali` و `sara` (مشتری).

در `Program.cs` مقدار `useFileStorage` را تغییر دهید:

- `true`: اطلاعات در `AppData` داخل پوشه کاری برنامه باقی می‌ماند. فایل‌های اولیه فقط در اولین اجرا ایجاد می‌شوند.
- `false`: اطلاعات فقط در حافظه است؛ با خروج از برنامه از بین می‌رود.

**نکته:** ساختار داده‌ها با نسخه قدیمی متفاوت است (دسته‌بندی، سفارش چندمحصولی و decimal). فایل‌های قدیمی را مستقیماً به AppData کپی نکنید؛ مهاجرت داده جزو این تمرین نیست. برای شروع مجدد داده‌های آزمایشی، در صورت نیاز پوشه AppData این نسخه را پس از گرفتن نسخه پشتیبان حذف کنید.

## ساختار و مسئولیت‌ها

```text
Common/                      Result<T>
Domain/                      Entities, Enums, IEntity, Models
Storage/                     IStorage<T>, JSON, Memory, ProductFileStorage
Repository/                  IRepository<T>, Repository<T>, specific repositories
Services/                    Business rules and service interfaces
Presentation/                ConsoleInput and ShopConsole
Data/                        SeedData
Program.cs                   Composition Root
```

مسیر اجرای یک عملیات:

```text
ShopConsole -> IOrderService -> OrderService
            -> IOrderRepository / IProductRepository
            -> OrderRepository / ProductRepository
            -> Repository<T> -> IStorage<T> -> File or Memory
```

فلش‌ها مسیر فراخوانی در زمان اجرا را نشان می‌دهند، نه اینکه همه کلاس‌ها در سطح کد به پیاده‌سازی‌های بعدی وابسته‌اند. Service فقط قرارداد Repository را می‌شناسد؛ Repository<T> فقط قرارداد Storage را می‌شناسد؛ Program کلاس‌های واقعی را انتخاب می‌کند.

### مدل دامنه

- `User`: نقش، نام کاربری، رمز آزمایشی و رفتار تغییر رمز.
- `Category`: گروه‌بندی محصول‌ها. Product با CategoryId مرتبط است.
- `Product`: کلاس abstract؛ `PhysicalProduct` موجودی و هزینه ارسال دارد و `DigitalProduct` تخفیف دارد. متد `GetFinalPrice()` برای هر نوع متفاوت است (Polymorphism).
- `Order`: سفارش کاربر شامل چند `OrderItem`، تاریخ، وضعیت و مبلغ کل.
- `OrderItem`: نام و قیمت محصول در زمان خرید (Snapshot)، تعداد و مبلغ ردیف. بخشی از Order است و Repository مستقل ندارد.
- `CartItem`: یک درخواست موقت خرید؛ شناسه کالا و تعداد. سبد در UI نگهداری می‌شود و در فایل ذخیره نمی‌شود.
- `SalesSummary`: مدل خروجی گزارش، نه یک Entity ذخیره‌شونده.

## مسیر تدریس Generics

### ۱. Generic Class: Result<T>

اگر برای ثبت‌نام `User?`، برای خرید `Order?`، برای تغییر وضعیت `bool` و برای گزارش `decimal` برگردانیم، UI برای هر متد منطق متفاوتی برای بررسی موفقیت خواهد داشت و دلیل شکست به‌درستی منتقل نمی‌شود.

```csharp
public class Result<T>
{
    public bool IsSuccess { get; }
    public string? Message { get; }
    public T? Data { get; }

    private Result(bool isSuccess, string? message, T? data)
    {
        IsSuccess = isSuccess;
        Message = message;
        Data = data;
    }

    public static Result<T> Success(T? data = default, string? message = null)
    {
        return new Result<T>(true, message, data);
    }

    public static Result<T> Failure(string message, T? data = default)
    {
        return new Result<T>(false, message, data);
    }
}
```

`T` هنگام استفاده مشخص می‌شود. `Result<User>` داده User دارد و `Result<List<Order>>` داده لیست سفارش. یک Constructor خصوصی داریم و از بیرون فقط با متدهای استاتیک `Success` و `Failure` نمونه می‌سازیم. `Success` می‌تواند داده و پیام بگیرد؛ `Failure` پیام الزامی و داده اختیاری دارد. به‌طور معمول در شکست فقط پیام ارسال می‌شود. این روش ساخت Result را صریح و یکدست می‌کند. خواننده اول `IsSuccess` را بررسی می‌کند. `default` برای نوع مرجع null و برای نوع مقداری مثل int مقدار صفر است؛ بنابراین Data به‌تنهایی معیار موفقیت نیست. در همین فروشگاه داده‌های Result از نوع مرجع هستند. Result خطاهای قابل پیش‌بینی کسب‌وکار را منتقل می‌کند و جای Exception را نمی‌گیرد.

نمونه استفاده در سرویس:

```csharp
public Result<User> Login(string username, string password)
{
    User? user = _users.FindByUsername(username.Trim());
    if (user == null || !user.CheckPassword(password))
        return Result<User>.Failure("Invalid username or password.");

    return Result<User>.Success(user, "Login successful.");
}
```

### ۲. Generic Interface: IStorage<T>

```csharp
public interface IStorage<T>
{
    List<T> Load();
    void Save(List<T> items);
}
```

برای User، Category و Order یک FileStorage مشترک داریم. اگر Generic نبود باید عملیات خواندن و نوشتن را چند بار تکرار می‌کردیم. MemoryStorage نیز همان قرارداد را اجرا می‌کند. هر دو constructor overload دارند؛ با داده اولیه و بدون داده اولیه.

محصول abstract است، پس `ProductFileStorage` دو Storage برای کلاس‌های concrete دریافت می‌کند و لیست محصولات را ترکیب یا جدا می‌کند. این کلاس برای دو نوع فعلی طراحی شده؛ برای نوع جدید باید این کلاس نیز توسعه پیدا کند. Repository از این جزئیات خبر ندارد.

### ۳. Generic Constraint و Generic Repository

```csharp
public interface IEntity
{
    int Id { get; }
}

public interface IRepository<T> where T : class, IEntity
{
    List<T> GetAll();
    T? FindById(int id);
    bool Add(T entity);
    bool Update(T entity);
    int GetNextId();
}
```

اگر `T` هر نوعی باشد، کامپایلر نمی‌داند Id دارد. محدودیت `where T : class, IEntity` می‌گوید T یک نوع مرجع است و قرارداد Id را پیاده کرده؛ بنابراین می‌توان `item.Id` نوشت و در صورت پیدا نشدن null برگرداند.

`Repository<T>` کلاس abstract مشترک برای پیاده‌سازی عملیات روی لیست است. Repositoryهای تخصصی از آن ارث می‌برند و Queryهای مخصوص خودشان را دارند. مثلاً `UserRepository.FindByUsername` و `OrderRepository.GetByUserId`. `IUserRepository` قرارداد مشترک را نیز با ارث‌بری از `IRepository<User>` دریافت می‌کند. این الگو صرفاً برای جلوگیری از تکرار عملیات مشترک در این پروژه است؛ Generic Repository قانون اجباری معماری نیست.

### ۴. Generic Method

در `ShopConsole` یک متد نمایش عمومی داریم:

```csharp
private bool ShowResult<T>(Result<T> result)
{
    Console.WriteLine((result.IsSuccess ? "[OK] " : "[FAILED] ") + result.Message);
    return result.IsSuccess;
}
```

کامپایلر نوع T را از آرگومان تشخیص می‌دهد؛ لازم نیست برای User و Product و Order سه متد جداگانه بنویسیم.

## Lambda قبل از LINQ

پروژه از LINQ استفاده نمی‌کند. متدهای زیر عضو List<T> هستند:

| متد | رفتار |
|---|---|
| Find | اولین عضو مطابق شرط یا null برای کلاس‌ها |
| FindAll | لیست تمام اعضای مطابق شرط؛ اگر هیچ موردی نبود لیست خالی |
| FindIndex | اندیس اولین عضو مطابق شرط یا -1 |
| Exists | آیا حداقل یک عضو مطابق شرط هست؟ true/false |

مثال واقعی:

```csharp
return Items.Find(item => item.Id == id);
```

`item` ورودی است. عبارت بعد از `=>` یک شرط است که true/false تولید می‌کند. List متد را روی عناصر اجرا می‌کند. نوع ورودی از List<T> مشخص است. برای آموزش بعدی می‌توان امضای `Predicate<T>` را معرفی کرد؛ این یک Delegate برای شرط است. برخلاف LINQ، این متدها روی خود List اجرا می‌شوند و SQL تولید نمی‌کنند.

تمرین: جستجوی نام کاربر با foreach بنویسید، سپس با Find؛ دریافت سفارش‌های کاربر را با foreach و سپس FindAll بازنویسی کنید. در نهایت بررسی کنید چرا متد FindById در Repository<T> قابل استفاده برای همه Entityهاست.

## Service و Domain

Service اعتبارسنجی ورودی و دسترسی، ترتیب عملیات و فراخوانی Repositoryها را مدیریت می‌کند. Domain رفتار مربوط به خود شیء را دارد؛ مثلاً کاهش موجودی و قیمت نهایی. Repository قانون ثبت سفارش یا تخفیف را تعیین نمی‌کند و Storage از سفارش خبر ندارد.

در Checkout ابتدا همه ردیف‌های سبد بررسی می‌شوند؛ اگر محصول ناموجود یا غیرفعال باشد، تعداد نامعتبر باشد یا موجودی کافی نباشد، قبل از کاهش موجودی شکست برمی‌گردد. در مرحله دوم موجودی محصول فیزیکی کاهش می‌یابد و سفارش ذخیره می‌شود. برای لغو فقط صاحب سفارش یا مدیر مجاز است و موجودی فیزیکی یک بار برمی‌گردد. مبلغ سفارش قدیمی با تغییر قیمت محصول تغییر نمی‌کند. قیمت‌ها decimal هستند و هزینه ارسال محصول فیزیکی به ازای هر واحد حساب می‌شود. سقف نمونه قیمت/ارسال یک تریلیون است تا مقادیر عددی غیرمعقول وارد تمرین نشوند.

## بعد از تدریس EF Core چه اتفاقی می‌افتد؟

```text
Now:    OrderService -> IOrderRepository -> OrderRepository -> IStorage<Order>
Later:  OrderService -> IOrderRepository -> EfOrderRepository -> DbContext -> SQL Server
```

در این مرحله لازم نیست EF را پشت `IStorage<T>.Load/Save` قرار دهیم؛ خواندن کل جدول برای هر عملیات اشتباه است. پیاده‌سازی EF قرارداد Repository تخصصی را مستقیماً اجرا می‌کند، نه لزوماً کلاس پایه Repository<T> که برای لیست طراحی شده است. پس از آموزش LINQ می‌توان `GetByUserId` را از `FindAll` به `Where(...).ToList()` تغییر داد و Query را در دیتابیس اجرا کرد. قراردادهای فعلی نقطه شروع‌اند؛ تولید Id با Max+1، نگاشت وراثت و OrderItem، Queryهای گزارش و تراکنش هنگام ورود به EF باید بازبینی شوند.

## سناریوی دستی برای کلاس

1. ورود با `admin/1234` و نمایش دسته‌ها و محصولات. دسته جدید بسازید، محصولی به آن اضافه کنید، قیمت را تغییر دهید و موجودی را افزایش دهید.
2. ورود با `ali/1234`. جستجوی Keyboard با دسته 1. یک سبد شامل 2 Keyboard و 1 C# Course ایجاد کنید. با داده اولیه، مبلغ 2,240,000 و موجودی Keyboard از 4 به 2 می‌رسد.
3. سفارش با تعداد 99 از Mouse را همراه یک کالای دیگر امتحان کنید. باید شکست بخورد و موجودی هیچ محصولی کم نشود.
4. مدیر قیمت Keyboard را تغییر دهد. مبلغ سفارش قبلی ثابت می‌ماند. با sara وارد شوید و لغو سفارش ali را امتحان کنید؛ مجاز نیست.
5. با ali سفارش را لغو کنید. موجودی به 4 بازمی‌گردد و لغو دوم رد می‌شود. گزارش فروش سفارش لغوشده را حساب نمی‌کند.
6. محصول را غیرفعال کنید. مشتری نباید آن را در نتایج ببیند، مدیر باید ببیند. رمز ali را تغییر دهید؛ از برنامه خارج و دوباره اجرا کنید. در حالت File داده‌ها باید حفظ شوند.
7. در حالت Memory همان سناریو را تکرار کنید و ببینید بدون تغییر Repository یا Service فقط wiring در Program عوض می‌شود.

## محدودیت‌های عمدی نسخه آموزشی

- هیچ try/catch، LINQ، EF، async/await، DI Container یا Unit of Work اضافه نشده است. `TryParse` فقط ورودی نامعتبر عددی را مدیریت می‌کند.
- این برنامه تک‌پردازشی و تک‌کاربره در هر لحظه است. کپی لیست shallow است و Entityهای داخل آن Reference مشترک دارند؛ نباید از UI مستقیماً تغییر کنند.
- ذخیره محصول و سفارش در چند فایل تراکنش اتمیک نیست. در صورت قطع برنامه یا خطای I/O امکان داده ناسازگار وجود دارد؛ Result این خطاهای فنی را مدیریت نمی‌کند. فایل JSON خراب نیز به خطای زمان اجرا منجر می‌شود. موضوع جلسه Exception و دیتابیس است.
- رمزها به شکل plain text و برای تمرین محلی ذخیره می‌شوند؛ رمز واقعی استفاده نکنید. در محیط عملی Hash امن و کنترل دسترسی سمت سرور ضروری است. این برنامه برای محیط عملیاتی طراحی نشده.
- شناسه Max+1 برای اجرای همزمان چند کاربر مناسب نیست. فایل‌های JSON کوچک در شروع برنامه Load می‌شوند. تغییرات خارجی فایل حین اجرا بازخوانی نمی‌شوند.
- سورس این نسخه بازبینی استاتیک شده ولی در محیط تولید فایل، SDK دات‌نت در دسترس نبوده است؛ Build و اجرای سناریوهای دستی باید روی سیستم منتور انجام شوند.
