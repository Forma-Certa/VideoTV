using System.Collections.Concurrent;

namespace FormaOS.Modulo.VideoTV.Application.Services;

public interface IVideoConnectionTracker
{
    int Add(string connectionId, string nomeGrupo);
    (string? Grupo, int Count) Remove(string connectionId);
    int GetCount(string nomeGrupo);
    int TotalConnections { get; }
}

public sealed class VideoConnectionTracker : IVideoConnectionTracker
{
    private readonly ConcurrentDictionary<string, string> _connections = new();

    public int Add(string connectionId, string nomeGrupo)
    {
        if (string.IsNullOrWhiteSpace(connectionId) || string.IsNullOrWhiteSpace(nomeGrupo))
        {
            return 0;
        }

        _connections[connectionId] = nomeGrupo;
        return GetCount(nomeGrupo);
    }

    public (string? Grupo, int Count) Remove(string connectionId)
    {
        if (string.IsNullOrWhiteSpace(connectionId))
        {
            return (null, 0);
        }

        if (_connections.TryRemove(connectionId, out string? grupo))
        {
            return (grupo, GetCount(grupo));
        }

        return (null, 0);
    }

    public int GetCount(string nomeGrupo)
    {
        if (string.IsNullOrWhiteSpace(nomeGrupo))
        {
            return 0;
        }

        return _connections.Values.Count(g => g.Equals(nomeGrupo, StringComparison.OrdinalIgnoreCase));
    }

    public int TotalConnections => _connections.Count;
}
