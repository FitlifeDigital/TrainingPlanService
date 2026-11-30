using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Contracts;

public record ExerciseRequest(string Name, int Sets, int Reps);
public record CreateTrainingPlanRequest(string Name, List<ExerciseRequest>? Exercises);

public record ExerciseResponse(string Name, int Sets, int Reps);
public record TrainingPlanResponse(Guid Id, string Name, IReadOnlyList<ExerciseResponse> Exercises);

public static class TrainingPlanMapping
{
    public static TrainingPlanResponse ToResponse(this TrainingPlan plan) =>
        new(plan.Id, plan.Name,
            plan.Exercises.Select(e => new ExerciseResponse(e.Name, e.Sets, e.Reps)).ToList());
}