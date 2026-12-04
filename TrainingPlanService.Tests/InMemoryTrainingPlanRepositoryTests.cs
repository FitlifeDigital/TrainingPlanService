using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Tests;

public class InMemoryTrainingPlanRepositoryTests
{
    private static TrainingPlan CreatePlan(string name = "Styrke") =>
        new(Guid.NewGuid(), name, [new Exercise("Squat", 3, 10)]);

    [Fact]
    public async Task Add_ThenGetById_ReturnsPlan()
    {
        var repo = new InMemoryTrainingPlanRepository();
        var plan = CreatePlan();

        await repo.AddAsync(plan);

        Assert.Same(plan, await repo.GetByIdAsync(plan.Id));
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        var repo = new InMemoryTrainingPlanRepository();

        Assert.Null(await repo.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAll_ReturnsAllAddedPlans()
    {
        var repo = new InMemoryTrainingPlanRepository();
        await repo.AddAsync(CreatePlan("A"));
        await repo.AddAsync(CreatePlan("B"));

        Assert.Equal(2, (await repo.GetAllAsync()).Count);
    }

    [Fact]
    public async Task GetByTrainerId_ReturnsOnlyPlansForThatTrainer()
    {
        var repo = new InMemoryTrainingPlanRepository();
        var trainerId = Guid.NewGuid();
        var mine = CreatePlan("Min");
        mine.AssignTrainer(trainerId);
        await repo.AddAsync(mine);
        await repo.AddAsync(CreatePlan("Andens"));

        var result = await repo.GetByTrainerIdAsync(trainerId);

        Assert.Single(result);
        Assert.Same(mine, result[0]);
    }
}