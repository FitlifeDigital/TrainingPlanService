using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public interface ITrainingPlanRepository
{
    Task AddAsync(TrainingPlan plan);
    Task<IReadOnlyList<TrainingPlan>> GetAllAsync();
    Task<IReadOnlyList<TrainingPlan>> GetByTrainerIdAsync(Guid trainerId);
    Task<IReadOnlyList<TrainingPlan>> GetByMemberIdAsync(Guid memberId);
    Task<TrainingPlan?> GetByIdAsync(Guid id);
    Task SaveAsync(TrainingPlan plan);
}
