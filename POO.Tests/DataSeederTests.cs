using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class DataSeederTests
    {
        [Fact]
        public void Seed_InsertsInitialData_Once()
        {
            using var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            DataSeeder.Seed(conn);
            DataSeeder.Seed(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM personne WHERE nom IN ('Alice Martin','Chauffeur Pro')";
            object? o = cmd.ExecuteScalar();
            long count = (o == null || o is DBNull) ? 0L : Convert.ToInt64(o);
            Assert.Equal(2, count);
        }
    }
}
