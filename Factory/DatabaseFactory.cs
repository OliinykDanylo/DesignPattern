namespace DesignPattern.Factory
{
    public static class DatabaseFactory
    {
        // factory method
        public static IDatabase CreateDatabase(DatabaseType databaseType)
        {
            return databaseType switch
            {
                DatabaseType.SqlServer => new SqlServerDatabase(),
                DatabaseType.Oracle   => new OracleDatabase(),
                _ => throw new ArgumentOutOfRangeException(nameof(databaseType), "Unsupported database type")
            };
        }
    }
}