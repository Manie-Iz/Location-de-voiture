using System;
using Microsoft.Data.Sqlite;
using POO;

namespace POO.Tests
{
    /// <summary>
    /// Helpers pour initialiser une base en mémoire et créer le service.
    /// </summary>
    internal static class TestHelpers
    {
        /// <summary>
        /// Crée une connexion SQLite en mémoire, crée le schéma et insère les données de test.
        /// </summary>
        public static SqliteConnection CreateInMemoryDb()
        {
            var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            DataSeeder.Seed(conn);
            return conn;
        }

        /// <summary>
        /// Retourne un IRentalService adossé à une base en mémoire.
        /// </summary>
        public static IRentalService CreateService()
        {
            var c = CreateInMemoryDb();
            return new RentalService(c);
        }
    }
}
