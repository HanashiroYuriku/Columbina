using Columbina.Infrastructure.Data;
using Columbina.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Columbina.IntegrationTests.Persistence;

// Fails when an entity or EF configuration changed without a new migration (ROADMAP B1).
// Same check as `dotnet ef migrations has-pending-model-changes`; needs no database or Docker.
public class MigrationSnapshotTests
{
    [Fact]
    public void Model_MatchesLatestMigrationSnapshot()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySql("Server=localhost;Database=unused", ServerVersion.Parse(ApiFactory.ServerVersion))
            .Options;
        using var context = new ApplicationDbContext(options);

        var snapshotModel = context.GetService<IMigrationsAssembly>().ModelSnapshot?.Model;
        Assert.NotNull(snapshotModel);
        if (snapshotModel is IMutableModel mutableModel)
        {
            snapshotModel = mutableModel.FinalizeModel();
        }
        snapshotModel = context.GetService<IModelRuntimeInitializer>().Initialize(snapshotModel);

        var differences = context.GetService<IMigrationsModelDiffer>().GetDifferences(
            snapshotModel.GetRelationalModel(),
            context.GetService<IDesignTimeModel>().Model.GetRelationalModel());

        Assert.True(differences.Count == 0,
            "The model has changes without a migration. Run `dotnet ef migrations add <Name>`. Pending: "
            + string.Join(", ", differences.Select(d => d.GetType().Name)));
    }
}
