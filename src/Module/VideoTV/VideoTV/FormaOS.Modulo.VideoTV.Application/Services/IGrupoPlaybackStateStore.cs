using System.Collections.Concurrent;

namespace FormaOS.Modulo.VideoTV.Application.Services;

public interface IGrupoPlaybackStateStore
{
    bool IsPaused(string nomeGrupo);
    bool TogglePause(string nomeGrupo);
    void SetPaused(string nomeGrupo, bool isPaused);
    void ClearAll();
    void Remove(string nomeGrupo);
}

public sealed class GrupoPlaybackStateStore : IGrupoPlaybackStateStore
{
    private readonly ConcurrentDictionary<string, bool> _pausedGroups = new(StringComparer.OrdinalIgnoreCase);

    public bool IsPaused(string nomeGrupo)
        => !string.IsNullOrWhiteSpace(nomeGrupo) && _pausedGroups.TryGetValue(nomeGrupo, out bool paused) && paused;

    public bool TogglePause(string nomeGrupo)
    {
        if (string.IsNullOrWhiteSpace(nomeGrupo))
        {
            return false;
        }

        return _pausedGroups.AddOrUpdate(nomeGrupo, true, (_, current) => !current);
    }

    public void SetPaused(string nomeGrupo, bool isPaused)
    {
        if (string.IsNullOrWhiteSpace(nomeGrupo))
        {
            return;
        }

        if (isPaused)
        {
            _pausedGroups[nomeGrupo] = true;
        }
        else
        {
            _pausedGroups.TryRemove(nomeGrupo, out _);
        }
    }

    public void ClearAll() => _pausedGroups.Clear();

    public void Remove(string nomeGrupo)
    {
        if (!string.IsNullOrWhiteSpace(nomeGrupo))
        {
            _pausedGroups.TryRemove(nomeGrupo, out _);
        }
    }
}
