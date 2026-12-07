namespace FormaOS.Common.Presentation.UI.Services;

/// <summary>
/// library and not actually the plugin left-over 
/// plugin API library.
/// </summary>
public sealed class GenericPluginProvider<TPluginApi>
{
    private readonly Lazy<IReadOnlyList<TPluginApi>> _lazyPlugins;

    public GenericPluginProvider(
        IEnumerable<TPluginApi> lazyPlugins)
    {
        _lazyPlugins = new(lazyPlugins.ToArray());
    }

    public IReadOnlyList<TPluginApi> GetPlugins()
    {
        return _lazyPlugins.Value;
    }
}
