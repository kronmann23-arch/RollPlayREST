using Microsoft.EntityFrameworkCore;
using RollPlayREST.Datas;

namespace XunitTestRollPlay
{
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
