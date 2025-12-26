# راهنمای معماری چند لایه در .NET

## سوال: ServiceManager یا Inject کردن جداگانه؟

### پاسخ: **Inject کردن هر سرویس به صورت جداگانه** ✅

---

## مقایسه دو روش

### ❌ روش 1: ServiceManager (Anti-Pattern)

```csharp
// ServiceManager که همه سرویس‌ها را نگه می‌دارد
public class ServiceManager
{
    public IUserService UserService { get; }
    public IOrderService OrderService { get; }
    public IProductService ProductService { get; }
    // ... ده‌ها سرویس دیگر
}

// استفاده در کلاس
public class UserController
{
    private readonly ServiceManager _serviceManager;
    
    public UserController(ServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }
    
    public async Task<User> GetUser(int id)
    {
        return await _serviceManager.UserService.GetUserById(id);
    }
}
```

**مشکلات:**
- ❌ کلاس به سرویس‌هایی که نیاز ندارد دسترسی دارد
- ❌ تست کردن سخت است
- ❌ وابستگی‌های واقعی واضح نیستند
- ❌ همه سرویس‌ها باید resolve شوند حتی اگر استفاده نمی‌شوند
- ❌ نقض اصول SOLID

---

### ✅ روش 2: Dependency Injection صحیح

```csharp
// فقط سرویس‌های مورد نیاز را inject می‌کنیم
public class UserController
{
    private readonly IUserService _userService;
    
    public UserController(IUserService userService)
    {
        _userService = userService;
    }
    
    public async Task<User> GetUser(int id)
    {
        return await _userService.GetUserById(id);
    }
}

// اگر به چند سرویس نیاز دارید:
public class OrderController
{
    private readonly IOrderService _orderService;
    private readonly IEmailService _emailService;
    
    public OrderController(
        IOrderService orderService,
        IEmailService emailService)
    {
        _orderService = orderService;
        _emailService = emailService;
    }
}
```

**مزایا:**
- ✅ وابستگی‌ها واضح و شفاف هستند
- ✅ تست کردن آسان است
- ✅ رعایت کامل اصول SOLID
- ✅ فقط سرویس‌های مورد نیاز resolve می‌شوند
- ✅ Performance بهتر
- ✅ Maintainability بهتر

---

## ساختار پیشنهادی پروژه چند لایه

```
Project/
├── Domain/                    # لایه دامنه
│   └── Entities/              # موجودیت‌های دامنه
│
├── Application/               # لایه اپلیکیشن
│   ├── Services/              # سرویس‌های اپلیکیشن
│   ├── Interfaces/            # Interface‌های سرویس‌ها
│   └── DTOs/                  # Data Transfer Objects
│
├── Infrastructure/            # لایه زیرساخت
│   ├── Services/              # پیاده‌سازی سرویس‌ها
│   ├── Repositories/          # دسترسی به داده
│   └── ExternalServices/      # سرویس‌های خارجی
│
└── Presentation/              # لایه نمایش
    ├── Controllers/           # API Controllers
    ├── Console/               # Console App
    └── Program.cs             # Entry Point
```

---

## نحوه ثبت سرویس‌ها در .NET DI

```csharp
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        // ✅ ثبت هر سرویس به صورت جداگانه
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        
        // برای HttpClient
        builder.Services.AddHttpClient<IImageDownloadService, ImageDownloadService>();
        
        var app = builder.Build();
        app.Run();
    }
}
```

---

## مثال عملی: Refactor کد فعلی

کد فعلی شما را می‌توان به صورت زیر refactor کرد:

### قبل (Monolithic):
```csharp
class Program
{
    static async Task Main(string[] args)
    {
        // همه منطق در یک جا
        var imageUrls = ReadImageUrlsFromFile();
        var fileInfos = await DownloadImages(imageUrls);
        WriteFileInfo(fileInfos);
    }
}
```

