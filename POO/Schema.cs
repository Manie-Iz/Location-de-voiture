using Microsoft.Data.Sqlite;

namespace POO
{
    /// <summary>
    /// Fournit des méthodes pour créer ou mettre à jour le schéma de la base de données SQLite.
    /// </summary>
    public static class Schema
    {
        /// <summary>
        /// Crée les tables et index nécessaires si ils n'existent pas déjà.
        /// </summary>
        /// <param name="conn">Connexion SQLite ouverte.</param>
        public static void Ensure(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS personne (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                nom TEXT NOT NULL,
                type TEXT NOT NULL CHECK(type IN ('client','chauffeur')),
                actif INTEGER NOT NULL DEFAULT 1
            );

            CREATE UNIQUE INDEX IF NOT EXISTS ux_personne_nom_type ON personne(nom, type);

            CREATE TABLE IF NOT EXISTS permis (
                code TEXT PRIMARY KEY
            );

            CREATE TABLE IF NOT EXISTS personne_permis (
                personne_id INTEGER NOT NULL,
                permis_code TEXT NOT NULL,
                FOREIGN KEY (personne_id) REFERENCES personne(id),
                FOREIGN KEY (permis_code) REFERENCES permis(code)
            );

            CREATE TABLE IF NOT EXISTS vehicule (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                immat TEXT NOT NULL,
                type TEXT NOT NULL,
                statut TEXT NOT NULL,
                permis_requis_code TEXT NOT NULL,
                chauffeur_obligatoire INTEGER NOT NULL DEFAULT 0,
                FOREIGN KEY (permis_requis_code) REFERENCES permis(code)
            );

            CREATE UNIQUE INDEX IF NOT EXISTS ux_vehicule_immat ON vehicule(immat);

            CREATE TABLE IF NOT EXISTS location (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                vehicule_id INTEGER NOT NULL,
                client_id INTEGER NOT NULL,
                chauffeur_id INTEGER,
                debut TEXT NOT NULL,
                fin TEXT NOT NULL,
                statut TEXT NOT NULL DEFAULT 'reservee',
                FOREIGN KEY (vehicule_id) REFERENCES vehicule(id),
                FOREIGN KEY (client_id) REFERENCES personne(id),
                FOREIGN KEY (chauffeur_id) REFERENCES personne(id)
            );

            CREATE UNIQUE INDEX IF NOT EXISTS ux_location_exact ON location(vehicule_id, debut, fin);

            CREATE TABLE IF NOT EXISTS location_check (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                location_id INTEGER NOT NULL,
                phase TEXT NOT NULL CHECK(phase IN ('avant','apres')),
                date_check TEXT NOT NULL,
                km INTEGER NOT NULL,
                dommages INTEGER NOT NULL,
                notes TEXT,
                FOREIGN KEY (location_id) REFERENCES location(id)
            );

            CREATE TABLE IF NOT EXISTS entretien (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                vehicule_id INTEGER NOT NULL,
                date_entretien TEXT NOT NULL,
                description TEXT NOT NULL,
                km INTEGER NOT NULL,
                cout INTEGER NOT NULL,
                FOREIGN KEY (vehicule_id) REFERENCES vehicule(id)
            );

            CREATE TABLE IF NOT EXISTS reparation (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                vehicule_id INTEGER NOT NULL,
                date_debut TEXT NOT NULL,
                description TEXT NOT NULL,
                FOREIGN KEY (vehicule_id) REFERENCES vehicule(id)
            );

            CREATE TABLE IF NOT EXISTS formation (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                permis_code TEXT NOT NULL,
                date_debut TEXT NOT NULL,
                date_fin TEXT NOT NULL,
                description TEXT NOT NULL,
                FOREIGN KEY (permis_code) REFERENCES permis(code)
            );

            CREATE UNIQUE INDEX IF NOT EXISTS ux_formation_unique ON formation(description, date_debut, date_fin);

            CREATE TABLE IF NOT EXISTS inscription_formation (
                formation_id INTEGER NOT NULL,
                personne_id INTEGER NOT NULL,
                FOREIGN KEY (formation_id) REFERENCES formation(id),
                FOREIGN KEY (personne_id) REFERENCES personne(id)
            );
            ";
            cmd.ExecuteNonQuery();
        }
    }
}
