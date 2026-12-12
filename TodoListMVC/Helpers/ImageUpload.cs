using System;
using System.IO;
using System.Web;

namespace TodoListMVC.Helpers
{
    // Tải ảnh sản phẩm lên thư mục ~/Content/uploads/products/
    public static class ImageUpload
    {
        public const string Folder = "uploads/products/";
        public const int MaxBytes = 2 * 1024 * 1024;

        private static readonly string[] Extensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        // Trả về thông báo lỗi, hoặc null nếu ảnh hợp lệ
        public static string Validate(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                return null;
            }
            string ext = (Path.GetExtension(file.FileName) ?? string.Empty).ToLowerInvariant();
            if (Array.IndexOf(Extensions, ext) < 0)
            {
                return "Chỉ nhận ảnh .jpg, .jpeg, .png, .gif hoặc .webp.";
            }
            if (file.ContentLength > MaxBytes)
            {
                return "Ảnh tối đa 2 MB.";
            }
            if (!HasImageSignature(file.InputStream))
            {
                return "File tải lên không phải là ảnh.";
            }
            return null;
        }

        public static string Save(HttpPostedFileBase file, HttpServerUtilityBase server)
        {
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            string name = Guid.NewGuid().ToString("N") + ext;
            string folder = server.MapPath("~/Content/" + Folder);
            Directory.CreateDirectory(folder);
            file.SaveAs(Path.Combine(folder, name));
            return Folder + name;
        }

        // Chỉ xóa ảnh do quản trị viên tải lên, không xóa ảnh mẫu của website
        public static void Delete(string imageFile, HttpServerUtilityBase server)
        {
            if (string.IsNullOrEmpty(imageFile) || !imageFile.StartsWith(Folder, StringComparison.Ordinal) || imageFile.Contains(".."))
            {
                return;
            }
            string path = server.MapPath("~/Content/" + imageFile);
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        // Kiểm tra vài byte đầu của file: JPEG, PNG, GIF, WEBP
        private static bool HasImageSignature(Stream stream)
        {
            byte[] h = new byte[12];
            long position = stream.Position;
            int n = stream.Read(h, 0, h.Length);
            stream.Position = position;
            if (n < 4)
            {
                return false;
            }
            bool jpg = h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
            bool png = h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47;
            bool gif = h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46;
            bool webp = n >= 12 && h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50;
            return jpg || png || gif || webp;
        }
    }
}
