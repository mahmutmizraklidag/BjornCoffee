namespace BjornCoffee.Utils
{
    public class FileHelper
    {
        public static async Task<string> FileLoaderAsync(IFormFile formFile, string filePath = "/wwwroot/img/")
        {
            string fileName = ""; //yüklenecek dosya adı için değişken oluşturduk.
            fileName = formFile.FileName; //oluşturduğumuz değişkene yüklenecek dosya adını aktardık
            string directory = Directory.GetCurrentDirectory() + filePath + fileName; //dosyanın yükleneceği dizin.(GetCurrentDirectory metodu uygulamanın çalıştığı fiziksel yolu getirir)
            using var stream = new FileStream(directory, FileMode.Create); //dosya yükleme için gerekli bir dosya akış nesnesi oluşturup sınıfa yükleme yapacağımız dizini (directory) ve yükleme tipimizi(yeni dosya oluşturma) belirtik
            await formFile.CopyToAsync(stream); //yukarıdaki ayarlarla dosyamızı asenkron bir şekilde sunucuya yükledik.
            return fileName; //bu metodun kullanacağı yere yüklenen dosya adını geri gönderdik.
        }

        // Fiziksel dosya silme metodu
        public static void DeleteFile(string fileName, string filePath = "/wwwroot/img/")
        {
            if (string.IsNullOrEmpty(fileName)) return;

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), filePath.TrimStart('/'), fileName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public static async Task<string> UploadCvAsync(IFormFile file, IWebHostEnvironment env)
        {
            if (file == null || file.Length == 0)
                return null;

            var ext = Path.GetExtension(file.FileName).ToLower();
            var allowed = new[] { ".pdf", ".doc", ".docx" };

            if (!allowed.Contains(ext))
                return "invalid";

            var folder = Path.Combine(env.WebRootPath, "uploads/cv");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + ext;
            var path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/uploads/cv/" + fileName;
        }
    }
}
