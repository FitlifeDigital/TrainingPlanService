using Microsoft.EntityFrameworkCore;
using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public class EfTrainingPlanRepository(TrainingPlanDbContext db) : ITrainingPlanRepository
{
    public async Task AddAsync(TrainingPlan plan)
    {
        db.TrainingPlans.Add(plan);
        await db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<TrainingPlan>> GetAllAsync() =>
        await db.TrainingPlans.ToListAsync();

    public async Task<IReadOnlyList<TrainingPlan>> GetByTrainerIdAsync(Guid trainerId) =>
        await db.TrainingPlans.Where(p => p.TrainerId == trainerId).ToListAsync();

    public async Task<IReadOnlyList<TrainingPlan>> GetByMemberIdAsync(Guid memberId) =>
        await db.TrainingPlans.Where(p => p.MemberId == memberId).ToListAsync();

    public Task<TrainingPlan?> GetByIdAsync(Guid id) =>
        db.TrainingPlans.FirstOrDefaultAsync(p => p.Id == id);

    public Task SaveAsync(TrainingPlan plan) => db.SaveChangesAsync();
}
