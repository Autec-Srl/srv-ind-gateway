namespace myProjectStartCore.ViewModels
{
    public class DbColumnInfo
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "";
        public bool IsPrimaryKey { get; set; }
        public bool NotNull { get; set; }
        public int? MaxLength { get; set; }
        /// <summary>
        /// CLR type name from EF Core model: "String", "DateTime", "Boolean", "Int32", etc.
        /// Null for tables not in the EF model.
        /// </summary>
        public string? ClrTypeName { get; set; }
    }
}
