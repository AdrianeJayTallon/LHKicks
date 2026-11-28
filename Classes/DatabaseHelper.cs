using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L_HApparel.Classes
{
    public static class DatabaseHelper
    {
        public class StockThresholdSettings
        {
            public int CriticalStock { get; set; }
            public int LowStock { get; set; }
            public int GoodStock { get; set; }
        }

        public const string AdminPermission = "admin";
        public const string OwnerRole = "owner";
        public const string StaffRole = "staff";
        public const string ProductPermission = "products";
        public const string ProductCreatePermission = "products_create";
        public const string ProductViewPermission = "products_view";
        public const string ProductUpdatePermission = "products_update";
        public const string InventoryPermission = "inventory";
        public const string InventoryAddPermission = "inventory_add";
        public const string InventoryViewPermission = "inventory_view";
        public const string InventoryUpdatePermission = "inventory_update";
        public const string PosPermission = "pos";
        public const string CategoriesPermission = "categories";
        public const string CategoriesCreatePermission = "categories_create";
        public const string CategoriesViewPermission = "categories_view";
        public const string CategoriesUpdatePermission = "categories_update";
        public const string SuppliersPermission = "suppliers";
        public const string SuppliersAddPermission = "suppliers_add";
        public const string SuppliersViewPermission = "suppliers_view";
        public const string SuppliersUpdatePermission = "suppliers_update";
        public const string ExpensesPermission = "expenses";
        public const string ReportsPermission = "reports";
        public const string ReportsViewPermission = "reports_view";
        public const string ReportsDownloadPermission = "reports_download";
        public const string UsersPermission = "users";
        public const string AttendancePermission = "attendance";

        public static readonly string[] ProductPermissionSet =
        {
            ProductPermission,
            ProductCreatePermission,
            ProductViewPermission,
            ProductUpdatePermission
        };

        public static readonly string[] InventoryPermissionSet =
        {
            InventoryPermission,
            InventoryAddPermission,
            InventoryViewPermission,
            InventoryUpdatePermission
        };

        public static readonly string[] CategoriesPermissionSet =
        {
            CategoriesPermission,
            CategoriesCreatePermission,
            CategoriesViewPermission,
            CategoriesUpdatePermission
        };

        public static readonly string[] SuppliersPermissionSet =
        {
            SuppliersPermission,
            SuppliersAddPermission,
            SuppliersViewPermission,
            SuppliersUpdatePermission
        };

        public static readonly string[] ReportsPermissionSet =
        {
            ReportsPermission,
            ReportsViewPermission,
            ReportsDownloadPermission
        };

        public static string[] GetPermissionGroup(string permissionKey)
        {
            if (string.IsNullOrWhiteSpace(permissionKey))
                return Array.Empty<string>();

            var normalizedKey = permissionKey.Trim();

            if (normalizedKey.Equals(ProductPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ProductPermission };

            if (normalizedKey.Equals(ProductCreatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ProductPermission, ProductCreatePermission };

            if (normalizedKey.Equals(ProductViewPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ProductPermission, ProductViewPermission };

            if (normalizedKey.Equals(ProductUpdatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ProductPermission, ProductUpdatePermission };

            if (normalizedKey.Equals(InventoryPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { InventoryPermission };

            if (normalizedKey.Equals(InventoryAddPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { InventoryPermission, InventoryAddPermission };

            if (normalizedKey.Equals(InventoryViewPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { InventoryPermission, InventoryViewPermission };

            if (normalizedKey.Equals(InventoryUpdatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { InventoryPermission, InventoryUpdatePermission };

            if (normalizedKey.Equals(CategoriesPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { CategoriesPermission };

            if (normalizedKey.Equals(CategoriesCreatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { CategoriesPermission, CategoriesCreatePermission };

            if (normalizedKey.Equals(CategoriesViewPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { CategoriesPermission, CategoriesViewPermission };

            if (normalizedKey.Equals(CategoriesUpdatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { CategoriesPermission, CategoriesUpdatePermission };

            if (normalizedKey.Equals(SuppliersPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { SuppliersPermission };

            if (normalizedKey.Equals(SuppliersAddPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { SuppliersPermission, SuppliersAddPermission };

            if (normalizedKey.Equals(SuppliersViewPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { SuppliersPermission, SuppliersViewPermission };

            if (normalizedKey.Equals(SuppliersUpdatePermission, StringComparison.OrdinalIgnoreCase))
                return new[] { SuppliersPermission, SuppliersUpdatePermission };

            if (normalizedKey.Equals(ReportsPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ReportsPermission };

            if (normalizedKey.Equals(ReportsViewPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ReportsPermission, ReportsViewPermission };

            if (normalizedKey.Equals(ReportsDownloadPermission, StringComparison.OrdinalIgnoreCase))
                return new[] { ReportsPermission, ReportsDownloadPermission };

            return new[] { normalizedKey };
        }

        public static readonly string[] DefaultPermissionSet =
        {
            AdminPermission,
            ProductPermission,
            ProductCreatePermission,
            ProductViewPermission,
            ProductUpdatePermission,
            InventoryPermission,
            InventoryAddPermission,
            InventoryViewPermission,
            InventoryUpdatePermission,
            PosPermission,
            CategoriesPermission,
            CategoriesCreatePermission,
            CategoriesViewPermission,
            CategoriesUpdatePermission,
            SuppliersPermission,
            SuppliersAddPermission,
            SuppliersViewPermission,
            SuppliersUpdatePermission,
            ExpensesPermission,
            ReportsPermission,
            ReportsViewPermission,
            ReportsDownloadPermission,
            UsersPermission,
            AttendancePermission
        };

        private const string DatabaseName = "lh_apparel";

        // XAMPP MySQL only: localhost / 127.0.0.1 on the default MySQL port, root without a password.
        // Allow zero dates so legacy MySQL records like 0000-00-00 do not crash the app during reads or backups.
        private const string mySqlCon = "server=localhost; port=3306; user=root; database=lh_apparel; password=; charset=utf8mb4; allow user variables=true; convert zero datetime=true; allow zero datetime=true;";
        private static bool _returnSchemaReady;

        public static bool DatabaseExists(string databaseName = DatabaseName)
        {
            try
            {
                var checkConn = new MySqlConnection("server=localhost; port=3306; user=root; password=; charset=utf8mb4; convert zero datetime=true; allow zero datetime=true;");
                using (checkConn)
                {
                    checkConn.Open();
                    using (var cmd = new MySqlCommand("SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = @databaseName LIMIT 1", checkConn))
                    {
                        cmd.Parameters.Add(new MySqlParameter("@databaseName", databaseName));
                        var value = cmd.ExecuteScalar();
                        return value != null && value != DBNull.Value;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public static void ValidateXamppDatabase()
        {
            if (!DatabaseExists())
                throw new InvalidOperationException("XAMPP MySQL database 'lh_apparel' was not found. Please open XAMPP MySQL and import the existing database schema, without creating a new database.");
        }

        public static StockThresholdSettings GetDefaultStockThresholdSettings()
        {
            return new StockThresholdSettings
            {
                CriticalStock = 5,
                LowStock = 10,
                GoodStock = 20
            };
        }

        public static void EnsureStockThresholdSettingsSchema()
        {
            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS stock_threshold_settings (
                    id INT NOT NULL PRIMARY KEY,
                    critical_stock INT NOT NULL DEFAULT 5,
                    low_stock INT NOT NULL DEFAULT 10,
                    good_stock INT NOT NULL DEFAULT 20,
                    updated_by INT NULL,
                    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

                var rowCount = ExecuteScalar("SELECT COUNT(*) FROM stock_threshold_settings WHERE id = 1");
                if (rowCount == null || Convert.ToInt32(rowCount) == 0)
                {
                    ExecuteNonQuery(@"INSERT INTO stock_threshold_settings (id, critical_stock, low_stock, good_stock)
                        VALUES (1, @critical, @low, @good)
                        ON DUPLICATE KEY UPDATE
                            critical_stock = VALUES(critical_stock),
                            low_stock = VALUES(low_stock),
                            good_stock = VALUES(good_stock)",
                        new[]
                        {
                            CreateParam("@critical", 5),
                            CreateParam("@low", 10),
                            CreateParam("@good", 20)
                        });
                }
            }
            catch
            {
                // Ignore schema mismatch issues while the app is starting; thresholds will fall back to defaults.
            }
        }

        public static string NormalizeSizeValue(string size)
        {
            if (string.IsNullOrWhiteSpace(size))
                return "One Size";

            var trimmed = size.Trim();
            if (trimmed.Equals("One Size", StringComparison.OrdinalIgnoreCase))
                return "One Size";

            if (decimal.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal parsed))
                return parsed.ToString("0.##", CultureInfo.InvariantCulture);

            return trimmed;
        }

        public static int NormalizeStockQuantity(int stockQuantity)
        {
            return Math.Max(0, stockQuantity);
        }

        public static bool IsSameSize(string left, string right)
        {
            return string.Equals(NormalizeSizeValue(left), NormalizeSizeValue(right), StringComparison.OrdinalIgnoreCase);
        }

        public static string ValidateStockThresholdValues(int criticalStock, int lowStock, int goodStock)
        {
            if (criticalStock < 0)
                return "Critical Stock cannot be negative.";

            if (lowStock < 0)
                return "Low Stock cannot be negative.";

            if (goodStock < 0)
                return "Good Stock cannot be negative.";

            if (lowStock < criticalStock)
                return "Low Stock cannot be lower than Critical Stock.";

            if (criticalStock >= lowStock)
                return "Critical Stock must be lower than Low Stock.";

            if (goodStock < lowStock)
                return "Good Stock cannot be lower than Low Stock.";

            if (lowStock >= goodStock)
                return "Low Stock must be lower than Good Stock.";

            return string.Empty;
        }

        public static StockThresholdSettings GetStockThresholdSettings()
        {
            EnsureStockThresholdSettingsSchema();

            var row = ExecuteQuery(
                "SELECT critical_stock, low_stock, good_stock FROM stock_threshold_settings WHERE id = 1 LIMIT 1");

            if (row == null || row.Rows.Count == 0)
                return GetDefaultStockThresholdSettings();

            var thresholds = GetDefaultStockThresholdSettings();
            int parsedCritical = thresholds.CriticalStock;
            int parsedLow = thresholds.LowStock;
            int parsedGood = thresholds.GoodStock;

            try
            {
                parsedCritical = Convert.ToInt32(row.Rows[0]["critical_stock"]);
                parsedLow = Convert.ToInt32(row.Rows[0]["low_stock"]);
                parsedGood = Convert.ToInt32(row.Rows[0]["good_stock"]);
            }
            catch
            {
                return thresholds;
            }

            string validationError = ValidateStockThresholdValues(parsedCritical, parsedLow, parsedGood);
            if (!string.IsNullOrWhiteSpace(validationError))
            {
                SaveStockThresholdSettings(thresholds.CriticalStock, thresholds.LowStock, thresholds.GoodStock);
                return thresholds;
            }

            return new StockThresholdSettings
            {
                CriticalStock = parsedCritical,
                LowStock = parsedLow,
                GoodStock = parsedGood
            };
        }

        public static bool SaveStockThresholdSettings(int criticalStock, int lowStock, int goodStock, int? updatedBy = null)
        {
            var validationError = ValidateStockThresholdValues(criticalStock, lowStock, goodStock);
            if (!string.IsNullOrWhiteSpace(validationError))
                return false;

            EnsureStockThresholdSettingsSchema();
            ExecuteNonQuery(@"INSERT INTO stock_threshold_settings (id, critical_stock, low_stock, good_stock, updated_by)
                VALUES (1, @critical, @low, @good, @updatedBy)
                ON DUPLICATE KEY UPDATE
                    critical_stock = VALUES(critical_stock),
                    low_stock = VALUES(low_stock),
                    good_stock = VALUES(good_stock),
                    updated_by = VALUES(updated_by),
                    updated_at = CURRENT_TIMESTAMP",
                new[]
                {
                    CreateParam("@critical", criticalStock),
                    CreateParam("@low", lowStock),
                    CreateParam("@good", goodStock),
                    CreateParam("@updatedBy", updatedBy ?? (object)DBNull.Value)
                });

            return true;
        }

        public static string GetStockStatusText(int stockQuantity)
        {
            var thresholds = GetStockThresholdSettings();
            return GetStockStatusText(stockQuantity, thresholds);
        }

        public static string GetStockStatusText(int stockQuantity, StockThresholdSettings settings)
        {
            stockQuantity = NormalizeStockQuantity(stockQuantity);

            if (settings == null)
                settings = GetDefaultStockThresholdSettings();

            if (stockQuantity <= 0)
                return "Out of Stock";

            if (stockQuantity > 0 && stockQuantity <= settings.CriticalStock)
                return "Critical Stock";

            if (stockQuantity > settings.CriticalStock && stockQuantity <= settings.LowStock)
                return "Low Stock";

            if (stockQuantity > settings.LowStock && stockQuantity < settings.GoodStock)
                return "Low Stock";

            return "Good Stock";
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(mySqlCon);
        }

        public static DataTable ExecuteQuery(string sql, MySqlParameter[] parameters = null)
        {
            ValidateXamppDatabase();
            var dt = new DataTable();
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string sql, MySqlParameter[] parameters = null)
        {
            ValidateXamppDatabase();
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int InsertAndGetId(string sql, MySqlParameter[] parameters = null)
        {
            ValidateXamppDatabase();
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return Convert.ToInt32(cmd.LastInsertedId);
                }
            }
        }

        public static object ExecuteScalar(string sql, MySqlParameter[] parameters = null)
        {
            ValidateXamppDatabase();
            using (var conn = GetConnection())
            {
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static MySqlParameter CreateParam(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        // One-time switch (stored in the settings table): owners that had NO tasks saved before this
        // version get the full task list once, so nobody is locked out by the change. After that,
        // an owner is treated exactly like staff - only the tasks assigned in Users apply.
        private const string OwnerSeedSettingKey = "owner_permissions_seeded";

        private static bool IsOwnerSeedDone()
        {
            try
            {
                var result = ExecuteScalar(
                    "SELECT COUNT(*) FROM settings WHERE setting_key=@key",
                    new[] { CreateParam("@key", OwnerSeedSettingKey) });
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
            }
            catch
            {
                // Cannot read or store the switch: do not seed, so an owner's choices are never overwritten.
                return true;
            }
        }

        private static void MarkOwnerSeedDone()
        {
            try
            {
                ExecuteNonQuery(
                    "INSERT INTO settings (setting_key, setting_value) VALUES (@key, '1') ON DUPLICATE KEY UPDATE setting_value='1'",
                    new[] { CreateParam("@key", OwnerSeedSettingKey) });
            }
            catch
            {
                // Ignore; the switch could not be saved.
            }
        }

        public static void EnsureUserTaskPermissionSchema()
        {
            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS user_permissions (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    user_id INT NOT NULL,
                    permission_key VARCHAR(64) NOT NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    UNIQUE KEY uq_user_permission (user_id, permission_key),
                    KEY idx_user_permission_user (user_id),
                    CONSTRAINT fk_user_permission_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

                var userColumns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users'");
                var hasSuffixColumn = false;
                foreach (DataRow row in userColumns.Rows)
                {
                    if (string.Equals(row["COLUMN_NAME"]?.ToString(), "suffix", StringComparison.OrdinalIgnoreCase))
                    {
                        hasSuffixColumn = true;
                        break;
                    }
                }

                if (!hasSuffixColumn)
                {
                    ExecuteNonQuery("ALTER TABLE users ADD COLUMN suffix VARCHAR(10) NULL");
                }

                bool ownerSeedDone = IsOwnerSeedDone();

                var users = ExecuteQuery("SELECT id, role FROM users");
                foreach (DataRow row in users.Rows)
                {
                    int userId = Convert.ToInt32(row["id"]);
                    string role = row["role"]?.ToString() ?? "";

                    bool isAdminRole = role.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase);
                    bool isOwnerRole = role.Equals(OwnerRole, StringComparison.OrdinalIgnoreCase);

                    // Admin: always has a full task list. Owner: only once (see OwnerSeedSettingKey).
                    if (!isAdminRole && !(isOwnerRole && !ownerSeedDone))
                        continue;

                    var savedCount = ExecuteScalar(
                        "SELECT COUNT(*) FROM user_permissions WHERE user_id=@id",
                        new[] { CreateParam("@id", userId) });

                    if (savedCount != null && savedCount != DBNull.Value && Convert.ToInt32(savedCount) > 0)
                        continue;

                    SaveUserPermissions(userId, DefaultPermissionSet);
                }

                if (!ownerSeedDone)
                    MarkOwnerSeedDone();
            }
            catch
            {
                // Ignore schema mismatches during startup; the app will continue to function with legacy role logic.
            }
        }

        public static string GetUserRole(int userId)
        {
            if (userId <= 0)
                return StaffRole;

            try
            {
                var row = ExecuteQuery(
                    "SELECT role FROM users WHERE id=@userId LIMIT 1",
                    new[] { CreateParam("@userId", userId) });

                if (row.Rows.Count == 0)
                    return StaffRole;

                var role = row.Rows[0]["role"]?.ToString() ?? string.Empty;
                if (role.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase))
                    return AdminPermission;
                if (role.Equals(OwnerRole, StringComparison.OrdinalIgnoreCase))
                    return OwnerRole;
                return StaffRole;
            }
            catch
            {
                return StaffRole;
            }
        }

        public static bool IsUserAdmin(int userId)
        {
            if (userId <= 0)
                return false;

            return GetUserRole(userId).Equals(AdminPermission, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsUserOwner(int userId)
        {
            if (userId <= 0)
                return false;

            return GetUserRole(userId).Equals(OwnerRole, StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsUserStaff(int userId)
        {
            if (userId <= 0)
                return false;

            return GetUserRole(userId).Equals(StaffRole, StringComparison.OrdinalIgnoreCase);
        }

        public static int GetRolePriority(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return 1;

            if (role.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase))
                return 3;

            if (role.Equals(OwnerRole, StringComparison.OrdinalIgnoreCase))
                return 2;

            return 1;
        }

        public static bool CanUserManageRole(int editorUserId, string targetRole)
        {
            if (editorUserId <= 0)
                return false;

            string editorRole = GetUserRole(editorUserId);
            string normalizedRole = string.IsNullOrWhiteSpace(targetRole) ? StaffRole : targetRole.Trim();

            int editorPriority = GetRolePriority(editorRole);
            int targetPriority = GetRolePriority(normalizedRole);

            return editorPriority >= targetPriority;
        }

        public static bool CanUserEditUser(int editorUserId, int targetUserId)
        {
            if (editorUserId <= 0 || targetUserId <= 0)
                return false;

            if (editorUserId == targetUserId)
                return true;

            string editorRole = GetUserRole(editorUserId);
            string targetRole = GetUserRole(targetUserId);

            return GetRolePriority(editorRole) >= GetRolePriority(targetRole);
        }

        public static List<string> GetUserPermissions(int userId, string role = "")
        {
            var permissions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var rows = ExecuteQuery(
                    "SELECT permission_key FROM user_permissions WHERE user_id=@userId ORDER BY permission_key",
                    new[] { CreateParam("@userId", userId) });

                foreach (DataRow row in rows.Rows)
                {
                    var value = row["permission_key"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        permissions.Add(value.Trim());
                }

                if (permissions.Count > 0)
                {
                    var ordered = permissions.OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
                    if (permissions.Any(p => p.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase)))
                    {
                        var mergedPermissions = new HashSet<string>(ordered, StringComparer.OrdinalIgnoreCase);
                        foreach (var permission in DefaultPermissionSet)
                            mergedPermissions.Add(permission);
                        return mergedPermissions.OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();
                    }

                    return ordered;
                }
            }
            catch
            {
                // Ignore missing schema until startup setup completes.
            }

            var normalizedRole = role ?? string.Empty;
            if (string.IsNullOrWhiteSpace(normalizedRole) && userId > 0)
            {
                try
                {
                    var userRoleRow = ExecuteQuery(
                        "SELECT role FROM users WHERE id=@userId LIMIT 1",
                        new[] { CreateParam("@userId", userId) });
                    if (userRoleRow.Rows.Count > 0)
                        normalizedRole = userRoleRow.Rows[0]["role"]?.ToString() ?? string.Empty;
                }
                catch
                {
                    normalizedRole = string.Empty;
                }
            }

            // Only ADMIN gets the full task list automatically.
            // Owner and Staff get exactly the tasks assigned to them in Users (none assigned = none).
            if (normalizedRole.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase))
                return DefaultPermissionSet.OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToList();

            return new List<string>();
        }

        public static void SyncUserRole(int userId, IEnumerable<string> permissions, string selectedRole)
        {
            if (userId <= 0)
                return;

            var permissionSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var permission in permissions ?? Enumerable.Empty<string>())
            {
                if (!string.IsNullOrWhiteSpace(permission))
                    permissionSet.Add(permission.Trim());
            }

            string normalizedRole = string.IsNullOrWhiteSpace(selectedRole) ? StaffRole : selectedRole.Trim();
            if (normalizedRole.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase))
            {
                normalizedRole = AdminPermission;
            }
            else if (normalizedRole.Equals(OwnerRole, StringComparison.OrdinalIgnoreCase))
            {
                normalizedRole = OwnerRole;
            }
            else
            {
                normalizedRole = StaffRole;
            }

            if (permissionSet.Any(p => p.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase)) && !normalizedRole.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase))
                normalizedRole = AdminPermission;

            ExecuteNonQuery(
                "UPDATE users SET role=@role WHERE id=@id",
                new[]
                {
                    CreateParam("@role", normalizedRole),
                    CreateParam("@id", userId)
                });
        }

        public static bool UserExists(int userId)
        {
            if (userId <= 0)
                return false;

            try
            {
                var rows = ExecuteQuery(
                    "SELECT 1 FROM users WHERE id=@userId LIMIT 1",
                    new[] { CreateParam("@userId", userId) });
                return rows.Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        public static void SaveUserPermissions(int userId, IEnumerable<string> permissions)
        {
            if (userId <= 0 || !UserExists(userId))
                return;

            ExecuteNonQuery(
                "DELETE up FROM user_permissions up LEFT JOIN users u ON u.id = up.user_id WHERE u.id IS NULL OR up.user_id=@userId",
                new[] { CreateParam("@userId", userId) });

            var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var permission in permissions ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(permission)) continue;
                selected.Add(permission.Trim());
            }

            foreach (var permission in selected.OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
            {
                ExecuteNonQuery(
                    "INSERT INTO user_permissions (user_id, permission_key) VALUES (@userId, @permission)",
                    new[]
                    {
                        CreateParam("@userId", userId),
                        CreateParam("@permission", permission)
                    });
            }
        }

        public static bool HasAnyPermission(IEnumerable<string> permissions, params string[] permissionKeys)
        {
            if (permissions == null)
                return false;

            var allowed = new HashSet<string>(permissions.Where(p => !string.IsNullOrWhiteSpace(p)), StringComparer.OrdinalIgnoreCase);
            if (allowed.Any(p => p.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            foreach (var key in permissionKeys ?? Enumerable.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(key))
                    continue;

                var normalizedKey = key.Trim();
                var permissionGroup = GetPermissionGroup(normalizedKey);
                if (permissionGroup.Any(groupPermission => allowed.Any(p => p.Equals(groupPermission.Trim(), StringComparison.OrdinalIgnoreCase))))
                    return true;
            }

            return false;
        }

        public static bool CanUserAccess(int userId, params string[] permissionKeys)
        {
            if (userId <= 0)
                return false;

            var permissions = GetUserPermissions(userId);
            if (permissions.Any(p => p.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            return HasAnyPermission(permissions, permissionKeys);
        }

        public static bool UserHasPermission(int userId, string permissionKey)
        {
            if (string.IsNullOrWhiteSpace(permissionKey))
                return false;

            var permissions = GetUserPermissions(userId);
            if (permissions.Any(p => p.Equals(AdminPermission, StringComparison.OrdinalIgnoreCase)))
                return true;

            return HasAnyPermission(permissions, permissionKey);
        }

        public static void EnsureSupplierProductColumns()
        {
            try
            {
                var columns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'supplier_products'");

                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in columns.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        existing.Add(row["COLUMN_NAME"].ToString());
                }

                if (!existing.Contains("delivery_note"))
                    ExecuteNonQuery("ALTER TABLE supplier_products ADD COLUMN delivery_note TEXT NULL");

                if (!existing.Contains("delivery_date"))
                    ExecuteNonQuery("ALTER TABLE supplier_products ADD COLUMN delivery_date DATE NULL");

                if (!existing.Contains("delivery_time"))
                    ExecuteNonQuery("ALTER TABLE supplier_products ADD COLUMN delivery_time TIME NULL");
            }
            catch
            {
                // Ignore schema mismatches during startup; the UI will continue to function with optional fields.
            }
        }

        public static void EnsureProductSchema()
        {
            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS products (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    sku VARCHAR(64) NOT NULL,
                    name VARCHAR(255) NOT NULL,
                    category_id INT NULL,
                    cost_price DECIMAL(10,2) NOT NULL DEFAULT 0,
                    selling_price DECIMAL(10,2) NOT NULL DEFAULT 0,
                    image_path VARCHAR(500) NULL,
                    is_active TINYINT(1) NOT NULL DEFAULT 1,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    UNIQUE KEY uq_products_sku (sku)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

                var columns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products'");

                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in columns.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        existing.Add(row["COLUMN_NAME"].ToString());
                }

                if (!existing.Contains("sku"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN sku VARCHAR(64) NOT NULL DEFAULT ''");
                if (!existing.Contains("name"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN name VARCHAR(255) NOT NULL DEFAULT ''");
                if (!existing.Contains("category_id"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN category_id INT NULL");
                if (!existing.Contains("cost_price"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN cost_price DECIMAL(10,2) NOT NULL DEFAULT 0");
                if (!existing.Contains("selling_price"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN selling_price DECIMAL(10,2) NOT NULL DEFAULT 0");
                if (!existing.Contains("image_path"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN image_path VARCHAR(500) NULL");
                if (!existing.Contains("is_active"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN is_active TINYINT(1) NOT NULL DEFAULT 1");
                if (!existing.Contains("created_at"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP");
                if (!existing.Contains("updated_at"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

                ExecuteNonQuery(@"ALTER TABLE products
                    ADD UNIQUE INDEX uq_products_sku (sku)");
            }
            catch
            {
                // Ignore schema mismatches during startup; the app will still generate and use SKUs when the table is available.
            }
        }

        /// <summary>
        /// Adds the products.is_deleted column used for SOFT delete.
        /// Archived  = is_active 0, is_deleted 0
        /// Deleted   = is_active 0, is_deleted 1   (row is still in the database, so it can be restored)
        /// Soft-deleted products stay hidden everywhere else because those screens only read is_active = 1.
        /// </summary>
        public static void EnsureProductSoftDeleteSchema()
        {
            var col = ExecuteScalar(
                @"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS
                  WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products' AND COLUMN_NAME = 'is_deleted'");

            if (col == null || col == DBNull.Value || Convert.ToInt32(col) == 0)
            {
                ExecuteNonQuery("ALTER TABLE products ADD COLUMN is_deleted TINYINT(1) NOT NULL DEFAULT 0");
                ExecuteNonQuery("ALTER TABLE products ADD COLUMN deleted_at DATETIME NULL");
            }
        }

        public static void EnsureProductImageSchema()
        {
            try
            {
                var columns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products'");

                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in columns.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        existing.Add(row["COLUMN_NAME"].ToString());
                }

                if (!existing.Contains("image_path"))
                    ExecuteNonQuery("ALTER TABLE products ADD COLUMN image_path VARCHAR(500) NULL");
            }
            catch
            {
                // Ignore schema mismatches during startup; product images are optional.
            }
        }

        /// <summary>
        /// Lets a product be permanently deleted without losing sales history.
        /// sale_items already stores product_name, unit_price and line_total, so the sale rows
        /// stay intact; only the link to the deleted product becomes NULL (ON DELETE SET NULL).
        /// Safe to call many times.
        /// </summary>
        public static void EnsureSaleItemsKeepHistorySchema()
        {
            try
            {
                // Already converted? (FK to products with DELETE_RULE = SET NULL)
                var rules = ExecuteQuery(
                    @"SELECT rc.CONSTRAINT_NAME, rc.DELETE_RULE
                      FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc
                      WHERE rc.CONSTRAINT_SCHEMA = DATABASE()
                        AND rc.TABLE_NAME = 'sale_items'
                        AND rc.REFERENCED_TABLE_NAME = 'products'");

                bool alreadyOk = false;
                var oldNames = new List<string>();
                foreach (DataRow r in rules.Rows)
                {
                    string rule = Convert.ToString(r["DELETE_RULE"]);
                    if (string.Equals(rule, "SET NULL", StringComparison.OrdinalIgnoreCase))
                        alreadyOk = true;
                    else
                        oldNames.Add(Convert.ToString(r["CONSTRAINT_NAME"]));
                }

                if (alreadyOk && oldNames.Count == 0)
                    return;

                foreach (string name in oldNames)
                    ExecuteNonQuery("ALTER TABLE sale_items DROP FOREIGN KEY `" + name + "`");

                ExecuteNonQuery("ALTER TABLE sale_items MODIFY COLUMN product_id INT(11) NULL");

                if (!alreadyOk)
                {
                    ExecuteNonQuery(@"ALTER TABLE sale_items
                        ADD CONSTRAINT fk_sale_items_product
                        FOREIGN KEY (product_id) REFERENCES products (id) ON DELETE SET NULL");
                }
            }
            catch
            {
                // Ignore at startup; the delete handler reports a clear error if this could not be applied.
            }
        }

        public static void EnsureProductSizeSchema()
        {
            try
            {
                var saleItemColumns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'sale_items'");
                var saleItemExisting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in saleItemColumns.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        saleItemExisting.Add(row["COLUMN_NAME"].ToString());
                }

                if (!saleItemExisting.Contains("size"))
                    ExecuteNonQuery("ALTER TABLE sale_items ADD COLUMN size VARCHAR(30) NULL");

                var stockMovementColumns = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'stock_movements'");
                var stockMovementExisting = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in stockMovementColumns.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        stockMovementExisting.Add(row["COLUMN_NAME"].ToString());
                }

                if (!stockMovementExisting.Contains("size"))
                    ExecuteNonQuery("ALTER TABLE stock_movements ADD COLUMN size VARCHAR(30) NULL");
            }
            catch
            {
                // Ignore schema mismatches during startup; inventory size tracking lives on stock movements and sale items.
            }
        }

        /// <summary>Adds the columns used by Inventory Returns. Safe to call many times.</summary>
        public static void EnsureStockReturnSchema()
        {
            if (_returnSchemaReady)
                return;

            var cols = ExecuteQuery(
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'stock_movements'");
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in cols.Rows)
            {
                if (row["COLUMN_NAME"] != null)
                    existing.Add(row["COLUMN_NAME"].ToString());
            }

            if (!existing.Contains("is_return"))
                ExecuteNonQuery("ALTER TABLE stock_movements ADD COLUMN is_return TINYINT(1) NOT NULL DEFAULT 0");

            if (!existing.Contains("receipt_image"))
                ExecuteNonQuery("ALTER TABLE stock_movements ADD COLUMN receipt_image VARCHAR(500) NULL");

            _returnSchemaReady = true;
        }

        public static void EnsureAttendanceSchema()
        {
            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS attendance_logs (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    user_id INT NOT NULL,
                    time_in DATETIME NULL,
                    time_out DATETIME NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    updated_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
                    KEY idx_attendance_user (user_id),
                    KEY idx_attendance_time_in (time_in),
                    KEY idx_attendance_time_out (time_out),
                    CONSTRAINT fk_attendance_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
            }
            catch
            {
                // Ignore schema mismatches during startup; attendance logging can continue when the DB is ready.
            }
        }

        public static void EnsureUserActivitySchema()
        {
            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS user_activities (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    user_id INT NOT NULL,
                    action VARCHAR(200) NOT NULL,
                    details TEXT NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    KEY idx_user_activity_user (user_id),
                    KEY idx_user_activity_created (created_at),
                    CONSTRAINT fk_user_activity_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");
            }
            catch
            {
                // Ignore schema mismatches during startup; activity tracking will continue when the DB is ready.
            }
        }

        public static void LogUserActivity(int userId, string action, string details = "")
        {
            if (userId <= 0 || string.IsNullOrWhiteSpace(action))
                return;

            try
            {
                EnsureUserActivitySchema();
                ExecuteNonQuery(
                    "INSERT INTO user_activities (user_id, action, details) VALUES (@userId, @action, @details)",
                    new[]
                    {
                        CreateParam("@userId", userId),
                        CreateParam("@action", action.Trim()),
                        CreateParam("@details", details ?? string.Empty)
                    });
            }
            catch
            {
                // Ignore activity logging failures so the main workflow keeps running.
            }
        }

        public static bool IsUserClockedIn(int userId)
        {
            if (userId <= 0)
                return false;

            var rows = ExecuteQuery(
                "SELECT id FROM attendance_logs WHERE user_id=@userId AND time_out IS NULL ORDER BY time_in DESC LIMIT 1",
                new[] { CreateParam("@userId", userId) });

            return rows.Rows.Count > 0;
        }

        public static DateTime? GetLastClockInTime(int userId)
        {
            if (userId <= 0)
                return null;

            var rows = ExecuteQuery(
                "SELECT time_in FROM attendance_logs WHERE user_id=@userId ORDER BY time_in DESC LIMIT 1",
                new[] { CreateParam("@userId", userId) });

            if (rows.Rows.Count == 0 || rows.Rows[0]["time_in"] == DBNull.Value)
                return null;

            return Convert.ToDateTime(rows.Rows[0]["time_in"]);
        }

        public static string GetCurrentAttendanceStatus(int userId)
        {
            if (IsUserClockedIn(userId))
            {
                var lastIn = GetLastClockInTime(userId);
                return lastIn.HasValue ? $"Clocked in at {lastIn.Value:MMM dd, yyyy h:mm tt}" : "Clocked in";
            }

            return "Clocked out";
        }

        public static bool UserHasAssignedPosAccess(int userId)
        {
            if (userId <= 0)
                return false;

            return UserHasPermission(userId, PosPermission) || IsUserAdmin(userId);
        }

        public static bool ClockInUser(int userId)
        {
            if (userId <= 0 || IsUserClockedIn(userId))
                return false;

            ExecuteNonQuery(
                "INSERT INTO attendance_logs (user_id, time_in) VALUES (@userId, @timeIn)",
                new[]
                {
                    CreateParam("@userId", userId),
                    CreateParam("@timeIn", DateTime.Now)
                });
            return true;
        }

        public static bool ClockOutUser(int userId, bool resetCashOnHand = false)
        {
            if (userId <= 0)
                return false;

            bool hadActiveSession = false;
            var rows = ExecuteQuery(
                "SELECT id FROM attendance_logs WHERE user_id=@userId AND time_out IS NULL ORDER BY time_in DESC LIMIT 1",
                new[] { CreateParam("@userId", userId) });

            if (rows.Rows.Count > 0)
            {
                hadActiveSession = true;
                int logId = Convert.ToInt32(rows.Rows[0]["id"]);
                ExecuteNonQuery(
                    "UPDATE attendance_logs SET time_out=@timeOut WHERE id=@id AND time_out IS NULL",
                    new[]
                    {
                        CreateParam("@timeOut", DateTime.Now),
                        CreateParam("@id", logId)
                    });
            }

            // Cash on hand is reset only on a manual Time Out AND only outside store hours
            // (after 10:00 PM / before 7:00 AM). Logout never resets it.
            if (resetCashOnHand && IsAfterStoreHours(DateTime.Now))
            {
                ResetCashOnHandWithLog(userId, "Closing Reset");
            }

            return hadActiveSession || resetCashOnHand;
        }

        public static DataTable GetAttendanceReport(DateTime from, DateTime to)
        {
            return ExecuteQuery(
                @"SELECT u.full_name AS 'Staff',
                           DATE(a.time_in) AS 'Date',
                           a.time_in AS 'Time In',
                           a.time_out AS 'Time Out',
                           CASE WHEN a.time_in IS NOT NULL AND a.time_out IS NOT NULL
                                THEN TIMEDIFF(a.time_out, a.time_in)
                                ELSE 'Not yet timed out' END AS 'Hours Worked'
                    FROM attendance_logs a
                    INNER JOIN users u ON u.id = a.user_id
                    WHERE a.time_in IS NOT NULL
                      AND DATE(a.time_in) BETWEEN @from AND @to
                    ORDER BY a.time_in DESC",
                new[]
                {
                    CreateParam("@from", from.ToString("yyyy-MM-dd")),
                    CreateParam("@to", to.ToString("yyyy-MM-dd"))
                });
        }

        public static string GenerateSKU()
        {
            for (int attempt = 0; attempt < 10; attempt++)
            {
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                int random = new Random().Next(1000, 9999);
                string sku = $"PROD-{timestamp}-{random}";

                try
                {
                    var result = ExecuteScalar(
                        "SELECT COUNT(*) FROM products WHERE sku=@sku",
                        new[] { CreateParam("@sku", sku) });

                    if (result == null || Convert.ToInt32(result) == 0)
                        return sku;
                }
                catch
                {
                    // If the products table or SKU column is unavailable, fall back to a generated ID instead of failing.
                    return sku;
                }
            }

            string fallbackTimestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            return $"PROD-{fallbackTimestamp}";
        }

        /// <summary>
        /// Hash a password using SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        public static string GenerateReferenceNo()
        {
            // Generate unique Reference No: REF-yyyyMMddHHmmss-xxxx (where xxxx is random 4 digits)
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string random = new Random().Next(1000, 9999).ToString();
            string refNo = $"REF-{timestamp}-{random}";

            // Check if Reference No is unique, if not regenerate
            object result = ExecuteScalar("SELECT COUNT(*) FROM stock_movements WHERE reference_no=@refNo",
                new[] { CreateParam("@refNo", refNo) });

            if (result != null && Convert.ToInt32(result) > 0)
            {
                // Reference No exists, regenerate
                return GenerateReferenceNo();
            }

            return refNo;
        }


        /// <summary>
        /// Update user's password and clear force_password_change flag
        /// </summary>
        public static bool UpdateUserPassword(int userId, string newPasswordHash)
        {
            try
            {
                int result = ExecuteNonQuery(
                    "UPDATE users SET password_hash=@pwd, force_password_change=0 WHERE id=@id",
                    new[] {
                        CreateParam("@pwd", newPasswordHash),
                        CreateParam("@id", userId)
                    });
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Check if a user needs to change password on first login
        /// </summary>
        public static bool RequiresPasswordChange(int userId)
        {
            try
            {
                object result = ExecuteScalar(
                    "SELECT force_password_change FROM users WHERE id=@id",
                    new[] { CreateParam("@id", userId) });
                return result != null && Convert.ToInt32(result) == 1;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Set force_password_change flag for a user
        /// </summary>
        public static bool SetForcePasswordChange(int userId, bool force)
        {
            try
            {
                int result = ExecuteNonQuery(
                    "UPDATE users SET force_password_change=@force WHERE id=@id",
                    new[] {
                        CreateParam("@force", force ? 1 : 0),
                        CreateParam("@id", userId)
                    });
                return result > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get current cash on hand from settings
        /// </summary>
        public static decimal GetCashOnHand()
        {
            try
            {
                object result = ExecuteScalar(
                    "SELECT COALESCE(setting_value, '0') FROM settings WHERE setting_key='cash_on_hand'");
                if (result != null && decimal.TryParse(result.ToString(), out decimal amount))
                    return amount;
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Update cash on hand amount
        /// </summary>
        public static bool UpdateCashOnHand(decimal amount)
        {
            try
            {
                // Ensure amount is not negative
                if (amount < 0) amount = 0;

                // Check if setting exists
                object exists = ExecuteScalar(
                    "SELECT COUNT(*) FROM settings WHERE setting_key='cash_on_hand'");

                if (exists != null && Convert.ToInt32(exists) > 0)
                {
                    // Update existing
                    int result = ExecuteNonQuery(
                        "UPDATE settings SET setting_value=@val WHERE setting_key='cash_on_hand'",
                        new[] { CreateParam("@val", amount.ToString("F2")) });
                    return result > 0;
                }
                else
                {
                    // Insert new
                    int result = ExecuteNonQuery(
                        "INSERT INTO settings (setting_key, setting_value) VALUES ('cash_on_hand', @val)",
                        new[] { CreateParam("@val", amount.ToString("F2")) });
                    return result > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Add cash to on hand amount
        /// </summary>
        public static bool AddCashOnHand(decimal amount)
        {
            try
            {
                if (amount < 0) return false;
                decimal current = GetCashOnHand();
                return UpdateCashOnHand(current + amount);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Deduct cash from on hand amount (for change given)
        /// </summary>
        public static bool DeductCashOnHand(decimal amount)
        {
            try
            {
                decimal current = GetCashOnHand();
                if (current - amount < 0) return false; // Insufficient cash
                return UpdateCashOnHand(current - amount);
            }
            catch
            {
                return false;
            }
        }

        // ===== Store hours + cash on hand history =====
        public static readonly TimeSpan StoreOpenTime = new TimeSpan(7, 0, 0);    // 7:00 AM
        public static readonly TimeSpan StoreCloseTime = new TimeSpan(22, 0, 0);   // 10:00 PM

        public static bool IsAfterStoreHours(DateTime now)
        {
            TimeSpan t = now.TimeOfDay;
            return t >= StoreCloseTime || t < StoreOpenTime;
        }

        private static bool _cashLogSchemaReady;

        public static void EnsureCashLogSchema()
        {
            if (_cashLogSchemaReady)
                return;

            try
            {
                ExecuteNonQuery(@"CREATE TABLE IF NOT EXISTS cash_on_hand_logs (
                    id INT AUTO_INCREMENT PRIMARY KEY,
                    user_id INT NULL,
                    action VARCHAR(50) NOT NULL,
                    invoice_no VARCHAR(50) NULL,
                    amount_before DECIMAL(12,2) NOT NULL DEFAULT 0,
                    cash_change DECIMAL(12,2) NOT NULL DEFAULT 0,
                    amount_after DECIMAL(12,2) NOT NULL DEFAULT 0,
                    sale_amount DECIMAL(12,2) NOT NULL DEFAULT 0,
                    sales_total DECIMAL(12,2) NOT NULL DEFAULT 0,
                    note VARCHAR(500) NULL,
                    created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    KEY idx_cashlog_created (created_at)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

                // Upgrade tables created by older versions of the app.
                var cols = ExecuteQuery(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'cash_on_hand_logs'");
                var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (DataRow row in cols.Rows)
                {
                    if (row["COLUMN_NAME"] != null)
                        existing.Add(row["COLUMN_NAME"].ToString());
                }

                if (!existing.Contains("invoice_no"))
                    ExecuteNonQuery("ALTER TABLE cash_on_hand_logs ADD COLUMN invoice_no VARCHAR(50) NULL AFTER action");

                if (!existing.Contains("cash_change"))
                {
                    ExecuteNonQuery("ALTER TABLE cash_on_hand_logs ADD COLUMN cash_change DECIMAL(12,2) NOT NULL DEFAULT 0 AFTER amount_before");
                    // Old rows: the amount added/deducted is simply After - Before.
                    ExecuteNonQuery("UPDATE cash_on_hand_logs SET cash_change = amount_after - amount_before");
                }

                if (!existing.Contains("sale_amount"))
                    ExecuteNonQuery("ALTER TABLE cash_on_hand_logs ADD COLUMN sale_amount DECIMAL(12,2) NOT NULL DEFAULT 0 AFTER amount_after");

                _cashLogSchemaReady = true;
            }
            catch
            {
                // Logging must never break the main workflow.
            }
        }

        /// <summary>
        /// Writes one row to the Cash on Hand log.
        ///   before / after : drawer amount around this movement (cash +/- is worked out as After - Before)
        ///   saleAmount     : the sale total this row belongs to (e.g. +2500 for one checkout), 0 for non-sale rows
        ///   invoiceNo      : invoice the row belongs to (sales only)
        /// "Sales That Day" is always the running total of all sales for the current business day.
        /// </summary>
        public static void LogCashOnHandChange(int userId, string action, decimal before, decimal after,
            string note = null, decimal saleAmount = 0m, string invoiceNo = null)
        {
            try
            {
                EnsureCashLogSchema();

                // Sales total of the current business day (before 7 AM still counts as the previous day).
                // Sales are kept in their own table and are never touched by a cash on hand reset.
                DateTime now = DateTime.Now;
                DateTime businessDate = now.TimeOfDay < StoreOpenTime ? now.Date.AddDays(-1) : now.Date;

                object sales = ExecuteScalar(
                    "SELECT COALESCE(SUM(total_amount),0) FROM sales WHERE DATE(created_at)=@d",
                    new[] { CreateParam("@d", businessDate.ToString("yyyy-MM-dd")) });
                decimal salesTotal = (sales == null || sales == DBNull.Value) ? 0m : Convert.ToDecimal(sales);

                object userValue = userId > 0 ? (object)userId : DBNull.Value;
                object noteValue = string.IsNullOrWhiteSpace(note) ? (object)DBNull.Value : note;

                try
                {
                    ExecuteNonQuery(
                        @"INSERT INTO cash_on_hand_logs
                              (user_id, action, invoice_no, amount_before, cash_change, amount_after, sale_amount, sales_total, note)
                          VALUES (@u, @a, @inv, @b, @chg, @af, @sale, @s, @n)",
                        new[]
                        {
                            CreateParam("@u", userValue),
                            CreateParam("@a", action),
                            CreateParam("@inv", string.IsNullOrWhiteSpace(invoiceNo) ? (object)DBNull.Value : invoiceNo),
                            CreateParam("@b", before),
                            CreateParam("@chg", after - before),
                            CreateParam("@af", after),
                            CreateParam("@sale", saleAmount),
                            CreateParam("@s", salesTotal),
                            CreateParam("@n", noteValue)
                        });
                }
                catch
                {
                    // New columns missing (could not be migrated): fall back to the old row layout so nothing is lost.
                    ExecuteNonQuery(
                        @"INSERT INTO cash_on_hand_logs (user_id, action, amount_before, amount_after, sales_total, note)
                          VALUES (@u, @a, @b, @af, @s, @n)",
                        new[]
                        {
                            CreateParam("@u", userValue),
                            CreateParam("@a", action),
                            CreateParam("@b", before),
                            CreateParam("@af", after),
                            CreateParam("@s", salesTotal),
                            CreateParam("@n", noteValue)
                        });
                }
            }
            catch
            {
            }
        }

        /// <summary>
        /// Call right after a sale is saved. Updates the drawer and writes the log:
        ///   Cash payment   -> row 1 "Sale - Cash Received"  (+ amount paid, with this sale's total)
        ///                     row 2 "Change Given"          (- change, only if there is change)
        ///                     net effect on Cash on Hand = + sale total
        ///   Other payments -> one row "Sale - E-wallet" etc. (drawer unchanged, sale still recorded)
        /// </summary>
        public static void RecordSaleCashMovement(int userId, string invoiceNo, decimal total, decimal paid,
            decimal change, string paymentMethod, bool isCashPayment)
        {
            try
            {
                decimal before = GetCashOnHand();

                if (isCashPayment)
                {
                    decimal afterPaid = before + paid;
                    decimal after = afterPaid - change;

                    UpdateCashOnHand(after);

                    LogCashOnHandChange(userId, "Sale - Cash Received", before, afterPaid,
                        "Customer paid \u20B1 " + paid.ToString("N2") + " for " + invoiceNo + ".",
                        total, invoiceNo);

                    if (change > 0m)
                    {
                        LogCashOnHandChange(userId, "Change Given", afterPaid, after,
                            "Change returned to customer for " + invoiceNo + ".",
                            0m, invoiceNo);
                    }
                }
                else
                {
                    string method = string.IsNullOrWhiteSpace(paymentMethod) ? "Other" : paymentMethod.Trim();
                    LogCashOnHandChange(userId, "Sale - " + method, before, before,
                        method + " payment for " + invoiceNo + " (no cash in the drawer).",
                        total, invoiceNo);
                }
            }
            catch
            {
                // Sale is already saved; never let cash logging break checkout.
            }
        }

        public static bool ResetCashOnHandWithLog(int userId, string action = "Closing Reset", string note = null)
        {
            decimal before = GetCashOnHand();
            bool ok = UpdateCashOnHand(0m);
            if (ok || before == 0m)
            {
                LogCashOnHandChange(userId, action, before, 0m,
                    note ?? "Reset to 0 on Time Out outside store hours (7:00 AM - 10:00 PM).");
            }
            return ok;
        }   

    }
}
