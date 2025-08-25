using Microsoft.Data.Sqlite;

namespace POO
{
    /// <summary>
    /// Fournit des méthodes pour insérer des données initiales dans la base SQLite.
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Remplit la base avec des données de démonstration si elles sont absentes.
        /// </summary>
        /// <param name="conn">Connexion SQLite ouverte.</param>
        public static void Seed(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"INSERT OR IGNORE INTO permis(code) VALUES ('A'),('B'),('C'),('D')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"INSERT OR IGNORE INTO personne(nom, type, actif) VALUES
                ('Alice Martin','client',1),
                ('Chauffeur Pro','chauffeur',1)";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"INSERT OR IGNORE INTO personne_permis(personne_id, permis_code) VALUES
                (1,'B'),
                (2,'D')";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"INSERT OR IGNORE INTO vehicule(immat, type, statut, permis_requis_code, chauffeur_obligatoire) VALUES
                ('1-ABC-123','voiture','dispo','B',0),
                ('2-BUS-456','autobus','dispo','D',1)";
            cmd.ExecuteNonQuery();
        }
    }
}
