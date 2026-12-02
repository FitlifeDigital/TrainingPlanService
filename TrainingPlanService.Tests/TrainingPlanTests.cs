using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Tests;

public class TrainingPlanTests
{
    private static readonly Guid MemberId = Guid.NewGuid();

    private static TrainingPlan CreatePlan() =>
        new(MemberId, "Styrke", [new Exercise("Squat", 3, 10)]);

    [Fact]
    public void Constructor_ValidInput_CreatesActivePlan()
    {
        var plan = CreatePlan();

        Assert.Equal("Styrke", plan.Name);
        Assert.Equal(MemberId, plan.MemberId);
        Assert.Single(plan.Exercises);
        Assert.Equal(PlanStatus.Active, plan.Status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyName_Throws(string name)
    {
        Assert.Throws<ArgumentException>(() =>
            new TrainingPlan(MemberId, name, [new Exercise("Squat", 3, 10)]));
    }

    [Fact]
    public void Constructor_NoExercises_Throws()
    {
        Assert.Throws<ArgumentException>(() => new TrainingPlan(MemberId, "Styrke", []));
    }

    [Fact]
    public void Constructor_EmptyMemberId_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            new TrainingPlan(Guid.Empty, "Styrke", [new Exercise("Squat", 3, 10)]));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(3, 0)]
    public void Exercise_NonPositiveSetsOrReps_Throws(int sets, int reps)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Exercise("Squat", sets, reps));
    }

    [Fact]
    public void Pause_ActivePlan_BecomesPaused()
    {
        var plan = CreatePlan();

        plan.Pause();

        Assert.Equal(PlanStatus.Paused, plan.Status);
    }

    [Fact]
    public void Pause_AlreadyPaused_Throws()
    {
        var plan = CreatePlan();
        plan.Pause();

        Assert.Throws<InvalidOperationException>(() => plan.Pause());
    }

    [Fact]
    public void Resume_PausedPlan_BecomesActive()
    {
        var plan = CreatePlan();
        plan.Pause();

        plan.Resume();

        Assert.Equal(PlanStatus.Active, plan.Status);
    }

    [Fact]
    public void Resume_ActivePlan_Throws()
    {
        var plan = CreatePlan();

        Assert.Throws<InvalidOperationException>(() => plan.Resume());
    }
    
    [Fact]
    public void NewPlan_HasNoTrainer()
    {
        Assert.Null(CreatePlan().TrainerId);
    }

    [Fact]
    public void AssignTrainer_ValidId_SetsTrainer()
    {
        var plan = CreatePlan();
        var trainerId = Guid.NewGuid();

        plan.AssignTrainer(trainerId);

        Assert.Equal(trainerId, plan.TrainerId);
    }

    [Fact]
    public void AssignTrainer_EmptyId_Throws()
    {
        var plan = CreatePlan();

        Assert.Throws<ArgumentException>(() => plan.AssignTrainer(Guid.Empty));
    }
}