using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;

namespace L_HApparel.Classes
{
    /// <summary>
    /// Handles the receipt pictures attached to inventory Returns and makes sure
    /// the stock_movements table has the columns needed to store them.
    /// Put this file in the Classes folder.
    /// </summary>
    public static class ReturnReceiptStore
    {
        private static bool _schemaReady;

        public static string GetFolder()
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReturnReceipts");
            Directory.CreateDirectory(path);
            return path;
        }

        /// <summary>Adds the return tracking and receipt columns used by stock movements. Safe to call many times.</summary>
        public static bool EnsureSchema(out string error)
        {
            error = null;
            if (_schemaReady)
                return true;

            try
            {
                DataTable columns = DatabaseHelper.ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'stock_movements'");

                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in columns.Rows)
                {
                    if (row["COLUMN_NAME"] != null && row["COLUMN_NAME"] != DBNull.Value)
                        existing.Add(Convert.ToString(row["COLUMN_NAME"]));
                }

                if (!existing.Contains("is_return"))
                    DatabaseHelper.ExecuteNonQuery("ALTER TABLE stock_movements ADD COLUMN is_return TINYINT(1) NOT NULL DEFAULT 0");

                if (!existing.Contains("receipt_image"))
                    DatabaseHelper.ExecuteNonQuery("ALTER TABLE stock_movements ADD COLUMN receipt_image VARCHAR(500) NULL");

                if (existing.Contains("receipt_image_path") && !existing.Contains("receipt_image"))
                    DatabaseHelper.ExecuteNonQuery("UPDATE stock_movements SET receipt_image = receipt_image_path WHERE receipt_image IS NULL AND receipt_image_path IS NOT NULL");

                _schemaReady = true;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static bool IsSupportedImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            string ext = (Path.GetExtension(path) ?? string.Empty).ToLowerInvariant();
            return ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".gif" || ext == ".bmp";
        }

        /// <summary>Copies the picked picture into the receipts folder and returns the new full path.</summary>
        public static string SaveCopy(string sourcePath, string referenceNo)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath))
                throw new FileNotFoundException("The receipt picture could not be found.", sourcePath);

            string safeRef = string.IsNullOrWhiteSpace(referenceNo) ? "return" : referenceNo.Trim();
            foreach (char c in Path.GetInvalidFileNameChars())
                safeRef = safeRef.Replace(c, '_');

            string ext = Path.GetExtension(sourcePath);
            string fileName = "Return_" + safeRef + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + ext;
            string destination = Path.Combine(GetFolder(), fileName);
            File.Copy(sourcePath, destination, true);
            return destination;
        }

        /// <summary>Loads a picture into memory (the file is not locked). Returns null when it cannot be read.</summary>
        public static Bitmap LoadImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                return null;

            try
            {
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var loaded = Image.FromStream(stream))
                {
                    return new Bitmap(loaded);
                }
            }
            catch
            {
                return null;
            }
        }
    }
}
