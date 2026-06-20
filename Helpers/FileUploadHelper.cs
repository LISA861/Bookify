namespace Bookify.Helpers
{
    public static class FileUploadHelper
    {
        // =====================================================
        // ALLOWED EXTENSIONS
        // =====================================================
        private static readonly string[] AllowedExtensions =
        { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".bmp", ".tiff", ".tif", ".svg", ".avif", ".heic", ".heif" };

        // =====================================================
        // MAX FILE SIZE (10MB)
        // =====================================================
        private const long MaxFileSizeBytes = 10 * 1024 * 1024;

        // =====================================================
        // UPLOAD PROFILE IMAGE
        // Returns the relative path e.g. "/uploads/abc123.jpg"
        // Returns null if file is null or invalid
        // =====================================================
        public static async Task<string?> UploadImageAsync(
            IFormFile? file,
            IWebHostEnvironment env,
            string subfolder = "uploads")
        {
            if (file == null || file.Length == 0)
                return null;

            // -----------------------------------------------
            // VALIDATE EXTENSION
            // -----------------------------------------------
            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
                return null;

            // -----------------------------------------------
            // VALIDATE FILE SIZE
            // -----------------------------------------------
            if (file.Length > MaxFileSizeBytes)
                return null;

            // -----------------------------------------------
            // BUILD FOLDER PATH
            // -----------------------------------------------
            string folder = Path.Combine(
                env.WebRootPath,
                subfolder);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            // -----------------------------------------------
            // GENERATE UNIQUE FILE NAME
            // -----------------------------------------------
            string fileName = Guid.NewGuid().ToString("N") + ext;

            string fullPath = Path.Combine(folder, fileName);

            // -----------------------------------------------
            // SAVE FILE
            // -----------------------------------------------
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{subfolder}/{fileName}";
        }

        // =====================================================
        // DELETE OLD IMAGE
        // =====================================================
        public static void DeleteImage(
            string? relativePath,
            IWebHostEnvironment env)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            string fullPath = Path.Combine(
                env.WebRootPath,
                relativePath.TrimStart('/'));

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        // =====================================================
        // VALIDATE FILE (use before uploading)
        // =====================================================
        public static (bool IsValid, string? Error) Validate(IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return (false, "No file selected.");

            string ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(ext))
                return (false, "Only JPG, PNG, and WEBP files are allowed.");

            if (file.Length > MaxFileSizeBytes)
                return (false, "File size must not exceed 5MB.");

            return (true, null);
        }
    }
}