using System.Text.RegularExpressions;
using TemplateCleanArchitectureDDD.Domain.Common.Base;
namespace TemplateCleanArchitectureDDD.Domain.Agenda.ValueObjects;
public sealed partial class EmailContato : ValueObject
{
    public string Email { get; private set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Email;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}

