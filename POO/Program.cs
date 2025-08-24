using System;
using Microsoft.Data.Sqlite;
using POO;

class Program
{
    /// <summary>
    /// Point d'entrée principal de l'application avec scénarios de test complets.
    /// </summary>
    static void Main()
    {
        using var conn = Db.Open();

        Schema.Ensure(conn);
        DataSeeder.Seed(conn);

        IRentalService service = new RentalService(conn);

        int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
        int idChauffeur = service.GetId("SELECT id FROM personne WHERE nom='Chauffeur Pro'");
        int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
        int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");

        try
        {
            Console.WriteLine("===== TEST 1 : Location voiture sans chauffeur =====");
            int locVoiture = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");
            service.AjouterCheck(locVoiture, "avant", "2025-08-20 08:45", 24000, 0, "RAS");
            service.AjouterCheck(locVoiture, "apres", "2025-08-22 18:00", 24320, 0, "RAS");

            Console.WriteLine("\n===== TEST 2 : Location bus sans chauffeur (doit échouer) =====");
            try
            {
                service.CreerLocation(idBus, idClient, null, "2025-09-01", "2025-09-01");
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine("Erreur attendue : " + ex.Message);
            }

            Console.WriteLine("\n===== TEST 3 : Location bus avec chauffeur =====");
            int locBus = service.CreerLocation(idBus, idClient, idChauffeur, "2025-09-02", "2025-09-02");
            service.AjouterCheck(locBus, "avant", "2025-09-02 08:30", 180000, 0, "RAS");
            service.AjouterCheck(locBus, "apres", "2025-09-02 18:00", 180400, 0, "RAS");

            Console.WriteLine("\n===== TEST 4 : Liste des locations =====");
            service.ListLocations();

            Console.WriteLine("\n===== TEST 5 : Entretien et réparation =====");
            service.AjouterEntretien(idVoiture, "2025-08-15", "Changement filtres", 24500, 50);
            service.OuvrirReparation(idBus, "2025-08-16", "Remplacement pneus");

            Console.WriteLine("\n===== TEST 6 : Création et inscription formation =====");
            service.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation voiture");
            service.AjouterFormation("A", "2025-10-10", "2025-10-15", "Formation moto");

            int idFormVoiture = service.GetId("SELECT id FROM formation WHERE description='Formation voiture'");
            int idFormMoto = service.GetId("SELECT id FROM formation WHERE description='Formation moto'");
            service.InscrirePersonneFormation(idFormVoiture, idClient);
            service.InscrirePersonneFormation(idFormMoto, idChauffeur);

            Console.WriteLine("\n===== TEST 7 : Liste des formations =====");
            service.ListerFormations();

            Console.WriteLine("\n===== TEST 8 : Vérification règles métier supplémentaires =====");

            Console.WriteLine("- Tentative de location d'un véhicule inexistant :");
            try
            {
                service.CreerLocation(999, idClient, null, "2025-08-20", "2025-08-22");
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine("Erreur attendue : " + ex.Message);
            }

            Console.WriteLine("- Tentative de location voiture avec client sans permis requis :");
            int idClientSansPermis = service.GetId("INSERT INTO personne(nom,type,actif) VALUES('Client Sans Permis','client',1); SELECT last_insert_rowid();");
            int idMoto = service.GetId("INSERT INTO vehicule(immat,type,statut,permis_requis_code,chauffeur_obligatoire) VALUES('3-MOTO-789','moto','dispo','A',0); SELECT last_insert_rowid();");
            try
            {
                service.CreerLocation(idMoto, idClientSansPermis, null, "2025-08-25", "2025-08-26");
            }
            catch (BusinessRuleException ex)
            {
                Console.WriteLine("Erreur attendue : " + ex.Message);
            }
        }
        catch (BusinessRuleException ex)
        {
            Console.WriteLine("Erreur inattendue : " + ex.Message);
        }
    }
}
