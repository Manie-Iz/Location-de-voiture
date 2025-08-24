using Xunit;
using POO;

namespace POO.Tests
{
    public class DbTests
    {
        [Fact]
        public void Open_ReturnsOpenConnection()
        {
            using var conn = Db.Open();
            Assert.Equal(System.Data.ConnectionState.Open, conn.State);
        }
    }
}