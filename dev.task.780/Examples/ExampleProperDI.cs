// ✅ BEST PRACTICE: Inject کردن هر سرویس به صورت جداگانه

namespace dev.task._780.Examples
{
    // تعریف Interface‌ها
    public interface IUserService
    {
        Task<User> GetUserById(int id);
    }

    public interface IOrderService
    {
        Task<Order> GetOrderById(int id);
    }

    public interface IEmailService
    {
        Task SendEmail(string to, string subject, string body);
    }

    // کلاسی که فقط به UserService نیاز دارد
    public class UserController
    {
        private readonly IUserService _userService;

        // فقط سرویسی که نیاز دارد را inject می‌کند
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<User> GetUser(int id)
        {
            return await _userService.GetUserById(id);
        }
    }

    // کلاسی که به چند سرویس نیاز دارد
    public class OrderController
    {
        private readonly IOrderService _orderService;
        private readonly IEmailService _emailService;

        // فقط سرویس‌های مورد نیاز را inject می‌کند
        public OrderController(
            IOrderService orderService,
            IEmailService emailService)
        {
            _orderService = orderService;
            _emailService = emailService;
        }

        public async Task<Order> CreateOrder(OrderRequest request)
        {
            var order = await _orderService.CreateOrder(request);
            await _emailService.SendEmail(
                request.UserEmail,
                "Order Created",
                $"Your order {order.Id} has been created.");
            return order;
        }
    }

    // مزایا:
    // ✅ وابستگی‌ها واضح و شفاف هستند
    // ✅ تست کردن آسان است - فقط سرویس‌های مورد نیاز را mock کنید
    // ✅ رعایت اصل Interface Segregation
    // ✅ فقط سرویس‌های مورد نیاز resolve می‌شوند
    // ✅ تغییر در یک سرویس روی کلاس‌های دیگر تاثیر نمی‌گذارد
}
