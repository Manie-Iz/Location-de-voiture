using Microsoft.Data.Sqlite;
using POO;

namespace POO.Tests
{
    /// <summary>
    /// Helpers pour initialiser une base en mémoire et créer les services.
    /// </summary>
    internal static class TestHelpers
    {
        public static SqliteConnection CreateInMemoryDb()
        {
            var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            DataSeeder.Seed(conn);
            return conn;
        }

        public static ILocationService CreateLocationService(out SqliteConnection conn)
        {
            conn = CreateInMemoryDb();
            return new LocationService(conn);
        }

        public static IVehiculeService CreateVehiculeService(out SqliteConnection conn)
        {
            conn = CreateInMemoryDb();
            return new VehiculeService(conn);
        }

        public static IFormationService CreateFormationService(out SqliteConnection conn)
        {
            conn = CreateInMemoryDb();
            return new FormationService(conn);
        }

        public static long ScalarLong(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            object? o = cmd.ExecuteScalar();
            return (o == null || o is DBNull) ? 0L : System.Convert.ToInt64(o);
        }
    }
}
