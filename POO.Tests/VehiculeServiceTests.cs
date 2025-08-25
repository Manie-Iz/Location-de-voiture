using Xunit;
using POO;

namespace POO.Tests
{
    public class VehiculeServiceTests
    {
        [Fact]
        public void AjouterEntretien_AjouteUneLigne()
        {
            var service = TestHelpers.CreateVehiculeService(out var conn);
            int idVoiture = new LocationService(conn).GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            long before = TestHelpers.ScalarLong(conn, "SELECT COUNT(*) FROM entretien");
            service.AjouterEntretien(idVoiture, "2025-08-15", "Vidange", 24500, 50);
            long after = TestHelpers.ScalarLong(conn, "SELECT COUNT(*) FROM entretien");
            Assert.Equal(before + 1, after);
        }

        [Fact]
        public void OuvrirReparation_AjouteUneLigne()
        {
            var service = TestHelpers.CreateVehiculeService(out var conn);
            int idBus = new LocationService(conn).GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");
            long before = TestHelpers.ScalarLong(conn, "SELECT COUNT(*) FROM reparation");
            service.OuvrirReparation(idBus, "2025-08-16", "Pneus");
            long after = TestHelpers.ScalarLong(conn, "SELECT COUNT(*) FROM reparation");
            Assert.Equal(before + 1, after);
        }
    }
}
