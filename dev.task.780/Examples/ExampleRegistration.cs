// ✅ نحوه ثبت سرویس‌ها در .NET DI Container

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace dev.task._780.Examples
{
    public class ProgramRegistration
    {
        public static void ConfigureServices(IServiceCollection services)
        {
            // ثبت هر سرویس به صورت جداگانه
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ILoggingService, LoggingService>();

            // ❌ هرگز ServiceManager را به این صورت ثبت نکنید:
            // services.AddScoped<ServiceManager>();

            // ✅ اگر واقعا نیاز به ServiceManager دارید (که معمولا ندارید):
            // می‌توانید از IServiceProvider استفاده کنید اما این هم توصیه نمی‌شود
            // بهتر است از Factory Pattern استفاده کنید
        }
    }

    // مثال Factory Pattern (اگر واقعا نیاز دارید):
    public interface IUserServiceFactory
    {
        IUserService Create();
    }

    public class UserServiceFactory : IUserServiceFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public UserServiceFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IUserService Create()
        {
            return _serviceProvider.GetRequiredService<IUserService>();
        }
    }

    // اما باز هم بهتر است مستقیما IUserService را inject کنید!
}
