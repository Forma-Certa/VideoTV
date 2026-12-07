namespace FormaOS.Api.Extensions;

internal static class ConfigurationExtensions
{
    /// <summary>
    /// Carrega os arquivos de configuração dos módulos (modulos.*.json), copiados para a pasta de saída pelos projetos
    /// de infraestrutura. Os arquivos específicos do ambiente (modulos.*.{Ambiente}.json) são aplicados por cima.
    /// </summary>
    internal static void AddModuleConfiguration(this IConfigurationBuilder configurationBuilder, string environmentName)
    {
        configurationBuilder.SetBasePath(AppDomain.CurrentDomain.BaseDirectory);

        string[] arquivos = Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory, "modulos.*.json")
            .Select(caminho => Path.GetFileName(caminho))
            .ToArray();

        string sufixoAmbiente = $".{environmentName}.json";

        // modulos.<modulo>.json (base)
        foreach (string arquivo in arquivos.Where(a => a.Count(c => c == '.') == 2))
        {
            configurationBuilder.AddJsonFile(arquivo, optional: false, reloadOnChange: false);
        }

        // modulos.<modulo>.<Ambiente>.json (sobrescreve a base)
        foreach (string arquivo in arquivos.Where(a => a.EndsWith(sufixoAmbiente, StringComparison.OrdinalIgnoreCase)))
        {
            configurationBuilder.AddJsonFile(arquivo, optional: true, reloadOnChange: false);
        }

        configurationBuilder.AddEnvironmentVariables();
    }
}
