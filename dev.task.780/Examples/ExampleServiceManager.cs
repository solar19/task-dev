// ❌ ANTI-PATTERN: استفاده از ServiceManager
// این روش توصیه نمی‌شود

namespace dev.task._780.Examples
{
    // ServiceManager که همه سرویس‌ها را نگه می‌دارد
    public class ServiceManager
    {
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IEmailService _emailService;
        private readonly ILoggingService _loggingService;
        // ... و ده‌ها سرویس دیگر

        public ServiceManager(
            IUserService userService,
            IOrderService orderService,
            IProductService productService,
            IEmailService emailService,
            ILoggingService loggingService)
        {
            _userService = userService;
            _orderService = orderService;
            _productService = productService;
            _emailService = emailService;
            _loggingService = loggingService;
        }

        public IUserService UserService => _userService;
        public IOrderService OrderService => _orderService;
        public IProductService ProductService => _productService;
        public IEmailService EmailService => _emailService;
        public ILoggingService LoggingService => _loggingService;
    }

    // کلاسی که فقط به UserService نیاز دارد اما ServiceManager را inject می‌کند
    public class UserController
    {
        private readonly ServiceManager _serviceManager;

        public UserController(ServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        public async Task<User> GetUser(int id)
        {
            // فقط از UserService استفاده می‌کند اما به همه سرویس‌ها دسترسی دارد!
            return await _serviceManager.UserService.GetUserById(id);
        }
    }

    // مشکلات:
    // 1. UserController به سرویس‌هایی که نیاز ندارد دسترسی دارد
    // 2. تست کردن سخت است - باید همه سرویس‌ها را mock کنید
    // 3. وابستگی‌های واقعی واضح نیستند
    // 4. ServiceManager باید همه سرویس‌ها را resolve کند
}
