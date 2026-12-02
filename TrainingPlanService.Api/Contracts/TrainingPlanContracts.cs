using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Contracts;

public record ExerciseRequest(string Name, int Sets, int Reps);
public record CreateTrainingPlanRequest(Guid MemberId, string Name, List<ExerciseRequest>? Exercises);
public record AssignTrainerRequest(Guid TrainerId);

public record ExerciseResponse(string Name, int Sets, int Reps);
public record TrainingPlanResponse(
    Guid Id, Guid MemberId, Guid? TrainerId, string Name, string Status,
    IReadOnlyList<ExerciseResponse> Exercises);

public static class TrainingPlanMapping
{
    public static TrainingPlanResponse ToResponse(this TrainingPlan plan) =>
        new(plan.Id, plan.MemberId, plan.TrainerId, plan.Name, plan.Status.ToString(),
            plan.Exercises.Select(e => new ExerciseResponse(e.Name, e.Sets, e.Reps)).ToList());
}