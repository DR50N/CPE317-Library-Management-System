using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// Keeps the cover pictures in an "Images" folder next to the exe. The
    /// database only stores the short relative path, so the whole program
    /// folder can be copied to another computer and the pictures still work.
    /// </summary>
    public static class ImageStore
    {
        public const string IMAGES_FOLDER_NAME = "Images";
        public const int MAX_FILE_BYTES = 8 * 1024 * 1024;
        private const int MAX_PIXELS = 16000000;
        private const int MAX_SAVED_SIDE = 1200;

        /// <summary>Ready-made filter text for the OpenFileDialog.</summary>
        public const string FILE_DIALOG_FILTER =
            "Image files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

        private static readonly string[] AllowedExtensions =
            { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

        public static string ImagesFolderPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, IMAGES_FOLDER_NAME); }
        }

        public static bool IsAllowedImageFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            for (int i = 0; i < AllowedExtensions.Length; i++)
            {
                if (AllowedExtensions[i] == extension)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Decode once for the preview. Keep a bounded, independent bitmap,
        /// so the original file can be moved after selection.
        /// </summary>
        public static Bitmap ReadPicture(string filePath)
        {
            if (!IsAllowedImageFile(filePath))
            {
                throw new InvalidDataException();
            }

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length == 0 || stream.Length > MAX_FILE_BYTES)
                {
                    throw new InvalidDataException();
                }
                using (Image image = Image.FromStream(stream, false, false))
                {
                    if (!MatchesFormat(image.RawFormat, Path.GetExtension(filePath).ToLowerInvariant()) ||
                        (long)image.Width * image.Height > MAX_PIXELS || image.Width > 8192 || image.Height > 8192)
                    {
                        throw new InvalidDataException();
                    }
                    double scale = Math.Min(1.0, (double)MAX_SAVED_SIDE / Math.Max(image.Width, image.Height));
                    int width = Math.Max(1, (int)Math.Round(image.Width * scale));
                    int height = Math.Max(1, (int)Math.Round(image.Height * scale));
                    return new Bitmap(image, width, height);
                }
            }
        }

        private static bool MatchesFormat(ImageFormat format, string extension)
        {
            switch (extension)
            {
                case ".jpeg":
                case ".jpg": return format.Equals(ImageFormat.Jpeg);
                case ".png": return format.Equals(ImageFormat.Png);
                case ".bmp": return format.Equals(ImageFormat.Bmp);
                case ".gif": return format.Equals(ImageFormat.Gif);
                default: return false;
            }
        }

        public static string SaveCover(Image preview)
        {
            // Save only the pixels that were previewed, never arbitrary file contents.
            Directory.CreateDirectory(ImagesFolderPath);
            RejectLink(ImagesFolderPath);
            string name = "cover_" + Guid.NewGuid().ToString("N") + ".png";
            string path = Path.Combine(ImagesFolderPath, name);
            bool created = false;
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                {
                    created = true;
                    preview.Save(stream, ImageFormat.Png);
                }
            }
            catch
            {
                if (created)
                {
                    File.Delete(path);
                }
                throw;
            }
            return Path.Combine(IMAGES_FOLDER_NAME, name);
        }

        private static void RejectLink(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            {
                throw new InvalidDataException();
            }
        }

        /// <summary>Only accept one cover file directly inside Images.</summary>
        public static string GetFullPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) || relativePath.Length > 128 ||
                !Regex.IsMatch(relativePath, @"\AImages[\\/]cover[a-z0-9_-]*\.(jpg|jpeg|png|bmp|gif)\z",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
            {
                return null;
            }
            return Path.Combine(ImagesFolderPath, Path.GetFileName(relativePath));
        }

        /// <summary>
        /// Loads a cover picture, or null when there is none. Returns null
        /// rather than throwing when the file is simply missing, because a
        /// lost picture must not stop the book from being edited.
        /// </summary>
        public static Image LoadImage(string relativePath)
        {
            string fullPath = GetFullPath(relativePath);
            if (fullPath == null || !Directory.Exists(ImagesFolderPath))
            {
                return null;
            }
            RejectLink(ImagesFolderPath);
            if (!File.Exists(fullPath))
            {
                return null;
            }
            RejectLink(fullPath);
            return ReadPicture(fullPath);
        }

        // A missing or unreadable thumbnail must not hide the book or its loan.
        public static Bitmap Thumbnail(string path, int height)
        {
            try
            {
                using (Image source = LoadImage(path))
                {
                    if (source == null) return null;
                    double scale = (double)height / Math.Max(source.Width, source.Height);
                    return new Bitmap(source, Math.Max(1, (int)(source.Width * scale)),
                        Math.Max(1, (int)(source.Height * scale)));
                }
            }
            catch (Exception)
            {
                // The book editor explains the file error and can replace the picture.
                return null;
            }
        }

        // Used only for a copy created by this save operation if its database write failed.
        internal static void DiscardNewCover(string relativePath)
        {
            RejectLink(ImagesFolderPath);
            string fullPath = GetFullPath(relativePath);
            RejectLink(fullPath);
            File.Delete(fullPath);
        }
    }
}
