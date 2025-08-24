using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class DataSeederTests
    {
        [Fact]
        public void Seed_InsertsInitialData()
        {
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            DataSeeder.Seed(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM personne";
            long count = (long)cmd.ExecuteScalar();
            Assert.True(count > 0);
        }
    }
}