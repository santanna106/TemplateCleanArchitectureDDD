namespace TemplateCleanArchitectureDDD.Domain.Common.Exceptions;

public sealed class ClienteBloqueadoException : DomainException
{
    public ClienteBloqueadoException(string mensagem) : base(mensagem) { }
}
