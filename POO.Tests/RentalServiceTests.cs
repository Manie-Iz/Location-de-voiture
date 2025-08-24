using System;
using System.IO;
using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class RentalServiceTests
    {
        [Fact]
        public void CreerLocation_VoitureSansChauffeur_Success()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            int locId = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");
            Assert.True(locId > 0);
        }

        [Fact]
        public void CreerLocation_BusSansChauffeur_Throws()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");
            Assert.Throws<BusinessRuleException>(() =>
                service.CreerLocation(idBus, idClient, null, "2025-09-01", "2025-09-01"));
        }

        [Fact]
        public void CreerLocation_BusAvecChauffeur_Success()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idChauffeur = service.GetId("SELECT id FROM personne WHERE nom='Chauffeur Pro'");
            int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");
            int locId = service.CreerLocation(idBus, idClient, idChauffeur, "2025-09-02", "2025-09-02");
            Assert.True(locId > 0);
        }

        [Fact]
        public void CreerLocation_VehiculeIndispo_Throws()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            service.GetId($"UPDATE vehicule SET statut='atelier' WHERE id={idVoiture}; SELECT 1;");
            Assert.Throws<BusinessRuleException>(() =>
                service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22"));
        }

        [Fact]
        public void AjouterCheck_AvantEtApres_IncrementsCount()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int locId = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");

            service.AjouterCheck(locId, "avant", "2025-08-20 09:00", 24000, 0, "RAS");
            service.AjouterCheck(locId, "apres", "2025-08-22 18:00", 24300, 0, "RAS");

            int count = service.GetId("SELECT COUNT(*) FROM location_check WHERE location_id=" + locId);
            Assert.Equal(2, count);
        }

        [Fact]
        public void AjouterEntretien_AjouteLigne()
        {
            var service = TestHelpers.CreateService();
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int before = service.GetId("SELECT COUNT(*) FROM entretien");
            service.AjouterEntretien(idVoiture, "2025-08-15", "Vidange", 24500, 50);
            int after = service.GetId("SELECT COUNT(*) FROM entretien");
            Assert.Equal(before + 1, after);
        }

        [Fact]
        public void OuvrirReparation_AjouteLigne()
        {
            var service = TestHelpers.CreateService();
            int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");
            int before = service.GetId("SELECT COUNT(*) FROM reparation");
            service.OuvrirReparation(idBus, "2025-08-16", "Pneus");
            int after = service.GetId("SELECT COUNT(*) FROM reparation");
            Assert.Equal(before + 1, after);
        }

        [Fact]
        public void AjouterEtInscrireFormation_Success()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            service.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation voiture");
            int idFormation = service.GetId("SELECT id FROM formation WHERE description='Formation voiture'");
            service.InscrirePersonneFormation(idFormation, idClient);
            int count = service.GetId($"SELECT COUNT(*) FROM inscription_formation WHERE formation_id={idFormation} AND personne_id={idClient}");
            Assert.Equal(1, count);
        }

        [Fact]
        public void ListLocations_And_ListerFormations_WriteConsole()
        {
            var service = TestHelpers.CreateService();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int locId = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");

            using var sw = new StringWriter();
            Console.SetOut(sw);
            service.ListLocations();
            service.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation test");
            int idFormation = service.GetId("SELECT id FROM formation WHERE description='Formation test'");
            service.InscrirePersonneFormation(idFormation, idClient);
            service.ListerFormations();
            var output = sw.ToString();
            Assert.Contains("Formation", output);
            Assert.Contains("Client:", output);
        }

        [Fact]
        public void GetId_ReturnsExpectedScalar()
        {
            var service = TestHelpers.CreateService();
            int one = service.GetId("SELECT 1");
            Assert.Equal(1, one);
        }
    }
}
