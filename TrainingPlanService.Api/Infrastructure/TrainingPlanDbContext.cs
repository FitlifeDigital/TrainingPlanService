using Microsoft.EntityFrameworkCore;
using TrainingPlanService.Api.Domain;

namespace TrainingPlanService.Api.Infrastructure;

public class TrainingPlanDbContext(DbContextOptions<TrainingPlanDbContext> options) : DbContext(options)
{
    public DbSet<TrainingPlan> TrainingPlans => Set<TrainingPlan>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<TrainingPlan>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Id).ValueGeneratedNever();
            e.Property(p => p.MemberId).IsRequired();
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(p => p.TrainerId);

            e.OwnsMany(p => p.Exercises, x =>
            {
                x.Property(ex => ex.Name).IsRequired().HasMaxLength(100);
                x.Property(ex => ex.Sets).IsRequired();
                x.Property(ex => ex.Reps).IsRequired();
            });
            e.Navigation(p => p.Exercises).UsePropertyAccessMode(PropertyAccessMode.Field);
        });
    }
}