using TechMove.API.Interfaces;

namespace TechMove.API.Services
{
    public class FileService : IFileService
    {
        private readonly ILogger<FileService> _logger;

        public FileService(ILogger<FileService> logger)
        {
            _logger = logger;
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            if (!IsValidPdfFile(file))
                throw new ArgumentException("Only PDF files are allowed");

            var basePath = Directory.GetCurrentDirectory();
            var uploadPath = Path.Combine(basePath, "Uploads");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var uniqueFileName = $"{Guid.NewGuid()}_{DateTime.Now:yyyyMMddHHmmss}_{file.FileName}";
            var filePath = Path.Combine(uploadPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            _logger.LogInformation("File saved: {FilePath}", filePath);

            // Return relative path with forward slashes (no leading slash)
            return Path.Combine("Uploads", uniqueFileName).Replace("\\", "/");
        }

        public async Task<byte[]> GetFileAsync(string filePath)
        {
            var basePath = Directory.GetCurrentDirectory();

            // Remove leading slash if present
            if (filePath.StartsWith("/") || filePath.StartsWith("\\"))
                filePath = filePath.Substring(1);

            var fullPath = Path.Combine(basePath, filePath);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File not found: {fullPath}");

            return await File.ReadAllBytesAsync(fullPath);
        }

        public bool DeleteFile(string filePath)
        {
            try
            {
                var basePath = Directory.GetCurrentDirectory();

                if (filePath.StartsWith("/") || filePath.StartsWith("\\"))
                    filePath = filePath.Substring(1);

                var fullPath = Path.Combine(basePath, filePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("File deleted: {FilePath}", filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FilePath}", filePath);
                return false;
            }
        }

        public bool IsValidPdfFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (extension != ".pdf")
                return false;

            if (file.ContentType.ToLower() != "application/pdf")
                return false;

            try
            {
                using (var reader = new BinaryReader(file.OpenReadStream()))
                {
                    var header = new string(reader.ReadChars(4));
                    file.OpenReadStream().Position = 0;
                    return header.StartsWith("%PDF");
                }
            }
            catch
            {
                return false;
            }
        }

        public string GetFileUrl(string filePath)
        {
            if (filePath.StartsWith("/") || filePath.StartsWith("\\"))
                filePath = filePath.Substring(1);

            return $"/{filePath.Replace("\\", "/")}";
        }
    }
}