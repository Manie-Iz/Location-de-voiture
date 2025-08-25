using Microsoft.Data.Sqlite;

namespace POO
{
    /// <summary>
    /// Contrat du service de gestion des opérations véhicule (entretiens, réparations).
    /// </summary>
    public interface IVehiculeService
    {
        void AjouterEntretien(int vehiculeId, string date, string description, int km, int cout);
        void OuvrirReparation(int vehiculeId, string dateDebut, string description);
    }

    /// <summary>
    /// Service opérations véhicule (entretiens, réparations).
    /// </summary>
    public class VehiculeService(SqliteConnection c) : IVehiculeService
    {
        private readonly SqliteConnection conn = c;

        /// <summary>
        /// Ajoute un entretien pour un véhicule.
        /// </summary>
        public void AjouterEntretien(int vehiculeId, string date, string description, int km, int cout)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO entretien(vehicule_id,date_entretien,description,km,cout)
                                VALUES ($v,$d,$desc,$km,$cout)";
            cmd.Parameters.AddWithValue("$v", vehiculeId);
            cmd.Parameters.AddWithValue("$d", date);
            cmd.Parameters.AddWithValue("$desc", description);
            cmd.Parameters.AddWithValue("$km", km);
            cmd.Parameters.AddWithValue("$cout", cout);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Ouvre une réparation pour un véhicule.
        /// </summary>
        public void OuvrirReparation(int vehiculeId, string dateDebut, string description)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO reparation(vehicule_id,date_debut,description)
                                VALUES ($v,$d,$desc)";
            cmd.Parameters.AddWithValue("$v", vehiculeId);
            cmd.Parameters.AddWithValue("$d", dateDebut);
            cmd.Parameters.AddWithValue("$desc", description);
            cmd.ExecuteNonQuery();
        }
    }
}
