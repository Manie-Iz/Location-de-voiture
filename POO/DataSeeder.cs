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

            // Permis
            cmd.CommandText = @"INSERT OR IGNORE INTO permis(code) VALUES ('A'),('B'),('C'),('D')";
            cmd.ExecuteNonQuery();

            // Personnes
            cmd.CommandText = @"INSERT OR IGNORE INTO personne(id, nom, type, actif) VALUES
                (1,'Alice Martin','client',1),
                (2,'Chauffeur Pro','chauffeur',1)";
            cmd.ExecuteNonQuery();

            // Attribution des permis
            cmd.CommandText = @"INSERT OR IGNORE INTO personne_permis(personne_id, permis_code) VALUES
                (1,'B'),
                (2,'D')";
            cmd.ExecuteNonQuery();

            // Véhicules
            cmd.CommandText = @"INSERT OR IGNORE INTO vehicule(id, immat, type, statut, permis_requis_code, chauffeur_obligatoire) VALUES
                (1,'1-ABC-123','voiture','dispo','B',0),
                (2,'2-BUS-456','autobus','dispo','D',1)";
            cmd.ExecuteNonQuery();
        }
    }
}
