using System;
using System.Collections.Generic;
using System.Text;

namespace TemplateCleanArchitectureDDD.Domain.Common.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents,
                       CancellationToken ct = default);
}
