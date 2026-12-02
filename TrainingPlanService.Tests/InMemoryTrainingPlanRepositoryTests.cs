using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Tests;

public class InMemoryTrainingPlanRepositoryTests
{
    private static TrainingPlan CreatePlan(string name = "Styrke") =>
        new(Guid.NewGuid(), name, [new Exercise("Squat", 3, 10)]);

    [Fact]
    public void Add_ThenGetById_ReturnsPlan()
    {
        var repo = new InMemoryTrainingPlanRepository();
        var plan = CreatePlan();

        repo.Add(plan);

        Assert.Same(plan, repo.GetById(plan.Id));
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        var repo = new InMemoryTrainingPlanRepository();

        Assert.Null(repo.GetById(Guid.NewGuid()));
    }

    [Fact]
    public void GetAll_ReturnsAllAddedPlans()
    {
        var repo = new InMemoryTrainingPlanRepository();
        repo.Add(CreatePlan("A"));
        repo.Add(CreatePlan("B"));

        Assert.Equal(2, repo.GetAll().Count);
    }
}