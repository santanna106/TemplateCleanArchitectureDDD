using TemplateCleanArchitectureDDD.Domain.Common.Base;
using TemplateCleanArchitectureDDD.Domain.Common.Validations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TemplateCleanArchitectureDDD.Domain.Agenda.ValueObjects;

public sealed class DataAniversario : ValueObject
{
    public DateOnly Data { get; private set; }

    private DataAniversario(DateOnly data)
    {
        Guard.AgainstNull(data, nameof(Data ));
    }

    public static DataAniversario Criar(DateOnly data)
    {
        return new DataAniversario(data);
    }

    // Implementação da base: Igualdade estrutural baseada em todos os componentes
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Data;
    }
    public string FormatarDataDeAniversario()
    {
        return $"{Data.Day} / {Data.Month} / {Data.Year}";
    }
}
