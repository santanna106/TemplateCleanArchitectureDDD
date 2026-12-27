using TemplateCleanArchitectureDDD.Domain.Common.Interfaces;

namespace TemplateCleanArchitectureDDD.Domain.Common.Base;

public abstract record class DomainEventBase : IDomainEvent
{
    public DateTime DateOccurred { get; protected set; } = DateTime.UtcNow;
}

