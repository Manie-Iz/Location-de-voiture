using Microsoft.Data.Sqlite;

namespace POO
{
    /// <summary>
    /// Fournit un accès centralisé à la connexion SQLite.
    /// </summary>
    public static class Db
    {
        /// <summary>
        /// Ouvre et retourne une connexion SQLite vers la base de données locale.
        /// </summary>
        /// <returns>Connexion SQLite ouverte.</returns>
        public static SqliteConnection Open()
        {
            var conn = new SqliteConnection("Data Source=location.db");
            conn.Open();
            return conn;
        }
    }
}
