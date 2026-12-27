using System.Text.RegularExpressions;
using TemplateCleanArchitectureDDD.Domain.Common.Base;
using TemplateCleanArchitectureDDD.Domain.Common.Exceptions;
using TemplateCleanArchitectureDDD.Domain.Common.Validations;

namespace TemplateCleanArchitectureDDD.Domain.Agenda.ValueObjects;

public sealed class NumeroTelefone : ValueObject
{
    public string DDD { get; private set; }
    public string Numero { get; private set; }

    private NumeroTelefone(string ddd, string numero)
    {
        Guard.AgainstNullOrWhiteSpace(ddd, nameof(DDD));
        Guard.AgainstNullOrWhiteSpace(numero, nameof(Numero));

        // Validação de formato para Número de telefone (exemplo para Brasil; extensível para outros países)
        // (exemplo para Brasil; extensível para outros países)
        //if (!Regex.IsMatch(cep, @"^\d{5}-?\d{3}$"))
        //    throw new DomainException("CEP inválido. Deve ser no formato 00000-000.");
        if (!Regex.IsMatch(ddd ?? "", @"^\d{2}$"))
            throw new DomainException("DDD inválido. Deve ser no formato 00.");

        if (!Regex.IsMatch(numero ?? "", @"^\d{8,9}$"))
            throw new DomainException("Número inválido. Deve ser no formato 00000-000.");   

        DDD = ddd;
        Numero = numero;
    }
    // Método de fábrica: Encapsula criação para expressividade (SOLID: Open-Closed)
    public static NumeroTelefone Criar(string ddd, string numero)
    {
        return new NumeroTelefone(ddd, numero);
    }

    // Implementação da base: Igualdade estrutural baseada em todos os componentes
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return DDD;
        yield return Numero;
    }
    public string FormatarNumero()
    {
        return $"({DDD}) - {Numero}";
    }
}
