using TrainingPlanService.Api.Contracts;
using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITrainingPlanRepository, InMemoryTrainingPlanRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var plans = app.MapGroup("/api/trainingplans");

plans.MapPost("/", (CreateTrainingPlanRequest request, ITrainingPlanRepository repo) =>
{
    try
    {
        var exercises = (request.Exercises ?? [])
            .Select(e => new Exercise(e.Name, e.Sets, e.Reps));
        var plan = new TrainingPlan(request.MemberId, request.Name, exercises);

        repo.Add(plan);
        return Results.Created($"/api/trainingplans/{plan.Id}", plan.ToResponse());
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

plans.MapGet("/", (Guid? trainerId, ITrainingPlanRepository repo) =>
{
    var result = trainerId is null ? repo.GetAll() : repo.GetByTrainerId(trainerId.Value);
    return Results.Ok(result.Select(p => p.ToResponse()));
});

plans.MapGet("/{id:guid}", (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = repo.GetById(id);
    return plan is null ? Results.NotFound() : Results.Ok(plan.ToResponse());
});

plans.MapPut("/{id:guid}/trainer", (Guid id, AssignTrainerRequest request, ITrainingPlanRepository repo) =>
{
    var plan = repo.GetById(id);
    if (plan is null) return Results.NotFound();

    try
    {
        plan.AssignTrainer(request.TrainerId);
        return Results.Ok(plan.ToResponse());
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

plans.MapPost("/{id:guid}/pause", (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = repo.GetById(id);
    if (plan is null) return Results.NotFound();

    try
    {
        plan.Pause();
        return Results.Ok(plan.ToResponse());
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

plans.MapPost("/{id:guid}/resume", (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = repo.GetById(id);
    if (plan is null) return Results.NotFound();

    try
    {
        plan.Resume();
        return Results.Ok(plan.ToResponse());
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { error = ex.Message });
    }
});

app.Run();