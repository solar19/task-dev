# بهترین روش‌های معماری چند لایه در .NET

## پاسخ کوتاه: **Inject کردن هر سرویس به صورت جداگانه**

## چرا ServiceManager یک Anti-Pattern است؟

### مشکلات ServiceManager Pattern:

1. **نقض اصل Interface Segregation (ISP)**
   - کلاس‌ها به سرویس‌هایی که نیاز ندارند دسترسی پیدا می‌کنند
   - وابستگی‌های پنهان ایجاد می‌شود

2. **نقض اصل Dependency Inversion (DIP)**
   - وابستگی به یک کلاس متمرکز به جای وابستگی به interface‌های خاص

3. **مشکلات Testing**
   - Mock کردن ServiceManager سخت است
   - باید همه سرویس‌ها را mock کنید حتی اگر استفاده نمی‌شوند

4. **مشکلات Maintainability**
   - تغییر در ServiceManager روی همه کلاس‌ها تاثیر می‌گذارد
   - تشخیص وابستگی‌های واقعی سخت می‌شود

5. **مشکلات Performance**
   - ServiceManager باید همه سرویس‌ها را resolve کند
   - حتی اگر فقط به یک سرویس نیاز دارید

## روش صحیح: Dependency Injection برای هر سرویس

### مزایا:

✅ **SOLID Principles**: رعایت کامل اصول SOLID  
✅ **Testability**: تست کردن آسان‌تر  
✅ **Maintainability**: نگهداری و تغییرات آسان‌تر  
✅ **Performance**: فقط سرویس‌های مورد نیاز resolve می‌شوند  
✅ **Clarity**: وابستگی‌ها واضح و شفاف هستند  
✅ **Loose Coupling**: وابستگی‌های شل و قابل تغییر

## ساختار پیشنهادی برای پروژه چند لایه:

```
Project/
├── Domain/              # Entities و Domain Models
├── Application/         # Use Cases و Business Logic
│   ├── Services/        # Application Services
│   └── Interfaces/      # Service Interfaces
├── Infrastructure/      # Implementations
│   ├── Services/        # Service Implementations
│   └── Repositories/    # Data Access
└── Presentation/        # Controllers, API, Console
```

## مثال عملی:

به فایل‌های `ExampleServiceManager.cs` و `ExampleProperDI.cs` مراجعه کنید.
