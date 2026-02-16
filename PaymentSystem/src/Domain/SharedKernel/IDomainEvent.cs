namespace Domain.SharedKernel
{
    public interface IDomainEvent
    {
        DateTime OccurredOn { get; }
    }
}
