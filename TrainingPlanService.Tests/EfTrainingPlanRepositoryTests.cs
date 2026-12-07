using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;
using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Tests;

public class EfTrainingPlanRepositoryTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17").Build();

    public Task InitializeAsync() => _db.StartAsync();
    public Task DisposeAsync() => _db.DisposeAsync().AsTask();

    private TrainingPlanDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<TrainingPlanDbContext>()
            .UseNpgsql(_db.GetConnectionString())
            .Options;
        var context = new TrainingPlanDbContext(options);
        context.Database.Migrate();
        return context;
    }

    private static TrainingPlan CreatePlan(string name = "Styrke", Guid? memberId = null) =>
        new(memberId ?? Guid.NewGuid(), name,
        [
            new Exercise("Squat", 3, 10),
            new Exercise("Bænkpres", 3, 8)
        ]);

    [Fact]
    public async Task Plan_with_exercises_is_saved_and_read_back()
    {
        var plan = CreatePlan();

        await using (var ctx = CreateContext())
            await new EfTrainingPlanRepository(ctx).AddAsync(plan);

        await using (var ctx = CreateContext())
        {
            var loaded = await new EfTrainingPlanRepository(ctx).GetByIdAsync(plan.Id);

            Assert.NotNull(loaded);
            Assert.Equal("Styrke", loaded!.Name);
            Assert.Equal(plan.MemberId, loaded.MemberId);
            Assert.Equal(PlanStatus.Active, loaded.Status);
            Assert.Equal(2, loaded.Exercises.Count);
            Assert.Contains(loaded.Exercises, e => e.Name == "Bænkpres" && e.Sets == 3 && e.Reps == 8);
        }
    }

    [Fact]
    public async Task Paused_status_and_trainer_are_persisted()
    {
        var plan = CreatePlan();
        var trainerId = Guid.NewGuid();

        await using (var ctx = CreateContext())
            await new EfTrainingPlanRepository(ctx).AddAsync(plan);

        await using (var ctx = CreateContext())
        {
            var repo = new EfTrainingPlanRepository(ctx);
            var loaded = (await repo.GetByIdAsync(plan.Id))!;
            loaded.Pause();
            loaded.AssignTrainer(trainerId);
            await repo.SaveAsync(loaded);
        }

        await using (var ctx = CreateContext())
        {
            var reloaded = await new EfTrainingPlanRepository(ctx).GetByIdAsync(plan.Id);

            Assert.Equal(PlanStatus.Paused, reloaded!.Status);
            Assert.Equal(trainerId, reloaded.TrainerId);
        }
    }

    [Fact]
    public async Task GetByTrainerId_only_returns_that_trainers_plans()
    {
        var trainerId = Guid.NewGuid();
        var mine = CreatePlan("Min");
        mine.AssignTrainer(trainerId);

        await using var ctx = CreateContext();
        var repo = new EfTrainingPlanRepository(ctx);
        await repo.AddAsync(mine);
        await repo.AddAsync(CreatePlan("Andens"));

        var result = await repo.GetByTrainerIdAsync(trainerId);

        Assert.Single(result);
        Assert.Equal("Min", result[0].Name);
    }
    [Fact]
    public async Task DatabaseHealthCheck_returns_healthy_when_database_is_running()
    {
        await using var ctx = CreateContext();
        var check = new DatabaseHealthCheck(ctx);

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Healthy, result.Status);
    }

    [Fact]
    public async Task DatabaseHealthCheck_returns_unhealthy_when_database_is_unreachable()
    {
        var options = new DbContextOptionsBuilder<TrainingPlanDbContext>()
            .UseNpgsql("Host=localhost;Port=1;Database=trainingplans;Username=postgres;Password=dev;Timeout=1")
            .Options;
        await using var ctx = new TrainingPlanDbContext(options);
        var check = new DatabaseHealthCheck(ctx);

        var result = await check.CheckHealthAsync(new HealthCheckContext());

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
    }
}