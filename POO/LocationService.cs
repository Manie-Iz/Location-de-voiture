using Microsoft.Data.Sqlite;
using System;

namespace POO
{
    /// <summary>
    /// Contrat du service de gestion des locations.
    /// </summary>
    public interface ILocationService
    {
        int CreerLocation(int vehiculeId, int clientId, int? chauffeurId, string debut, string fin);
        void AjouterCheck(int locId, string phase, string date, int km, int dom, string notes);
        void ListLocations();
        int GetId(string sql);
    }

    /// <summary>
    /// Service de gestion des locations et contrôles.
    /// </summary>
    public class LocationService(SqliteConnection c) : ILocationService
    {
        private readonly SqliteConnection conn = c;

        /// <summary>
        /// Crée une location après vérifications : véhicule dispo, pas d'overlap, permis/chauffeur ok.
        /// </summary>
        /// <exception cref="BusinessRuleException">Véhicule indisponible, période déjà réservée, permis/chauffeur invalide.</exception>
        public int CreerLocation(int vehiculeId, int clientId, int? chauffeurId, string debut, string fin)
        {
            var veh = GetVehicle(vehiculeId);

            if (veh.Statut != "dispo") throw new BusinessRuleException("Véhicule non dispo");

            if (HasOverlap(vehiculeId, debut, fin))
                throw new BusinessRuleException("Période déjà réservée pour ce véhicule");

            if (veh.ChauffeurObligatoire == 1)
            {
                if (chauffeurId == null) throw new BusinessRuleException("Chauffeur obligatoire");
                if (!IsChauffeur(chauffeurId.Value)) throw new BusinessRuleException("Pas un chauffeur");
            }
            else if (chauffeurId == null && !PersonHasPermit(clientId, veh.PermisRequis))
                throw new BusinessRuleException("Client sans permis requis");

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO location(vehicule_id,client_id,chauffeur_id,debut,fin,statut)
                                VALUES ($v,$c,$ch,$d,$f,'reservee');
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$v", vehiculeId);
            cmd.Parameters.AddWithValue("$c", clientId);
            cmd.Parameters.AddWithValue("$ch", (object?)chauffeurId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$d", debut);
            cmd.Parameters.AddWithValue("$f", fin);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>
        /// Ajoute un contrôle (avant/après) à une location.
        /// </summary>
        public void AjouterCheck(int locId, string phase, string date, int km, int dom, string notes)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO location_check(location_id,phase,date_check,km,dommages,notes)
                                VALUES ($l,$p,$d,$km,$dom,$n)";
            cmd.Parameters.AddWithValue("$l", locId);
            cmd.Parameters.AddWithValue("$p", phase);
            cmd.Parameters.AddWithValue("$d", date);
            cmd.Parameters.AddWithValue("$km", km);
            cmd.Parameters.AddWithValue("$dom", dom);
            cmd.Parameters.AddWithValue("$n", notes);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Affiche les locations en console.
        /// </summary>
        public void ListLocations()
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT l.id,v.immat,l.statut,
                (SELECT nom FROM personne WHERE id=l.client_id),
                (SELECT nom FROM personne WHERE id=l.chauffeur_id)
                FROM location l JOIN vehicule v ON v.id=l.vehicule_id
                ORDER BY l.debut";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                Console.WriteLine($"#{r.GetInt32(0)} {r.GetString(1)} {r.GetString(2)} Client:{r.GetString(3)} Chauffeur:{(r.IsDBNull(4) ? "-" : r.GetString(4))}");
        }

        /// <summary>
        /// Exécute une requête scalaire et retourne l'entier.
        /// </summary>
        public int GetId(string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private (int Id, string Statut, string PermisRequis, int ChauffeurObligatoire) GetVehicle(int id)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT id,statut,permis_requis_code,chauffeur_obligatoire FROM vehicule WHERE id=$id";
            cmd.Parameters.AddWithValue("$id", id);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) throw new BusinessRuleException("Véhicule introuvable");
            return (r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3));
        }

        private bool HasOverlap(int vehiculeId, string debut, string fin)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT 1
                FROM location
                WHERE vehicule_id=$v
                AND NOT (fin <= $d OR debut >= $f)
                LIMIT 1";
            cmd.Parameters.AddWithValue("$v", vehiculeId);
            cmd.Parameters.AddWithValue("$d", debut);
            cmd.Parameters.AddWithValue("$f", fin);
            return cmd.ExecuteScalar() != null;
        }

        private bool PersonHasPermit(int personId, string code)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM personne_permis WHERE personne_id=$p AND permis_code=$c";
            cmd.Parameters.AddWithValue("$p", personId);
            cmd.Parameters.AddWithValue("$c", code);
            return cmd.ExecuteScalar() != null;
        }

        private bool IsChauffeur(int id)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM personne WHERE id=$id AND type='chauffeur' AND actif=1";
            cmd.Parameters.AddWithValue("$id", id);
            return cmd.ExecuteScalar() != null;
        }
    }
}