### بعد (Layered Architecture):
```csharp
// 1. Interface‌ها
public interface IFileReaderService { ... }
public interface IImageDownloadService { ... }
public interface IFileInfoStorageService { ... }

// 2. Implementations
public class FileReaderService : IFileReaderService { ... }
public class ImageDownloadService : IImageDownloadService { ... }
public class FileInfoStorageService : IFileInfoStorageService { ... }

// 3. Orchestrator (Use Case)
public class ImageDownloadOrchestrator
{
    private readonly IFileReaderService _fileReader;
    private readonly IImageDownloadService _downloader;
    private readonly IFileInfoStorageService _storage;
    
    // فقط سرویس‌های مورد نیاز را inject می‌کنیم
    public ImageDownloadOrchestrator(
        IFileReaderService fileReader,
        IImageDownloadService downloader,
        IFileInfoStorageService storage)
    {
        _fileReader = fileReader;
        _downloader = downloader;
        _storage = storage;
    }
}

// 4. Entry Point
public class Program
{
    public static async Task Main(string[] args)
    {
        var services = new ServiceCollection();
        ConfigureServices(services);
        var provider = services.BuildServiceProvider();
        
        var orchestrator = provider.GetRequiredService<ImageDownloadOrchestrator>();
        await orchestrator.ProcessImagesAsync(...);
    }
}
```

---

## اصول SOLID

### 1. Single Responsibility Principle (SRP)
هر کلاس فقط یک مسئولیت دارد.

### 2. Open/Closed Principle (OCP)
کلاس‌ها برای توسعه باز و برای تغییر بسته هستند.

### 3. Liskov Substitution Principle (LSP)
زیرکلاس‌ها باید بتوانند جایگزین کلاس والد شوند.

### 4. Interface Segregation Principle (ISP)
**این اصل دقیقا دلیل عدم استفاده از ServiceManager است!**
- کلاس‌ها نباید به interface‌هایی که استفاده نمی‌کنند وابسته باشند
- ServiceManager همه سرویس‌ها را در اختیار می‌گذارد

### 5. Dependency Inversion Principle (DIP)
**این اصل هم دلیل استفاده از DI است!**
- وابستگی به abstraction (interface) باشد نه concrete class
- ServiceManager یک concrete class است

---

## تست‌پذیری

### با ServiceManager (سخت):
```csharp
[Fact]
public void GetUser_ShouldReturnUser()
{
    // باید همه سرویس‌ها را mock کنید!
    var mockUserService = new Mock<IUserService>();
    var mockOrderService = new Mock<IOrderService>();
    var mockProductService = new Mock<IProductService>();
    // ... ده‌ها mock دیگر
    
    var serviceManager = new ServiceManager(
        mockUserService.Object,
        mockOrderService.Object,
        // ...
    );
    
    var controller = new UserController(serviceManager);
    // ...
}
```

### با DI صحیح (آسان):
```csharp
[Fact]
public void GetUser_ShouldReturnUser()
{
    // فقط سرویس مورد نیاز را mock می‌کنید
    var mockUserService = new Mock<IUserService>();
    mockUserService.Setup(x => x.GetUserById(1))
        .ReturnsAsync(new User { Id = 1 });
    
    var controller = new UserController(mockUserService.Object);
    
    var result = await controller.GetUser(1);
    Assert.NotNull(result);
}
```

---

## خلاصه

| معیار | ServiceManager | DI صحیح |
|-------|----------------|---------|
| **SOLID** | ❌ نقض ISP و DIP | ✅ رعایت کامل |
| **Testability** | ❌ سخت | ✅ آسان |
| **Performance** | ❌ همه سرویس‌ها resolve می‌شوند | ✅ فقط سرویس‌های مورد نیاز |
| **Maintainability** | ❌ تغییرات سخت | ✅ تغییرات آسان |
| **Clarity** | ❌ وابستگی‌ها پنهان | ✅ وابستگی‌ها واضح |

---

## نتیجه‌گیری

**همیشه از Dependency Injection برای هر سرویس به صورت جداگانه استفاده کنید.**

ServiceManager یک **Anti-Pattern** است و باید از آن اجتناب کنید.

---

## فایل‌های مثال

- `Examples/ExampleServiceManager.cs` - مثال Anti-Pattern
- `Examples/ExampleProperDI.cs` - مثال صحیح
- `Examples/ExampleRegistration.cs` - نحوه ثبت سرویس‌ها
- `Examples/ExampleRefactored.cs` - مثال Refactor شده از کد فعلی
