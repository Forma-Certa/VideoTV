using Blazored.LocalStorage;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Presentation.UI.Services;

public sealed class GroupPlaybackStateService
{
    private const string StorageKey = "videotv:paused-groups";

    private readonly ILocalStorageService _localStorage;
    private readonly HashSet<string> _pausedGroups = new(StringComparer.OrdinalIgnoreCase);
    private bool _initialized;

    public event Action? OnChanged;

    public GroupPlaybackStateService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        try
        {
            List<string>? stored = await _localStorage.GetItemAsync<List<string>>(StorageKey);
            if (stored is not null)
            {
                foreach (string name in stored)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        _pausedGroups.Add(name);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PlaybackState] Erro ao ler estado salvo: {ex.Message}");
        }
    }

    public bool IsPaused(string groupName)
        => !string.IsNullOrWhiteSpace(groupName) && _pausedGroups.Contains(groupName);

    public async Task SetPausedAsync(string groupName, bool isPaused)
    {
        if (string.IsNullOrWhiteSpace(groupName))
        {
            return;
        }

        await InitializeAsync();

        bool changed = isPaused
            ? _pausedGroups.Add(groupName)
            : _pausedGroups.Remove(groupName);

        if (changed)
        {
            await PersistAsync();
            OnChanged?.Invoke();
        }
    }

    public async Task RemoveGroupAsync(string groupName)
    {
        if (string.IsNullOrWhiteSpace(groupName))
        {
            return;
        }

        await InitializeAsync();
        if (_pausedGroups.Remove(groupName))
        {
            await PersistAsync();
            OnChanged?.Invoke();
        }
    }

    public async Task ClearAllAsync()
    {
        await InitializeAsync();
        if (_pausedGroups.Count > 0)
        {
            _pausedGroups.Clear();
            await PersistAsync();
            OnChanged?.Invoke();
        }
    }

    public async Task SyncFromServerAsync(IEnumerable<GrupoResponse> grupos)
    {
        await InitializeAsync();

        bool changed = false;
        HashSet<string> activeGroupNames = new(StringComparer.OrdinalIgnoreCase);

        foreach (GrupoResponse grupo in grupos)
        {
            activeGroupNames.Add(grupo.Nome);

            if (grupo.Video is null)
            {
                if (_pausedGroups.Remove(grupo.Nome))
                {
                    changed = true;
                }
            }
            else if (grupo.IsPaused.HasValue)
            {
                bool updated = grupo.IsPaused.Value
                    ? _pausedGroups.Add(grupo.Nome)
                    : _pausedGroups.Remove(grupo.Nome);

                if (updated)
                {
                    changed = true;
                }
            }
        }

        if (_pausedGroups.RemoveWhere(name => !activeGroupNames.Contains(name)) > 0)
        {
            changed = true;
        }

        if (changed)
        {
            await PersistAsync();
            OnChanged?.Invoke();
        }
    }

    private async Task PersistAsync()
    {
        try
        {
            await _localStorage.SetItemAsync(StorageKey, _pausedGroups.ToList());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PlaybackState] Erro ao salvar estado: {ex.Message}");
        }
    }
}
