using System;
using Microsoft.Data.Sqlite;
using POO;

class Program
{
    /// <summary>
    /// Point d'entrée principal de l'application.
    /// </summary>
    static void Main()
    {
        using var conn = Db.Open();
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = @"
            PRAGMA foreign_keys = OFF;
            DROP TABLE IF EXISTS inscription_formation;
            DROP TABLE IF EXISTS formation;
            DROP TABLE IF EXISTS reparation;
            DROP TABLE IF EXISTS entretien;
            DROP TABLE IF EXISTS location_check;
            DROP TABLE IF EXISTS location;
            DROP TABLE IF EXISTS vehicule;
            DROP TABLE IF EXISTS personne_permis;
            DROP TABLE IF EXISTS permis;
            DROP TABLE IF EXISTS personne;
            PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
        }

        Schema.Ensure(conn);
        DataSeeder.Seed(conn);

        ILocationService locations = new LocationService(conn);
        IVehiculeService vehicules = new VehiculeService(conn);
        IFormationService formations = new FormationService(conn);

        int idClient = locations.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
        int idChauffeur = locations.GetId("SELECT id FROM personne WHERE nom='Chauffeur Pro'");
        int idVoiture = locations.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
        int idBus = locations.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");

        try
        {
            int locV = locations.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");
            locations.AjouterCheck(locV, "avant", "2025-08-20 08:45", 24000, 0, "RAS");
            locations.AjouterCheck(locV, "apres", "2025-08-22 18:05", 24320, 0, "RAS");

            try { locations.CreerLocation(idBus, idClient, null, "2025-09-01 09:00", "2025-09-01 18:00"); }
            catch (BusinessRuleException ex) { Console.WriteLine(ex.Message); }

            int locB = locations.CreerLocation(idBus, idClient, idChauffeur, "2025-09-02 09:00", "2025-09-02 18:00");
            locations.ListLocations();

            vehicules.AjouterEntretien(idVoiture, "2025-08-15", "Changement filtres", 24500, 50);
            vehicules.OuvrirReparation(idBus, "2025-08-16", "Remplacement pneus");

            formations.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation voiture");
            int idFormVoiture = locations.GetId("SELECT id FROM formation WHERE description='Formation voiture'");
            formations.InscrirePersonneFormation(idFormVoiture, idClient);
            formations.ListerFormations();

            try { locations.CreerLocation(idVoiture, idClient, null, "2025-08-21 10:00", "2025-08-21 12:00"); }
            catch (BusinessRuleException ex) { Console.WriteLine(ex.Message); }

            try { locations.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00"); }
            catch (BusinessRuleException ex) { Console.WriteLine(ex.Message); }

            int idClient2 = locations.GetId("INSERT INTO personne(nom,type,actif) VALUES('Client B','client',1); SELECT last_insert_rowid();");
            locations.GetId($"INSERT INTO personne_permis(personne_id,permis_code) VALUES({idClient2},'B'); SELECT 1;");
            try { locations.CreerLocation(idVoiture, idClient2, null, "2025-08-20 09:00", "2025-08-22 18:00"); }
            catch (BusinessRuleException ex) { Console.WriteLine(ex.Message); }

            int nbLocChev = locations.GetId($"SELECT COUNT(*) FROM location WHERE vehicule_id={idVoiture} AND NOT (fin <= '2025-08-20 09:00' OR debut >= '2025-08-22 18:00')");
            Console.WriteLine($"Locations actives sur la période voiture: {nbLocChev}");

            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"INSERT INTO location(vehicule_id,client_id,chauffeur_id,debut,fin,statut)
                                    VALUES ($v,$c,NULL,$d,$f,'reservee')";
                cmd.Parameters.AddWithValue("$v", idVoiture);
                cmd.Parameters.AddWithValue("$c", idClient2);
                cmd.Parameters.AddWithValue("$d", "2025-08-20 09:00");
                cmd.Parameters.AddWithValue("$f", "2025-08-22 18:00");
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException)
            {
            }

            object? o1 = Scalar(conn, "SELECT COUNT(*) FROM personne WHERE nom IN ('Alice Martin','Chauffeur Pro')");
            long countRef = (o1 == null || o1 is DBNull) ? 0L : Convert.ToInt64(o1);
            Console.WriteLine($"Personnes de référence: {countRef}");

            int locAdj = locations.CreerLocation(idVoiture, idClient, null, "2025-08-22 18:00", "2025-08-23 18:00");
            Console.WriteLine($"Location adjacente créée: {locAdj}");

            int idVoiture2 = locations.GetId("INSERT INTO vehicule(immat,type,statut,permis_requis_code,chauffeur_obligatoire) VALUES('3-XYZ-999','voiture','dispo','B',0); SELECT last_insert_rowid();");
            int locSamePeriodOtherVeh = locations.CreerLocation(idVoiture2, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");
            Console.WriteLine($"Location autre véhicule même période: {locSamePeriodOtherVeh}");

            int locSamePersonOtherPeriod = locations.CreerLocation(idVoiture, idClient, null, "2025-08-24 09:00", "2025-08-24 18:00");
            Console.WriteLine($"Location même personne autre période: {locSamePersonOtherPeriod}");
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    /// <summary>
    /// Exécute une requête scalaire et retourne l'objet.
    /// </summary>
    static object? Scalar(SqliteConnection conn, string sql)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        return cmd.ExecuteScalar();
    }
}
