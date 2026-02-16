using MediatR;

namespace Domain.SharedKernel
{
    public abstract class AggregateRoot
    {
        /*private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void AddDomainEvent(IDomainEvent eventItem)
        {
            _domainEvents.Add(eventItem);
        }

        // Remove a domain event from the collection
        public void RemoveDomainEvent(IDomainEvent eventItem)
        {
            _domainEvents.Remove(eventItem);
        }

        // Clear all domain events
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }*/

        private readonly List<INotification> _domainEvents = new();
        
        // Expose read-only collection of domain events
        public IReadOnlyCollection<INotification> DomainEvents => _domainEvents.AsReadOnly();
 
        // Add a domain event to the collection
        protected void AddDomainEvent(INotification eventItem)
        {
            _domainEvents.Add(eventItem);
        }
 
        // Remove a domain event from the collection
        public void RemoveDomainEvent(INotification eventItem)
        {
            _domainEvents?.Remove(eventItem);
        }
 
        // Clear all domain events
        public void ClearDomainEvents()
        {
            _domainEvents?.Clear();
        }
        
    }

}
