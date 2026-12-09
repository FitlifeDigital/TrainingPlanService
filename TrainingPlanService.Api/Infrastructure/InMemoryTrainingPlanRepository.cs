using System.Collections.Concurrent;
using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public class InMemoryTrainingPlanRepository : ITrainingPlanRepository
{
    private readonly ConcurrentDictionary<Guid, TrainingPlan> _plans = new();

    public Task AddAsync(TrainingPlan plan)
    {
        _plans[plan.Id] = plan;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<TrainingPlan>> GetAllAsync() =>
        Task.FromResult<IReadOnlyList<TrainingPlan>>(_plans.Values.ToList());

    public Task<IReadOnlyList<TrainingPlan>> GetByTrainerIdAsync(Guid trainerId) =>
        Task.FromResult<IReadOnlyList<TrainingPlan>>(
            _plans.Values.Where(p => p.TrainerId == trainerId).ToList());

    public Task<IReadOnlyList<TrainingPlan>> GetByMemberIdAsync(Guid memberId) =>
        Task.FromResult<IReadOnlyList<TrainingPlan>>(
            _plans.Values.Where(p => p.MemberId == memberId).ToList());

    public Task<TrainingPlan?> GetByIdAsync(Guid id) =>
        Task.FromResult(_plans.TryGetValue(id, out var plan) ? plan : null);

    public Task SaveAsync(TrainingPlan plan) => Task.CompletedTask;
}
