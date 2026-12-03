using AgroTrace.Domain.Common;
using AgroTrace.Domain.Exceptions;
using AgroTrace.Domain.Samples.Events;

// SAMPLE: entidad de ejemplo. Eliminar este archivo junto con el feature y el endpoint de ejemplo.
namespace AgroTrace.Domain.Samples;

public sealed class SampleItem : SoftDeletableAggregateRoot<Guid>
{
    private SampleItem() { }

    private SampleItem(Guid id, string name) : base(id) => Name = name;

    public string Name { get; private set; } = default!;

    public static SampleItem Create(string name, IClock clock, string? correlationId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("SAMPLE_NAME_REQUIRED", "El nombre del elemento es obligatorio.");
        }

        var item = new SampleItem(Guid.NewGuid(), name.Trim());
        item.Raise(new SampleItemCreatedEvent(item.Id, clock, correlationId, item.Name));
        return item;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleException("SAMPLE_NAME_REQUIRED", "El nombre del elemento es obligatorio.");
        }

        Name = name.Trim();
    }
}
