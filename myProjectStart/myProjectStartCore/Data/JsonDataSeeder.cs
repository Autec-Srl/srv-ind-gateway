using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace myProjectStartCore.Data
{
    /// <summary>
    /// Seeds the SQLite database from per-table JSON files in the SQL/ folder.
    /// Each file is named {TableName}.json and contains an array of row objects.
    /// Replaces the old SQL-parsing approach for easier data management.
    /// </summary>
    public static class JsonDataSeeder
    {
        private static readonly string[] TableOrder =
        {
            "AppLanguage",
            "AppRole",
            "AppCompany",
            "App",
            "AppSettings",
            "AppSettingsUser",
            "AppMenu",
            "AppUser",
            "AppMenuDetail",
            "AppText",
            "AppTable",
            "AppTableRow",
            "AppUserRole",
            "AppUserSettings",
            "s_EmailTemplateType",
            "s_EmailTemplateField",
            "AppEmailTemplate",
            "AppSqlQuery",
            "s_DocumentStatus",
            "s_EntityType",
            "AppDocument"
        };

        public static void Seed(AppDbContext context, string contentRootPath)
        {
            var sqlFolder = Path.Combine(contentRootPath, "SQL");
            var connStr = context.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return;

            using var conn = new SqliteConnection(connStr);
            conn.Open();

            Execute(conn, "PRAGMA foreign_keys = OFF");

            foreach (var tableName in TableOrder)
            {
                var jsonPath = Path.Combine(sqlFolder, $"{tableName}.json");
                if (!File.Exists(jsonPath))
                    continue;

                SeedTable(conn, tableName, jsonPath);
            }

            Execute(conn, "PRAGMA foreign_keys = ON");
        }

        private static void SeedTable(SqliteConnection conn, string tableName, string jsonPath)
        {
            var json = File.ReadAllText(jsonPath);
            var rows = JsonSerializer.Deserialize<List<Dictionary<string, JsonElement>>>(json);
            if (rows == null || rows.Count == 0)
                return;

            foreach (var row in rows)
            {
                var columns = row.Keys.ToList();
                var colList = string.Join(", ", columns.Select(c => $"\"{c}\""));
                var paramList = string.Join(", ", columns.Select((_, i) => $"@p{i}"));
                var sql = $"INSERT OR IGNORE INTO \"{tableName}\" ({colList}) VALUES ({paramList})";

                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.CommandTimeout = 60;

                for (int i = 0; i < columns.Count; i++)
                    cmd.Parameters.AddWithValue($"@p{i}", ConvertValue(row[columns[i]]));

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqliteException ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"[JsonDataSeeder] Skipping row in {tableName} (error {ex.SqliteErrorCode}): {ex.Message}");
                }
            }

            System.Diagnostics.Debug.WriteLine($"[JsonDataSeeder] Seeded {rows.Count} row(s) into {tableName}");
        }

        private static object ConvertValue(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.String => element.GetString()!,
                JsonValueKind.Number => element.TryGetInt64(out var l) ? (object)l : element.GetDouble(),
                JsonValueKind.True => 1L,
                JsonValueKind.False => 0L,
                JsonValueKind.Null => DBNull.Value,
                JsonValueKind.Undefined => DBNull.Value,
                _ => element.ToString()
            };
        }

        private static void Execute(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
