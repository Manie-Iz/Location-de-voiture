using Microsoft.Data.Sqlite;
using System;

namespace POO
{
    /// <summary>
    /// Interface décrivant les opérations du service de location.
    /// </summary>
    public interface IRentalService
    {
        int CreerLocation(int vehiculeId, int clientId, int? chauffeurId, string debut, string fin);
        void AjouterCheck(int locId, string phase, string date, int km, int dom, string notes);
        void AjouterEntretien(int vehiculeId, string date, string description, int km, int cout);
        void OuvrirReparation(int vehiculeId, string dateDebut, string description);
        void AjouterFormation(string permisCode, string debut, string fin, string description);
        void InscrirePersonneFormation(int formationId, int personneId);
        void ListerFormations();
        void ListLocations();
        int GetId(string sql);
    }

    /// <summary>
    /// Service implémentant la gestion des locations, entretiens, réparations et formations.
    /// </summary>
    public class RentalService : IRentalService
    {
        private readonly SqliteConnection conn;

        public RentalService(SqliteConnection c) { conn = c; }

        /// <summary>
        /// Crée une nouvelle location de véhicule.
        /// </summary>
        /// <param name="vehiculeId">Identifiant du véhicule à louer.</param>
        /// <param name="clientId">Identifiant du client.</param>
        /// <param name="chauffeurId">Identifiant du chauffeur (si applicable).</param>
        /// <param name="debut">Date de début de location.</param>
        /// <param name="fin">Date de fin de location.</param>
        /// <returns>Identifiant de la location créée.</returns>
        /// <exception cref="BusinessRuleException">
        /// Lancée si le véhicule n'est pas disponible, si le chauffeur est obligatoire mais absent,
        /// ou si le client n'a pas le permis requis.
        /// </exception>
        public int CreerLocation(int vehiculeId, int clientId, int? chauffeurId, string debut, string fin)
        {
            var veh = GetVehicle(vehiculeId);

            if (veh.Statut != "dispo") throw new BusinessRuleException("Véhicule non dispo");

            if (veh.ChauffeurObligatoire == 1)
            {
                if (chauffeurId == null) throw new BusinessRuleException("Chauffeur obligatoire");
                if (!IsChauffeur(chauffeurId.Value)) throw new BusinessRuleException("Pas un chauffeur");
            }
            else if (chauffeurId == null && !PersonHasPermit(clientId, veh.PermisRequis))
                throw new BusinessRuleException("Client sans permis requis");

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO location(vehicule_id,client_id,chauffeur_id,debut,fin)
                                VALUES ($v,$c,$ch,$d,$f);
                                SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$v", vehiculeId);
            cmd.Parameters.AddWithValue("$c", clientId);
            cmd.Parameters.AddWithValue("$ch", (object?)chauffeurId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$d", debut);
            cmd.Parameters.AddWithValue("$f", fin);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>
        /// Ajoute un contrôle (avant ou après location).
        /// </summary>
        /// <param name="locId">Identifiant de la location.</param>
        /// <param name="phase">Phase du contrôle : "avant" ou "apres".</param>
        /// <param name="date">Date du contrôle.</param>
        /// <param name="km">Kilométrage relevé.</param>
        /// <param name="dom">Nombre de dommages relevés.</param>
        /// <param name="notes">Notes supplémentaires.</param>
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
        /// Ajoute un nouvel entretien pour un véhicule.
        /// </summary>
        /// <param name="vehiculeId">Identifiant du véhicule.</param>
        /// <param name="date">Date de l'entretien.</param>
        /// <param name="description">Description des opérations.</param>
        /// <param name="km">Kilométrage lors de l'entretien.</param>
        /// <param name="cout">Coût de l'entretien.</param>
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
        /// <param name="vehiculeId">Identifiant du véhicule.</param>
        /// <param name="dateDebut">Date de début de la réparation.</param>
        /// <param name="description">Description des travaux à réaliser.</param>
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

        /// <summary>
        /// Ajoute une nouvelle formation liée à un permis.
        /// </summary>
        /// <param name="permisCode">Code du permis concerné (A, B, C, D).</param>
        /// <param name="debut">Date de début de la formation.</param>
        /// <param name="fin">Date de fin de la formation.</param>
        /// <param name="description">Description de la formation.</param>
        public void AjouterFormation(string permisCode, string debut, string fin, string description)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO formation(permis_code,date_debut,date_fin,description)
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
        /// <param name="formationId">Identifiant de la formation.</param>
        /// <param name="personneId">Identifiant de la personne.</param>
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
        /// Affiche la liste des formations et des personnes inscrites.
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

        /// <summary>
        /// Affiche la liste des locations.
        /// </summary>
        public void ListLocations()
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT l.id,v.immat,l.statut,
                (SELECT nom FROM personne WHERE id=l.client_id),
                (SELECT nom FROM personne WHERE id=l.chauffeur_id)
                FROM location l JOIN vehicule v ON v.id=l.vehicule_id";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                Console.WriteLine($"#{r.GetInt32(0)} {r.GetString(1)} {r.GetString(2)} Client:{r.GetString(3)} Chauffeur:{(r.IsDBNull(4) ? "-" : r.GetString(4))}");
        }

        /// <summary>
        /// Exécute une requête SQL et retourne un identifiant unique.
        /// </summary>
        /// <param name="sql">Requête SQL à exécuter.</param>
        /// <returns>Identifiant récupéré.</returns>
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
