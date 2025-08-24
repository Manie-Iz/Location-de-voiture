using System;
using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class RentalServiceTests
    {
        private IRentalService GetServiceWithDb()
        {
            var conn = new SqliteConnection("Data Source=:memory:");
            conn.Open();
            Schema.Ensure(conn);
            DataSeeder.Seed(conn);
            return new RentalService(conn);
        }

        [Fact]
        public void CreerLocation_VoitureSansChauffeur_Success()
        {
            var service = GetServiceWithDb();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int locId = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");
            Assert.True(locId > 0);
        }

        [Fact]
        public void CreerLocation_BusSansChauffeur_ThrowsBusinessRuleException()
        {
            var service = GetServiceWithDb();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");
            Assert.Throws<BusinessRuleException>(() =>
                service.CreerLocation(idBus, idClient, null, "2025-09-01", "2025-09-01"));
        }

        [Fact]
        public void AjouterCheck_EnregistreControle()
        {
            var service = GetServiceWithDb();
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int locId = service.CreerLocation(idVoiture, idClient, null, "2025-08-20", "2025-08-22");
            service.AjouterCheck(locId, "avant", "2025-08-20 09:00", 24000, 0, "RAS");
            int count = service.GetId("SELECT COUNT(*) FROM location_check WHERE location_id=" + locId);
            Assert.Equal(1, count);
        }

        [Fact]
        public void AjouterFormation_InscritFormation()
        {
            var service = GetServiceWithDb();
            service.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation voiture");
            int count = service.GetId("SELECT COUNT(*) FROM formation WHERE description='Formation voiture'");
            Assert.Equal(1, count);
        }
    }
}