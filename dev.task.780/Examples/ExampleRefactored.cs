// ✅ مثال Refactor شده از کد فعلی با معماری چند لایه صحیح

using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace dev.task._780.Examples
{
    // Layer 1: Domain Layer - Entities
    public class FileInfo
    {
        public string URL { get; set; } = "";
        public string LocalName { get; set; } = "";
        public string FileExtension { get; set; } = "";
        public long? FileSize { get; set; }
        public DateTime DownloadDate { get; set; }
    }

    // Layer 2: Application Layer - Interfaces
    public interface IFileReaderService
    {
        Task<IEnumerable<string>> ReadImageUrlsAsync(string filePath);
    }

    public interface IImageDownloadService
    {
        Task<FileInfo> DownloadImageAsync(string url, string savePath);
    }

    public interface IFileInfoStorageService
    {
        Task SaveFileInfosAsync(IEnumerable<FileInfo> fileInfos, string filePath);
    }

    // Layer 3: Infrastructure Layer - Implementations
    public class FileReaderService : IFileReaderService
    {
        public async Task<IEnumerable<string>> ReadImageUrlsAsync(string filePath)
        {
            var lines = await File.ReadAllLinesAsync(filePath);
            return lines.Where(l => !string.IsNullOrWhiteSpace(l));
        }
    }

    public class ImageDownloadService : IImageDownloadService
    {
        private readonly HttpClient _httpClient;

        public ImageDownloadService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<FileInfo> DownloadImageAsync(string url, string savePath)
        {
            var fileName = Path.GetFileName(url);
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var filePath = Path.Combine(savePath, fileName);
            using var fileStream = new FileStream(filePath, FileMode.Create);
            await response.Content.CopyToAsync(fileStream);

            return new FileInfo
            {
                LocalName = Path.GetFileNameWithoutExtension(url),
                URL = url,
                FileSize = response.Content.Headers.ContentLength,
                FileExtension = response.Content.Headers.ContentType?.ToString() ?? "",
                DownloadDate = DateTime.UtcNow
            };
        }
    }

    public class FileInfoStorageService : IFileInfoStorageService
    {
        public async Task SaveFileInfosAsync(IEnumerable<FileInfo> fileInfos, string filePath)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(fileInfos, options);
            await File.WriteAllTextAsync(filePath, json);
        }
    }

    // Layer 4: Application Layer - Use Case/Orchestration
    public interface IImageDownloadOrchestrator
    {
        Task ProcessImagesAsync(string sourceFile, string outputFolder, string outputJson);
    }

    public class ImageDownloadOrchestrator : IImageDownloadOrchestrator
    {
        private readonly IFileReaderService _fileReaderService;
        private readonly IImageDownloadService _imageDownloadService;
        private readonly IFileInfoStorageService _fileInfoStorageService;

        // ✅ فقط سرویس‌های مورد نیاز را inject می‌کنیم
        public ImageDownloadOrchestrator(
            IFileReaderService fileReaderService,
            IImageDownloadService imageDownloadService,
            IFileInfoStorageService fileInfoStorageService)
        {
            _fileReaderService = fileReaderService;
            _imageDownloadService = imageDownloadService;
            _fileInfoStorageService = fileInfoStorageService;
        }

        public async Task ProcessImagesAsync(string sourceFile, string outputFolder, string outputJson)
        {
            // ایجاد پوشه اگر وجود نداشته باشد
            if (!Directory.Exists(outputFolder))
            {
                Directory.CreateDirectory(outputFolder);
            }

            // خواندن URL‌ها
            var imageUrls = await _fileReaderService.ReadImageUrlsAsync(sourceFile);

            // دانلود تصاویر
            var fileInfos = new List<FileInfo>();
            foreach (var url in imageUrls)
            {
                var fileInfo = await _imageDownloadService.DownloadImageAsync(url, outputFolder);
                fileInfos.Add(fileInfo);
            }

            // ذخیره اطلاعات
            await _fileInfoStorageService.SaveFileInfosAsync(fileInfos, outputJson);
        }
    }

    // Layer 5: Presentation Layer - Entry Point
    public class ProgramRefactored
    {
        private const string FolderPath = "./images/";
        private const string JsonFileInfo = "./fileInfos.json";
        private const string SourceImagesPath = "links.txt";

        private readonly IImageDownloadOrchestrator _orchestrator;

        // ✅ Dependency Injection در Constructor
        public ProgramRefactored(IImageDownloadOrchestrator orchestrator)
        {
            _orchestrator = orchestrator;
        }

        public static async Task Main(string[] args)
        {
            // Setup DI Container
            var services = new ServiceCollection();
            ConfigureServices(services);
            var serviceProvider = services.BuildServiceProvider();

            // Resolve و اجرا
            var program = serviceProvider.GetRequiredService<ProgramRefactored>();
            await program.RunAsync();
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // ثبت سرویس‌ها
            services.AddHttpClient<IImageDownloadService, ImageDownloadService>();
            services.AddScoped<IFileReaderService, FileReaderService>();
            services.AddScoped<IFileInfoStorageService, FileInfoStorageService>();
            services.AddScoped<IImageDownloadOrchestrator, ImageDownloadOrchestrator>();
            services.AddScoped<ProgramRefactored>();
        }

        private async Task RunAsync()
        {
            await _orchestrator.ProcessImagesAsync(SourceImagesPath, FolderPath, JsonFileInfo);
            Console.WriteLine("File info has been saved successfully!");
        }
    }
}
