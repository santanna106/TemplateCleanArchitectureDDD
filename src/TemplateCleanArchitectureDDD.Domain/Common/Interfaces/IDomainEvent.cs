namespace TemplateCleanArchitectureDDD.Domain.Common.Interfaces;

public interface IDomainEvent
{
    DateTime DateOccurred { get; }
}
