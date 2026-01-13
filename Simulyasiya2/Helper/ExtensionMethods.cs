using System.Threading.Tasks;

namespace Simulyasiya2.Helper
{
    public static class ExtensionMethods
    {
        public static async Task<string> SaveFileAsync(this IFormFile file,string folderPath)
        {
            string uniqueImage = Guid.NewGuid().ToString()+file.FileName;
            string path = Path.Combine(folderPath, uniqueImage);
            using FileStream stream = new FileStream(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return uniqueImage;
        }

        public static bool CheckType(this IFormFile file,string type)
        {
           return file.ContentType.Contains(type);
        }

        public static bool CheckSize (this IFormFile file,int mb)
        {
            return file.Length < mb * 1024 * 1024;
        }

        public static void DeleteFile(string path)
        {
            if(File.Exists(path))
                File.Delete(path);
        }
    }
}
