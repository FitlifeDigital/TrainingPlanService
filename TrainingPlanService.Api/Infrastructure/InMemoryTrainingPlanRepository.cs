using System.Collections.Concurrent;
using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public class InMemoryTrainingPlanRepository : ITrainingPlanRepository
{
    private readonly ConcurrentDictionary<Guid, TrainingPlan> _plans = new();

    public void Add(TrainingPlan plan) => _plans[plan.Id] = plan;

    public IReadOnlyList<TrainingPlan> GetAll() => _plans.Values.ToList();

    public IReadOnlyList<TrainingPlan> GetByTrainerId(Guid trainerId) =>
        _plans.Values.Where(p => p.TrainerId == trainerId).ToList();

    public TrainingPlan? GetById(Guid id) =>
        _plans.TryGetValue(id, out var plan) ? plan : null;
}