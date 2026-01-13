namespace FrontGeyindirme.Services.Interfaces
{
    public interface IFileService
    {
        string GenerateUniqueFileName(string originalFileName);
        string GeneratePathForFile(string folderName, string fileName);
        Task UploadAsync(IFormFile file, string path);
        void Delete(string path);
    }
}
