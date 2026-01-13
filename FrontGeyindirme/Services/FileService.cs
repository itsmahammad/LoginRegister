using FrontGeyindirme.Services.Interfaces;

namespace FrontGeyindirme.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }
        public string GenerateUniqueFileName(string originalFileName)
        {
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + originalFileName;
            return uniqueFileName;
        }
        public string GeneratePathForFile(string folderName, string fileName)
        {
            return Path.Combine(_env.WebRootPath, folderName, fileName);
        }

        public async Task UploadAsync(IFormFile file, string path)
        {
            using FileStream stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            
        }

        public void Delete(string path)
        {
            if (File.Exists(path)) {
                File.Delete(path);
            }
        }
    }
}
