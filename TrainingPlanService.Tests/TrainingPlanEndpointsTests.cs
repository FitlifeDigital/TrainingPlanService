using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using TrainingPlanService.Api.Contracts;
using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Endpoints;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Tests;

public class TrainingPlanEndpointsTests
{
    private static ClaimsPrincipal CreateUser(Guid userId, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        };
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestJwt"));
    }

    private static TrainingPlan CreatePlan(Guid memberId, Guid? trainerId = null)
    {
        var plan = new TrainingPlan(memberId, "Styrke", [new Exercise("Squat", 3, 10)]);
        if (trainerId is not null)
            plan.AssignTrainer(trainerId.Value);
        return plan;
    }

    [Fact]
    public async Task GetById_returns_404_when_plan_does_not_exist()
    {
        var repo = new Mock<ITrainingPlanRepository>();
        repo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((TrainingPlan?)null);
        var user = CreateUser(Guid.NewGuid(), "trainer");

        var result = await TrainingPlanEndpoints.GetByIdAsync(Guid.NewGuid(), user, repo.Object);

        Assert.IsType<NotFound>(result);
    }

    [Fact]
    public async Task GetById_returns_plan_when_member_fetches_own_plan()
    {
        var memberId = Guid.NewGuid();
        var plan = CreatePlan(memberId);
        var repo = new Mock<ITrainingPlanRepository>();
        repo.Setup(r => r.GetByIdAsync(plan.Id)).ReturnsAsync(plan);
        var user = CreateUser(memberId, "member");

        var result = await TrainingPlanEndpoints.GetByIdAsync(plan.Id, user, repo.Object);

        var ok = Assert.IsType<Ok<TrainingPlanResponse>>(result);
        Assert.Equal(plan.Id, ok.Value!.Id);
    }

    [Fact]
    public async Task GetById_returns_403_when_member_fetches_another_members_plan()
    {
        var theisId = Guid.NewGuid();
        var mikkelId = Guid.NewGuid();
        var theisPlan = CreatePlan(theisId);
        var repo = new Mock<ITrainingPlanRepository>();
        repo.Setup(r => r.GetByIdAsync(theisPlan.Id)).ReturnsAsync(theisPlan);
        var mikkel = CreateUser(mikkelId, "member");

        var result = await TrainingPlanEndpoints.GetByIdAsync(theisPlan.Id, mikkel, repo.Object);

        Assert.IsType<ForbidHttpResult>(result);
    }

    [Fact]
    public async Task Create_returns_403_and_never_saves_when_member_tries_to_create_plan()
    {
        var memberId = Guid.NewGuid();
        var repo = new Mock<ITrainingPlanRepository>();
        var member = CreateUser(memberId, "member");
        var request = new CreateTrainingPlanRequest(memberId, "Styrke", [new ExerciseRequest("Squat", 3, 10)]);

        var result = await TrainingPlanEndpoints.CreateAsync(request, member, repo.Object);

        Assert.IsType<ForbidHttpResult>(result);
        repo.Verify(r => r.AddAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }

    [Fact]
    public async Task GetAll_returns_403_and_never_queries_repo_when_trainer_requests_another_trainers_plans()
    {
        var trainerA = Guid.NewGuid();
        var trainerB = Guid.NewGuid();
        var repo = new Mock<ITrainingPlanRepository>();
        var user = CreateUser(trainerA, "trainer");

        var result = await TrainingPlanEndpoints.GetAllAsync(trainerB, null, user, repo.Object);

        Assert.IsType<ForbidHttpResult>(result);
        repo.Verify(r => r.GetByTrainerIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Pause_saves_changes_when_member_pauses_own_plan()
    {
        var memberId = Guid.NewGuid();
        var plan = CreatePlan(memberId);
        var repo = new Mock<ITrainingPlanRepository>();
        repo.Setup(r => r.GetByIdAsync(plan.Id)).ReturnsAsync(plan);
        var member = CreateUser(memberId, "member");

        var result = await TrainingPlanEndpoints.PauseAsync(plan.Id, member, repo.Object);

        var ok = Assert.IsType<Ok<TrainingPlanResponse>>(result);
        Assert.Equal("Paused", ok.Value!.Status);
        repo.Verify(r => r.SaveAsync(plan), Times.Once);
    }

    [Fact]
    public async Task Pause_returns_403_and_never_saves_when_other_member_tries_to_pause()
    {
        var theisId = Guid.NewGuid();
        var mikkelId = Guid.NewGuid();
        var theisPlan = CreatePlan(theisId);
        var repo = new Mock<ITrainingPlanRepository>();
        repo.Setup(r => r.GetByIdAsync(theisPlan.Id)).ReturnsAsync(theisPlan);
        var mikkel = CreateUser(mikkelId, "member");

        var result = await TrainingPlanEndpoints.PauseAsync(theisPlan.Id, mikkel, repo.Object);

        Assert.IsType<ForbidHttpResult>(result);
        repo.Verify(r => r.SaveAsync(It.IsAny<TrainingPlan>()), Times.Never);
    }
}
