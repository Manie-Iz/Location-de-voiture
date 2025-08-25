using Xunit;
using POO;

namespace POO.Tests
{
    public class FormationServiceTests
    {
        [Fact]
        public void AjouterEtInscrireFormation_Fonctionne()
        {
            var service = TestHelpers.CreateFormationService(out var conn);
            var locSvc = new LocationService(conn);

            service.AjouterFormation("B", "2025-10-01", "2025-10-05", "Formation B");
            int idFormation = locSvc.GetId("SELECT id FROM formation WHERE description='Formation B'");

            int idClient = locSvc.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            service.InscrirePersonneFormation(idFormation, idClient);

            long count = TestHelpers.ScalarLong(conn, $"SELECT COUNT(*) FROM inscription_formation WHERE formation_id={idFormation} AND personne_id={idClient}");
            Assert.Equal(1, count);
        }

        [Fact]
        public void FormationUnique_ParDescriptionEtPeriode_Idempotent()
        {
            var service = TestHelpers.CreateFormationService(out var conn);
            var locSvc = new LocationService(conn);

            service.AjouterFormation("B", "2025-11-01", "2025-11-05", "Formation Unique");
            service.AjouterFormation("B", "2025-11-01", "2025-11-05", "Formation Unique");

            long count = TestHelpers.ScalarLong(conn, "SELECT COUNT(*) FROM formation WHERE description='Formation Unique' AND date_debut='2025-11-01' AND date_fin='2025-11-05'");
            Assert.Equal(1, count);
        }
    }
}
