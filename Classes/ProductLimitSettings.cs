using System;
using System.Data;

namespace L_HApparel.Classes
{
    /// <summary>
    /// Maximum stock limit per product (all sizes together).
    /// Stored in the existing `settings` table under the key "max_product_limit".
    /// 0 means "no limit". Only Owner and Admin accounts may change it.
    /// Put this file in the Classes folder.
    /// </summary>
    public static class ProductLimitSettings
    {
        public const string SettingKey = "max_product_limit";
        public const int MaxAllowedValue = 1000000;

        /// <summary>True for Owner and Admin accounts only.</summary>
        public static bool CanManage(int userId)
        {
            if (userId <= 0)
                return false;

            return DatabaseHelper.IsUserAdmin(userId) || DatabaseHelper.IsUserOwner(userId);
        }

        /// <summary>Returns the saved limit, or 0 (no limit) when nothing is saved or it cannot be read.</summary>
        public static int GetMaxProductLimit()
        {
            try
            {
                object value = DatabaseHelper.ExecuteScalar(
                    "SELECT setting_value FROM settings WHERE setting_key=@key LIMIT 1",
                    new[] { DatabaseHelper.CreateParam("@key", SettingKey) });

                if (value == null || value == DBNull.Value)
                    return 0;

                int parsed;
                if (int.TryParse(Convert.ToString(value).Trim(), out parsed) && parsed > 0)
                    return Math.Min(parsed, MaxAllowedValue);

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>Saves the limit (0 = no limit). Returns false when the user is not allowed or the value is invalid.</summary>
        public static bool SaveMaxProductLimit(int limit, int userId)
        {
            if (!CanManage(userId))
                return false;

            if (limit < 0 || limit > MaxAllowedValue)
                return false;

            int before = GetMaxProductLimit();

            DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO settings (setting_key, setting_value) VALUES (@key, @val)
                  ON DUPLICATE KEY UPDATE setting_value = @val",
                new[]
                {
                    DatabaseHelper.CreateParam("@key", SettingKey),
                    DatabaseHelper.CreateParam("@val", limit.ToString())
                });

            DatabaseHelper.LogUserActivity(userId, "Updated Max Product Limit",
                "Changed the maximum stock per product from " + Describe(before) + " to " + Describe(limit) + ".");
            return true;
        }

        public static string Describe(int limit)
        {
            return limit <= 0 ? "No limit" : limit.ToString("N0") + " pcs";
        }

        /// <summary>Current stock of one product (all sizes together).</summary>
        public static int GetProductStock(int productId)
        {
            object value = DatabaseHelper.ExecuteScalar(
                @"SELECT COALESCE(SUM(CASE WHEN movement_type='in' THEN quantity
                                           WHEN movement_type='out' THEN -quantity
                                           WHEN movement_type='adjustment' THEN quantity
                                           ELSE 0 END), 0)
                  FROM stock_movements WHERE product_id=@id",
                new[] { DatabaseHelper.CreateParam("@id", productId) });

            if (value == null || value == DBNull.Value)
                return 0;

            return DatabaseHelper.NormalizeStockQuantity(Convert.ToInt32(Convert.ToDecimal(value)));
        }

        /// <summary>How many active products already hold more than the given limit.</summary>
        public static int CountProductsOverLimit(int limit)
        {
            if (limit <= 0)
                return 0;

            try
            {
                object value = DatabaseHelper.ExecuteScalar(
                    @"SELECT COUNT(*) FROM (
                          SELECT p.id,
                                 COALESCE(SUM(CASE WHEN sm.movement_type='in' THEN sm.quantity
                                                   WHEN sm.movement_type='out' THEN -sm.quantity
                                                   WHEN sm.movement_type='adjustment' THEN sm.quantity
                                                   ELSE 0 END), 0) AS total_stock
                          FROM products p
                          LEFT JOIN stock_movements sm ON sm.product_id = p.id
                          WHERE p.is_active = 1
                          GROUP BY p.id
                          HAVING total_stock > @limit) t",
                    new[] { DatabaseHelper.CreateParam("@limit", limit) });

                return (value == null || value == DBNull.Value) ? 0 : Convert.ToInt32(value);
            }
            catch
            {
                return 0;
            }
        }
    }
}
