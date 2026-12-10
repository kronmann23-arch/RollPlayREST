using Microsoft.EntityFrameworkCore;
using RollPlayREST.Datas;

namespace XunitTestRollPlay
{
    // Each call gives a new, empty in-memory database, so tests never share data
    internal static class TestDb
    {
        public static DbContextOptions<RollPlayDbContext> CreateOptions()
        {
            return new DbContextOptionsBuilder<RollPlayDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        public static RollPlayDbContext CreateContext()
        {
            return new RollPlayDbContext(CreateOptions());
        }
    }
}
