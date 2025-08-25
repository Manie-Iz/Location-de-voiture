using Microsoft.Data.Sqlite;
using System;

namespace POO
{
    /// <summary>
    /// Contrat du service de gestion des formations.
    /// </summary>
    public interface IFormationService
    {
        void AjouterFormation(string permisCode, string debut, string fin, string description);
        void InscrirePersonneFormation(int formationId, int personneId);
        void ListerFormations();
    }

    /// <summary>
    /// Service de gestion des formations et inscriptions.
    /// </summary>
    public class FormationService : IFormationService
    {
        private readonly SqliteConnection conn;

        public FormationService(SqliteConnection c) { conn = c; }

        /// <summary>
        /// Ajoute une formation (unique par description + période).
        /// </summary>
        public void AjouterFormation(string permisCode, string debut, string fin, string description)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT OR IGNORE INTO formation(permis_code,date_debut,date_fin,description)
                                VALUES ($p,$d,$f,$desc)";
            cmd.Parameters.AddWithValue("$p", permisCode);
            cmd.Parameters.AddWithValue("$d", debut);
            cmd.Parameters.AddWithValue("$f", fin);
            cmd.Parameters.AddWithValue("$desc", description);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Inscrit une personne à une formation.
        /// </summary>
        public void InscrirePersonneFormation(int formationId, int personneId)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO inscription_formation(formation_id,personne_id)
                                VALUES ($f,$p)";
            cmd.Parameters.AddWithValue("$f", formationId);
            cmd.Parameters.AddWithValue("$p", personneId);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Affiche la liste des formations avec inscrits.
        /// </summary>
        public void ListerFormations()
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT f.id, f.description, f.permis_code, f.date_debut, f.date_fin,
                GROUP_CONCAT(p.nom, ', ')
                FROM formation f
                LEFT JOIN inscription_formation i ON i.formation_id = f.id
                LEFT JOIN personne p ON p.id = i.personne_id
                GROUP BY f.id";
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Console.WriteLine($"Formation #{r.GetInt32(0)} : {r.GetString(1)} (Permis {r.GetString(2)}) {r.GetString(3)} -> {r.GetString(4)}");
                Console.WriteLine($"Inscrits : {(r.IsDBNull(5) ? "Aucun" : r.GetString(5))}");
            }
        }
    }
}
