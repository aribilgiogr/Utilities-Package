using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Helpers
{
    public static class FileHelper
    {
        public static async Task<string?> UploadAsync(Stream stream, string fileName, string destination)
        {
            if (stream == null || stream.Length == 0) return null;

            if (!Directory.Exists(destination)) Directory.CreateDirectory(destination);

            var fullPath = Path.Combine(destination, fileName);

            using (var s = new FileStream(fullPath, FileMode.Create))
            {
                await stream.CopyToAsync(s);
            }

            return fullPath;
        }

        public static async Task<byte[]?> DownloadAsync(string source)
        {
            if (!File.Exists(source)) return null;

            return await File.ReadAllBytesAsync(source);
        }
    }
}
