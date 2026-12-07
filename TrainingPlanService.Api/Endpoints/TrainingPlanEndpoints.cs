using System.Security.Claims;
using TrainingPlanService.Api.Auth;
using TrainingPlanService.Api.Contracts;
using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

namespace TrainingPlanService.Api.Endpoints;

public static class TrainingPlanEndpoints
{
    public static void MapTrainingPlanEndpoints(this IEndpointRouteBuilder app)
    {
        var plans = app.MapGroup("/api/trainingplans").RequireAuthorization();

        plans.MapPost("/", CreateAsync);
        plans.MapGet("/", GetAllAsync);
        plans.MapGet("/{id:guid}", GetByIdAsync);
        plans.MapPut("/{id:guid}/trainer", AssignTrainerAsync);
        plans.MapPost("/{id:guid}/pause", PauseAsync);
        plans.MapPost("/{id:guid}/resume", ResumeAsync);
    }

    public static async Task<IResult> CreateAsync(
        CreateTrainingPlanRequest request,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        if (!user.HasRole("trainer"))
            return Results.Forbid();

        try
        {
            var exercises = (request.Exercises ?? [])
                .Select(e => new Exercise(e.Name, e.Sets, e.Reps));
            var plan = new TrainingPlan(request.MemberId, request.Name, exercises);

            await repo.AddAsync(plan);
            return Results.Created($"/api/trainingplans/{plan.Id}", plan.ToResponse());
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    public static async Task<IResult> GetAllAsync(
        Guid? trainerId,
        Guid? memberId,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        if (trainerId is not null)
        {
            if (!user.IsTrainer(trainerId.Value))
                return Results.Forbid();

            var trainerPlans = await repo.GetByTrainerIdAsync(trainerId.Value);
            return Results.Ok(trainerPlans.Select(p => p.ToResponse()));
        }

        if (memberId is not null)
        {
            if (!user.IsMember(memberId.Value) && !user.HasRole("trainer") && !user.HasRole("service"))
                return Results.Forbid();

            var memberPlans = await repo.GetByMemberIdAsync(memberId.Value);
            return Results.Ok(memberPlans.Select(p => p.ToResponse()));
        }

        if (!user.HasRole("trainer") && !user.HasRole("service"))
            return Results.Forbid();

        var all = await repo.GetAllAsync();
        return Results.Ok(all.Select(p => p.ToResponse()));
    }

    public static async Task<IResult> GetByIdAsync(
        Guid id,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        var plan = await repo.GetByIdAsync(id);
        if (plan is null) return Results.NotFound();
        if (!user.CanView(plan)) return Results.Forbid();

        return Results.Ok(plan.ToResponse());
    }

    public static async Task<IResult> AssignTrainerAsync(
        Guid id,
        AssignTrainerRequest request,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        if (request.TrainerId != Guid.Empty && !user.IsTrainer(request.TrainerId))
            return Results.Forbid();
        if (!user.HasRole("trainer"))
            return Results.Forbid();

        var plan = await repo.GetByIdAsync(id);
        if (plan is null) return Results.NotFound();

        try
        {
            plan.AssignTrainer(request.TrainerId);
            await repo.SaveAsync(plan);
            return Results.Ok(plan.ToResponse());
        }
        catch (ArgumentException ex)
        {
            return Results.BadRequest(new { error = ex.Message });
        }
    }

    public static async Task<IResult> PauseAsync(
        Guid id,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        var plan = await repo.GetByIdAsync(id);
        if (plan is null) return Results.NotFound();
        if (!user.CanChangeStatus(plan)) return Results.Forbid();

        try
        {
            plan.Pause();
            await repo.SaveAsync(plan);
            return Results.Ok(plan.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return Results.Conflict(new { error = ex.Message });
        }
    }

    public static async Task<IResult> ResumeAsync(
        Guid id,
        ClaimsPrincipal user,
        ITrainingPlanRepository repo)
    {
        var plan = await repo.GetByIdAsync(id);
        if (plan is null) return Results.NotFound();
        if (!user.CanChangeStatus(plan)) return Results.Forbid();

        try
        {
            plan.Resume();
            await repo.SaveAsync(plan);
            return Results.Ok(plan.ToResponse());
        }
        catch (InvalidOperationException ex)
        {
            return Results.Conflict(new { error = ex.Message });
        }
    }
}
