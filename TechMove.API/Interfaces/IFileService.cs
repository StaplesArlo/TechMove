namespace TechMove.API.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file);
        Task<byte[]> GetFileAsync(string filePath);
        bool DeleteFile(string filePath);
        bool IsValidPdfFile(IFormFile file);
        string GetFileUrl(string filePath);
    }
}