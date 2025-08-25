using Xunit;
using POO;
using System.Data;

namespace POO.Tests
{
    public class DbTests
    {
        [Fact]
        public void Open_RetourneConnexionOuverte()
        {
            using var conn = Db.Open();
            Assert.Equal(ConnectionState.Open, conn.State);
        }
    }
}
