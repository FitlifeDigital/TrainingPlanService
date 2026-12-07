using Microsoft.EntityFrameworkCore;
using TrainingPlanService.Api.Contracts;
using TrainingPlanService.Api.Domain;
using TrainingPlanService.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<ITrainingPlanRepository, EfTrainingPlanRepository>();
builder.Services.AddDbContext<TrainingPlanDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("TrainingPlanDb")));
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>("database");

var app = builder.Build();

if (!app.Environment.IsEnvironment("Testing"))
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<TrainingPlanDbContext>().Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var plans = app.MapGroup("/api/trainingplans");

plans.MapPost("/", async (CreateTrainingPlanRequest request, ITrainingPlanRepository repo) =>
{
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
});

plans.MapGet("/", async (Guid? trainerId, ITrainingPlanRepository repo) =>
{
    var result = trainerId is null
        ? await repo.GetAllAsync()
        : await repo.GetByTrainerIdAsync(trainerId.Value);
    return Results.Ok(result.Select(p => p.ToResponse()));
});

plans.MapGet("/{id:guid}", async (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = await repo.GetByIdAsync(id);
    return plan is null ? Results.NotFound() : Results.Ok(plan.ToResponse());
});

plans.MapPut("/{id:guid}/trainer", async (Guid id, AssignTrainerRequest request, ITrainingPlanRepository repo) =>
{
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
});

plans.MapPost("/{id:guid}/pause", async (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = await repo.GetByIdAsync(id);
    if (plan is null) return Results.NotFound();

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
});

plans.MapPost("/{id:guid}/resume", async (Guid id, ITrainingPlanRepository repo) =>
{
    var plan = await repo.GetByIdAsync(id);
    if (plan is null) return Results.NotFound();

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
});

app.MapHealthChecks("/health");

app.Run();