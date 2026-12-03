using AgroTrace.Domain.Samples;

namespace AgroTrace.Domain.Repositories;

// SAMPLE: repositorio específico de SampleItem. Eliminar junto con el feature de ejemplo.
public interface ISampleRepository : IRepository<SampleItem, Guid>
{
    Task<bool> ExistsWithNameAsync(string name, CancellationToken cancellationToken = default);
}
