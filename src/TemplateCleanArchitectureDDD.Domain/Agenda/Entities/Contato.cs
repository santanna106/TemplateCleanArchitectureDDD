using TemplateCleanArchitectureDDD.Domain.Agenda.Enums;
using TemplateCleanArchitectureDDD.Domain.Agenda.ValueObjects;
using TemplateCleanArchitectureDDD.Domain.Common.Base;

namespace TemplateCleanArchitectureDDD.Domain.Agenda.Entities;

public sealed class Contato : Entity
{
    public Guid AgendaContatoId { get; private set; }
    public StatusContato StatusContato { get; private set; }
    public NumeroTelefone NumeroTelefone { get; private set; } = null!;
    public EmailContato EmailContato { get; private set; } = null!;
    public DataAniversario DataAniversario { get; private set; } = null!;
}
