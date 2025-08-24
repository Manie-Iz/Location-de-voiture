using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class SchemaTests
    {
        [Fact]
        public void Ensure_CreatesTables_Personne()
        {
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='personne'";
            var result = cmd.ExecuteScalar();
            Assert.Equal("personne", result);
        }

        [Fact]
        public void Ensure_IsIdempotent()
        {
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            Schema.Ensure(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table'";
            object? o = cmd.ExecuteScalar();
            long count = (o == null || o is DBNull) ? 0L : Convert.ToInt64(o);
            Assert.True(count >= 10);
        }
    }
}
