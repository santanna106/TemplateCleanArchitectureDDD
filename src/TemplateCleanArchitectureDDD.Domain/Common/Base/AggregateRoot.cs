namespace TemplateCleanArchitectureDDD.Domain.Common.Base;

/// <summary>
/// Classe base abstrata para todas as Raízes de Agregado (Aggregate Roots) no domínio.
/// Serve como um marcador de intenção para impor regras de consistência transacional.
/// </summary>
public abstract class AggregateRoot : Entity
{
    // Não é necessário adicionar código aqui, pois a classe Entity já trata de:
    // - Identidade (Id)
    // - Datas de criação/atualização
    // - Gestão de Eventos de Domínio (Domain Events)

    // O construtor protegido garante que a AggregateRoot só pode ser instanciada
    // por suas classes concretas (como Pedido) ou pelo ORM.
    protected AggregateRoot() : base()
    {
    }

    // Opcional: Construtor para ORMs que injetam o Id
    protected AggregateRoot(Guid id) : base(id)
    {
    }
}