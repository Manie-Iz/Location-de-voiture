using System;
using Microsoft.Data.Sqlite;
using Xunit;
using POO;

namespace POO.Tests
{
    public class LocationServiceTests
    {
        [Fact]
        public void CreerLocation_VoitureSansChauffeur_Reussie()
        {
            var service = TestHelpers.CreateLocationService(out var conn);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            int idLoc = service.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");
            Assert.True(idLoc > 0);

            long count = TestHelpers.ScalarLong(conn, $"SELECT COUNT(*) FROM location WHERE id={idLoc}");
            Assert.Equal(1, count);
        }

        [Fact]
        public void CreerLocation_BusSansChauffeur_Erreur()
        {
            var service = TestHelpers.CreateLocationService(out _);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idBus = service.GetId("SELECT id FROM vehicule WHERE immat='2-BUS-456'");

            Assert.Throws<BusinessRuleException>(() =>
                service.CreerLocation(idBus, idClient, null, "2025-09-01 09:00", "2025-09-01 18:00"));
        }

        [Fact]
        public void Chevauchement_MemeVehicule_ClientDifferent_Interdit()
        {
            var service = TestHelpers.CreateLocationService(out _);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            service.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");

            int idClient2 = service.GetId("INSERT INTO personne(nom,type,actif) VALUES('Client B','client',1); SELECT last_insert_rowid();");
            service.GetId($"INSERT INTO personne_permis(personne_id,permis_code) VALUES({idClient2},'B'); SELECT 1;");

            Assert.Throws<BusinessRuleException>(() =>
                service.CreerLocation(idVoiture, idClient2, null, "2025-08-20 12:00", "2025-08-22 12:00"));
        }

        [Fact]
        public void Chevauchement_Adjacent_Autorise()
        {
            var service = TestHelpers.CreateLocationService(out var conn);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            service.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-20 10:00");
            int id2 = service.CreerLocation(idVoiture, idClient, null, "2025-08-20 10:00", "2025-08-20 11:00");

            long count = TestHelpers.ScalarLong(conn, $"SELECT COUNT(*) FROM location WHERE vehicule_id={idVoiture}");
            Assert.Equal(2, count);
            Assert.True(id2 > 0);
        }

        [Fact]
        public void UniqueIndex_ExactSamePeriod_DeclencheErreurSqlite()
        {
            var service = TestHelpers.CreateLocationService(out var conn);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            service.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-20 11:00");

            Assert.Throws<SqliteException>(() =>
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"INSERT INTO location(vehicule_id,client_id,chauffeur_id,debut,fin,statut)
                                    VALUES ($v,$c,NULL,$d,$f,'reservee')";
                cmd.Parameters.AddWithValue("$v", idVoiture);
                cmd.Parameters.AddWithValue("$c", idClient);
                cmd.Parameters.AddWithValue("$d", "2025-08-20 09:00");
                cmd.Parameters.AddWithValue("$f", "2025-08-20 11:00");
                cmd.ExecuteNonQuery();
            });
        }

        [Fact]
        public void MemePeriode_AutreVehicule_Reussit()
        {
            var service = TestHelpers.CreateLocationService(out var conn);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture1 = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");
            int idVoiture2 = service.GetId("INSERT INTO vehicule(immat,type,statut,permis_requis_code,chauffeur_obligatoire) VALUES('3-XYZ-999','voiture','dispo','B',0); SELECT last_insert_rowid();");

            service.CreerLocation(idVoiture1, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");
            int idLoc2 = service.CreerLocation(idVoiture2, idClient, null, "2025-08-20 09:00", "2025-08-22 18:00");

            Assert.True(idLoc2 > 0);
        }

        [Fact]
        public void MemePersonne_MemeVehicule_AutrePeriode_Reussit()
        {
            var service = TestHelpers.CreateLocationService(out var conn);
            int idClient = service.GetId("SELECT id FROM personne WHERE nom='Alice Martin'");
            int idVoiture = service.GetId("SELECT id FROM vehicule WHERE immat='1-ABC-123'");

            service.CreerLocation(idVoiture, idClient, null, "2025-08-20 09:00", "2025-08-20 11:00");
            int idLoc2 = service.CreerLocation(idVoiture, idClient, null, "2025-08-20 11:00", "2025-08-20 12:00");

            Assert.True(idLoc2 > 0);
        }
    }
}
