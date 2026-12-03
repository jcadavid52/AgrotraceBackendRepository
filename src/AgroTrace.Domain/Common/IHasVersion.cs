namespace AgroTrace.Domain.Common;

public interface IHasVersion
{
    long Version { get; }

    void BumpVersion();
}
