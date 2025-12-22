using E_Commerce.Domain.Entities.ProductModule;
using System.Reflection.PortableExecutable;
using static System.Net.Mime.MediaTypeNames;

namespace Admin.Dashboard.Helpers
{
    public static class PictureSettings
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", folderName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var fileName = Guid.NewGuid() + file.FileName;

            var filePath = Path.Combine(folderPath, fileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                file.CopyTo(fs);
                return Path.Combine("images", folderName, fileName);

            }



        }


        public static void DeleteFile(string folderName, string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fileName);

            if (File.Exists(filePath))
                File.Delete(filePath);

        }
    }
}