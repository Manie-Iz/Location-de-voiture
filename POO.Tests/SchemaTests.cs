using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class SchemaTests
    {
        [Fact]
        public void Ensure_CreatesTables()
        {
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='personne'";
            var result = cmd.ExecuteScalar();
            Assert.Equal("personne", result);
        }
    }
}