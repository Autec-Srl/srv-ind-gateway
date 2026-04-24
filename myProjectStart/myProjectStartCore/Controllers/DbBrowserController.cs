using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using myProjectStartCore.AppsCore;
using myProjectStartCore.Data;
using myProjectStartCore.Models;
using myProjectStartCore.ViewModels;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace myProjectStartCore.Controllers
{
    [CodeAuthorize(Role.ADMIN)]
    public class DbBrowserController : Controller
    {
        private readonly AppDbContext _db;
        private const int MaxPageSize = 100;

        public DbBrowserController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string? table, string? search, int page = 1)
        {
            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return View(new DbBrowserViewModel());

            var model = new DbBrowserViewModel
            {
                PageIndex = Math.Max(1, page),
                PageSize = MaxPageSize,
                Search = search
            };

            model.Tables = GetTableNames(connStr);

            if (string.IsNullOrEmpty(table) || !model.Tables.Contains(table))
            {
                model.SelectedTable = model.Tables.FirstOrDefault();
                table = model.SelectedTable;
            }
            else
            {
                model.SelectedTable = table;
            }

            if (!string.IsNullOrEmpty(table))
            {
                model.ColumnInfo = GetColumnInfo(connStr, table);
                var (rows, total) = GetTableData(connStr, table, model.Columns, search, model.PageIndex, MaxPageSize);
                model.Rows = rows;
                model.TotalCount = total;
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult GetRow(string table, string pkJson)
        {
            if (string.IsNullOrEmpty(table) || string.IsNullOrEmpty(pkJson))
                return Json(new { success = false, message = "Invalid parameters." });

            Dictionary<string, string?>? pkValues;
            try { pkValues = JsonSerializer.Deserialize<Dictionary<string, string?>>(pkJson); }
            catch { return Json(new { success = false, message = "Invalid PK format." }); }
            if (pkValues == null || pkValues.Count == 0)
                return Json(new { success = false, message = "No PK values provided." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            var tables = GetTableNames(connStr);
            if (!tables.Contains(table))
                return Json(new { success = false, message = "Table not found." });

            var columnInfo = GetColumnInfo(connStr, table);
            EnrichWithModelMetadata(columnInfo, table);
            foreach (var kv in pkValues)
                if (!columnInfo.Any(c => c.Name == kv.Key && c.IsPrimaryKey))
                    return Json(new { success = false, message = $"'{kv.Key}' is not a PK column." });

            using var conn = new SqliteConnection(connStr);
            conn.Open();
            var cmd = conn.CreateCommand();
            var whereParts = pkValues.Select((kv, i) => $"\"{EscapeIdentifier(kv.Key)}\" = @pk{i}").ToList();
            cmd.CommandText = $"SELECT * FROM \"{EscapeIdentifier(table)}\" WHERE {string.Join(" AND ", whereParts)} LIMIT 1";
            var pkIdx = 0;
            foreach (var kv in pkValues)
                cmd.Parameters.AddWithValue($"@pk{pkIdx++}", (object?)kv.Value ?? DBNull.Value);

            var row = new Dictionary<string, object?>();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                for (var i = 0; i < reader.FieldCount; i++)
                    row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }

            return Json(new
            {
                success = true,
                table,
                pkJson,
                columns = columnInfo.Select(c => new { c.Name, c.Type, c.IsPrimaryKey, c.NotNull, c.MaxLength, c.ClrTypeName }),
                values = row
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveRow(string table, string pkJson, string valuesJson)
        {
            if (string.IsNullOrEmpty(table) || string.IsNullOrEmpty(pkJson) || string.IsNullOrEmpty(valuesJson))
                return Json(new { success = false, message = "Invalid parameters." });

            Dictionary<string, string?>? pkValues;
            try { pkValues = JsonSerializer.Deserialize<Dictionary<string, string?>>(pkJson); }
            catch { return Json(new { success = false, message = "Invalid PK format." }); }
            if (pkValues == null || pkValues.Count == 0)
                return Json(new { success = false, message = "No PK values provided." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            var tables = GetTableNames(connStr);
            if (!tables.Contains(table))
                return Json(new { success = false, message = "Table not found." });

            var columnInfo = GetColumnInfo(connStr, table);
            foreach (var kv in pkValues)
                if (!columnInfo.Any(c => c.Name == kv.Key && c.IsPrimaryKey))
                    return Json(new { success = false, message = $"'{kv.Key}' is not a PK column." });

            Dictionary<string, string?>? values;
            try { values = JsonSerializer.Deserialize<Dictionary<string, string?>>(valuesJson); }
            catch { return Json(new { success = false, message = "Invalid values format." }); }

            if (values == null || values.Count == 0)
                return Json(new { success = false, message = "No values provided." });

            var columnsToUpdate = columnInfo
                .Where(c => !c.IsPrimaryKey && values.ContainsKey(c.Name))
                .ToList();

            if (columnsToUpdate.Count == 0)
                return Json(new { success = false, message = "No updatable columns found." });

            var setClauses = columnsToUpdate.Select((c, i) => $"\"{EscapeIdentifier(c.Name)}\" = @v{i}");
            var whereParts = pkValues.Select((kv, i) => $"\"{EscapeIdentifier(kv.Key)}\" = @pk{i}").ToList();
            var sql = $"UPDATE \"{EscapeIdentifier(table)}\" SET {string.Join(", ", setClauses)} WHERE {string.Join(" AND ", whereParts)}";

            try
            {
                using var conn = new SqliteConnection(connStr);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                var pkIdx = 0;
                foreach (var kv in pkValues)
                    cmd.Parameters.AddWithValue($"@pk{pkIdx++}", (object?)kv.Value ?? DBNull.Value);
                for (var i = 0; i < columnsToUpdate.Count; i++)
                {
                    var colName = columnsToUpdate[i].Name;
                    var val = values.TryGetValue(colName, out var v) ? v : null;
                    cmd.Parameters.AddWithValue($"@v{i}", (object?)val ?? DBNull.Value);
                }
                var affected = cmd.ExecuteNonQuery();
                return Json(new { success = true, message = $"{affected} row(s) updated successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetColumns(string table)
        {
            if (string.IsNullOrEmpty(table))
                return Json(new { success = false, message = "Invalid parameters." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            var tables = GetTableNames(connStr);
            if (!tables.Contains(table))
                return Json(new { success = false, message = "Table not found." });

            var columnInfo = GetColumnInfo(connStr, table);
            EnrichWithModelMetadata(columnInfo, table);
            return Json(new
            {
                success = true,
                table,
                columns = columnInfo.Select(c => new { c.Name, c.Type, c.IsPrimaryKey, c.NotNull, c.MaxLength, c.ClrTypeName })
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateRow(string table, string valuesJson)
        {
            if (string.IsNullOrEmpty(table) || string.IsNullOrEmpty(valuesJson))
                return Json(new { success = false, message = "Invalid parameters." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            var tables = GetTableNames(connStr);
            if (!tables.Contains(table))
                return Json(new { success = false, message = "Table not found." });

            Dictionary<string, string?>? values;
            try { values = JsonSerializer.Deserialize<Dictionary<string, string?>>(valuesJson); }
            catch { return Json(new { success = false, message = "Invalid values format." }); }

            if (values == null || values.Count == 0)
                return Json(new { success = false, message = "No values provided." });

            var columnInfo = GetColumnInfo(connStr, table);

            // Include non-PK columns + string PK columns (i.e. not auto-integer PK)
            var columnsToInsert = columnInfo
                .Where(c => values.ContainsKey(c.Name) &&
                            (!c.IsPrimaryKey || !c.Type.Trim().Equals("INTEGER", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            if (columnsToInsert.Count == 0)
                return Json(new { success = false, message = "No insertable columns found." });

            var colNames = string.Join(", ", columnsToInsert.Select(c => $"\"{EscapeIdentifier(c.Name)}\""));
            var paramNames = string.Join(", ", columnsToInsert.Select((_, i) => $"@v{i}"));
            var sql = $"INSERT INTO \"{EscapeIdentifier(table)}\" ({colNames}) VALUES ({paramNames})";

            try
            {
                using var conn = new SqliteConnection(connStr);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                for (var i = 0; i < columnsToInsert.Count; i++)
                {
                    var val = values.TryGetValue(columnsToInsert[i].Name, out var v) ? v : null;
                    cmd.Parameters.AddWithValue($"@v{i}", (object?)val ?? DBNull.Value);
                }
                cmd.ExecuteNonQuery();
                return Json(new { success = true, message = "Row inserted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteRow(string table, string pkJson)
        {
            if (string.IsNullOrEmpty(table) || string.IsNullOrEmpty(pkJson))
                return Json(new { success = false, message = "Invalid parameters." });

            Dictionary<string, string?>? pkValues;
            try { pkValues = JsonSerializer.Deserialize<Dictionary<string, string?>>(pkJson); }
            catch { return Json(new { success = false, message = "Invalid PK format." }); }
            if (pkValues == null || pkValues.Count == 0)
                return Json(new { success = false, message = "No PK values provided." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            var tables = GetTableNames(connStr);
            if (!tables.Contains(table))
                return Json(new { success = false, message = "Table not found." });

            var columnInfo = GetColumnInfo(connStr, table);
            foreach (var kv in pkValues)
                if (!columnInfo.Any(c => c.Name == kv.Key && c.IsPrimaryKey))
                    return Json(new { success = false, message = $"'{kv.Key}' is not a PK column." });

            var whereParts = pkValues.Select((kv, i) => $"\"{EscapeIdentifier(kv.Key)}\" = @pk{i}").ToList();
            var sql = $"DELETE FROM \"{EscapeIdentifier(table)}\" WHERE {string.Join(" AND ", whereParts)}";

            try
            {
                using var conn = new SqliteConnection(connStr);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                var pkIdx = 0;
                foreach (var kv in pkValues)
                    cmd.Parameters.AddWithValue($"@pk{pkIdx++}", (object?)kv.Value ?? DBNull.Value);
                var affected = cmd.ExecuteNonQuery();
                return Json(new { success = true, message = $"{affected} row(s) deleted." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RunSql(string sql)
        {
            if (string.IsNullOrEmpty(sql?.Trim()))
                return Json(new { success = false, message = "SQL query is empty." });

            var trimmedSql = sql.Trim();
            var upperSql = trimmedSql.ToUpperInvariant();

            var allowedPrefixes = new[] { "SELECT", "INSERT", "UPDATE" };
            if (!allowedPrefixes.Any(p => Regex.IsMatch(upperSql, $@"^\s*{p}\b")))
                return Json(new { success = false, message = "Only SELECT, INSERT, and UPDATE statements are allowed." });

            var blockedWords = new[] { "DELETE", "TRUNCATE", "DROP", "ALTER", "ATTACH", "DETACH", "VACUUM", "PRAGMA" };
            if (blockedWords.Any(w => Regex.IsMatch(upperSql, $@"\b{w}\b")))
                return Json(new { success = false, message = "Statement contains blocked keywords (DELETE, DROP, TRUNCATE, ALTER, etc.)." });

            // Strip string literals and check for multiple statements
            var sqlForCheck = Regex.Replace(trimmedSql.TrimEnd(';'), @"'[^']*'", "''");
            if (sqlForCheck.Contains(';'))
                return Json(new { success = false, message = "Multiple statements are not allowed." });

            var connStr = _db.Database.GetConnectionString();
            if (string.IsNullOrEmpty(connStr))
                return Json(new { success = false, message = "No connection string." });

            try
            {
                using var conn = new SqliteConnection(connStr);
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = trimmedSql;

                if (Regex.IsMatch(upperSql, @"^\s*SELECT\b"))
                {
                    var columns = new List<string>();
                    var rows = new List<List<string?>>();
                    using var reader = cmd.ExecuteReader();
                    for (var i = 0; i < reader.FieldCount; i++)
                        columns.Add(reader.GetName(i));
                    while (reader.Read())
                    {
                        var row = new List<string?>();
                        for (var i = 0; i < reader.FieldCount; i++)
                            row.Add(reader.IsDBNull(i) ? null : reader.GetValue(i)?.ToString());
                        rows.Add(row);
                    }
                    return Json(new { success = true, isSelect = true, columns, rows, rowCount = rows.Count });
                }
                else
                {
                    var affected = cmd.ExecuteNonQuery();
                    return Json(new { success = true, isSelect = false, rowsAffected = affected, message = $"{affected} row(s) affected." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private static List<string> GetTableNames(string connStr)
        {
            var list = new List<string>();
            using var conn = new SqliteConnection(connStr);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' ORDER BY name";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(r.GetString(0));
            return list;
        }

        private static List<DbColumnInfo> GetColumnInfo(string connStr, string tableName)
        {
            var list = new List<DbColumnInfo>();
            using var conn = new SqliteConnection(connStr);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"PRAGMA table_info(\"{EscapeIdentifier(tableName)}\")";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DbColumnInfo
                {
                    Name = r.GetString(1),
                    Type = r.IsDBNull(2) ? "" : r.GetString(2),
                    NotNull = !r.IsDBNull(3) && r.GetInt32(3) == 1,
                    IsPrimaryKey = !r.IsDBNull(5) && r.GetInt32(5) > 0
                });
            }
            return list;
        }

        private static (List<Dictionary<string, object?>> rows, int totalCount) GetTableData(
            string connStr, string tableName, List<string> columns,
            string? search, int page, int pageSize)
        {
            if (columns.Count == 0)
                return (new List<Dictionary<string, object?>>(), 0);

            var escapedTable = EscapeIdentifier(tableName);
            var colList = string.Join(", ", columns.Select(c => $"\"{EscapeIdentifier(c)}\""));

            var whereClause = "";
            var searchVal = !string.IsNullOrWhiteSpace(search) ? search.Trim() : null;
            if (!string.IsNullOrEmpty(searchVal))
            {
                var conditions = columns.Select((c, i) => $"CAST(\"{EscapeIdentifier(c)}\" AS TEXT) LIKE @s{i}");
                whereClause = " WHERE " + string.Join(" OR ", conditions);
            }

            using var conn = new SqliteConnection(connStr);
            conn.Open();

            var searchParamVal = string.IsNullOrEmpty(searchVal) ? null : $"%{searchVal}%";

            var countCmd = conn.CreateCommand();
            countCmd.CommandText = $"SELECT COUNT(*) FROM \"{escapedTable}\"{whereClause}";
            if (!string.IsNullOrEmpty(searchVal))
                for (var i = 0; i < columns.Count; i++)
                    countCmd.Parameters.Add(new SqliteParameter($"@s{i}", searchParamVal));
            var total = Convert.ToInt32(countCmd.ExecuteScalar());

            var offset = (page - 1) * pageSize;
            var dataCmd = conn.CreateCommand();
            dataCmd.CommandText = $"SELECT {colList} FROM \"{escapedTable}\"{whereClause} LIMIT @limit OFFSET @offset";
            dataCmd.Parameters.Add(new SqliteParameter("@limit", pageSize));
            dataCmd.Parameters.Add(new SqliteParameter("@offset", offset));
            if (!string.IsNullOrEmpty(searchVal))
                for (var i = 0; i < columns.Count; i++)
                    dataCmd.Parameters.Add(new SqliteParameter($"@s{i}", searchParamVal));

            var rows = new List<Dictionary<string, object?>>();
            using (var r = dataCmd.ExecuteReader())
            {
                while (r.Read())
                {
                    var row = new Dictionary<string, object?>();
                    for (var i = 0; i < columns.Count; i++)
                        row[columns[i]] = r.IsDBNull(i) ? null : r.GetValue(i);
                    rows.Add(row);
                }
            }
            return (rows, total);
        }

        // ── Saved Queries ────────────────────────────────────────────────────────

        [HttpGet]
        public IActionResult GetSavedQueries()
        {
            var list = _db.AppSqlQuery
                .OrderByDescending(q => q.Modified)
                .Select(q => new
                {
                    q.SqlQueryID,
                    q.SqlQueryDescr,
                    q.SqlQueryText,
                    q.InsertedBy,
                    Modified = q.Modified.ToString("yyyy-MM-dd HH:mm")
                })
                .ToList();
            return Json(new { success = true, queries = list });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveQuery(string descr, string sql)
        {
            if (string.IsNullOrWhiteSpace(descr) || string.IsNullOrWhiteSpace(sql))
                return Json(new { success = false, message = "Name and SQL are required." });

            descr = descr.Trim();
            sql = sql.Trim();

            var existing = _db.AppSqlQuery.FirstOrDefault(q => q.SqlQueryDescr == descr);
            if (existing != null)
            {
                existing.SqlQueryText = sql;
                _db.SaveChanges();
                return Json(new { success = true, message = "Query updated.", id = existing.SqlQueryID });
            }

            var entity = new AppSqlQuery { SqlQueryDescr = descr, SqlQueryText = sql };
            _db.AppSqlQuery.Add(entity);
            _db.SaveChanges();
            return Json(new { success = true, message = "Query saved.", id = entity.SqlQueryID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSavedQuery(int id)
        {
            var entity = _db.AppSqlQuery.SingleOrDefault(q => q.SqlQueryID == id);
            if (entity == null)
                return Json(new { success = false, message = "Query not found." });
            _db.AppSqlQuery.Remove(entity);
            _db.SaveChanges();
            return Json(new { success = true, message = "Query deleted." });
        }

        private void EnrichWithModelMetadata(List<DbColumnInfo> columns, string tableName)
        {
            var entityType = _db.Model.GetEntityTypes()
                .FirstOrDefault(e => string.Equals(e.GetTableName(), tableName, StringComparison.OrdinalIgnoreCase));
            if (entityType == null) return;

            var metadata = entityType.GetProperties()
                .Where(p => p.GetColumnName() != null)
                .ToDictionary(
                    p => p.GetColumnName()!,
                    p => new
                    {
                        MaxLength = p.GetMaxLength(),
                        ClrTypeName = (Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType).Name
                    },
                    StringComparer.OrdinalIgnoreCase);

            foreach (var col in columns)
            {
                if (!metadata.TryGetValue(col.Name, out var meta)) continue;
                col.MaxLength = meta.MaxLength;
                col.ClrTypeName = meta.ClrTypeName;
            }
        }

        private static string EscapeIdentifier(string name) => name.Replace("\"", "\"\"");
    }
}
