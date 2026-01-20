using System.Threading.Tasks;

namespace Ticket9.Helpers
{
    public static class GetExtensionMethods
    {
        public static bool CheckSize(this IFormFile file,int mb)
        {
            return file.Length < 1024 * 1024 * mb;
        }

        public static bool CheckType(this IFormFile file, string type)
        {
            return file.ContentType.Contains(type);
        }

        public static async Task<string> SaveFile(this IFormFile file, string folderPath)
        {
            string imageUrl = Guid.NewGuid().ToString() + file.FileName;
            string path = Path.Combine(folderPath, imageUrl);
            using FileStream stream = new(path, FileMode.Create);
            await file.CopyToAsync(stream);
            return imageUrl;
        }
    }
}
