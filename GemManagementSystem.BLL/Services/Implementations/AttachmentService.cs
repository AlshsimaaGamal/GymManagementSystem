using GymManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Http;
namespace GymManagementSystem.BLL.Services.Implementations
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long _maxFileSize = 5 * 1024 * 1024;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png" };
        private readonly string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");


        public string? Upload(IFormFile file, string folderName)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return null;

                if (file.Length > _maxFileSize)
                    return null;

                var extension = Path.GetExtension(file.FileName).ToLower();
                if (!_allowedExtensions.Contains(extension))
                    return null;

                var uploadsFolder = Path.Combine(rootPath, "images", folderName);
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var FileName = $"{Guid.NewGuid().ToString()}{extension}";
                var filePath = Path.Combine(uploadsFolder, FileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                return FileName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to upload file: {ex}");
                return null;
            }
        }
        public bool Delete(string fileName, string folderName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                    return false;

                var fullPath = Path.Combine(rootPath, "images", folderName, fileName);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

    }
}
