namespace TrainingPlanService.Api.Domain;

public class TrainingPlan
{
    private readonly List<Exercise> _exercises = [];

    public Guid Id { get; } = Guid.NewGuid();
    public Guid MemberId { get; }
    public Guid? TrainerId { get; private set; }
    public string Name { get; }
    public IReadOnlyList<Exercise> Exercises => _exercises;
    public PlanStatus Status { get; private set; } = PlanStatus.Active;

    private TrainingPlan() { Name = string.Empty; }

    public TrainingPlan(Guid memberId, string name, IEnumerable<Exercise> exercises)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("En træningsplan skal høre til et medlem.", nameof(memberId));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Navn må ikke være tomt.", nameof(name));

        var list = exercises.ToList();
        if (list.Count == 0)
            throw new ArgumentException("En træningsplan skal have mindst én øvelse.", nameof(exercises));

        MemberId = memberId;
        Name = name;
        _exercises.AddRange(list);
    }

    public void AssignTrainer(Guid trainerId)
    {
        if (trainerId == Guid.Empty)
            throw new ArgumentException("Træner-id må ikke være tomt.", nameof(trainerId));
        TrainerId = trainerId;
    }

    public void Pause()
    {
        if (Status != PlanStatus.Active)
            throw new InvalidOperationException("Kun en aktiv plan kan sættes på pause.");
        Status = PlanStatus.Paused;
    }

    public void Resume()
    {
        if (Status != PlanStatus.Paused)
            throw new InvalidOperationException("Kun en plan på pause kan genoptages.");
        Status = PlanStatus.Active;
    }
}