using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public interface ITrainingPlanRepository
{
    void Add(TrainingPlan plan);
    IReadOnlyList<TrainingPlan> GetAll();
    IReadOnlyList<TrainingPlan> GetByTrainerId(Guid trainerId);
    TrainingPlan? GetById(Guid id);
}