using TemplateCleanArchitectureDDD.Domain.Common.Base;
using TemplateCleanArchitectureDDD.Domain.Common.Validations;

namespace TemplateCleanArchitectureDDD.Domain.Agenda.ValueObjects;

public sealed class NomeContato : ValueObject
{
    public string Nome { get; private set; }

    private NomeContato(string nome)
    {
        Guard.AgainstNullOrWhiteSpace(nome, nameof(nome));
        Nome = nome;
    }

    public static NomeContato Criar(string nome)
    {
        return new NomeContato(nome);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Nome;
    }
}
