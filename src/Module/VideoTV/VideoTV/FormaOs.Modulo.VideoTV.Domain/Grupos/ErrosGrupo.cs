namespace FormaOs.Modulo.VideoTV.Domain.Grupos;
public static class ErrosGrupo
{
    public static Erro NaoEncontrado(string nome) =>
        Erro.NaoEncontrado("Grupo.NaoEncontrado", $"O Grupo {nome} não foi encontrado.");
    public static Erro Conflito(string nome) =>
         Erro.Conflito("Grupo.Conflito", $"O Grupo {nome} já existe.");
    public static Erro EmExecucao() =>
        Erro.Conflito("Grupo.EmExecucao", $"Grupo ou video não encontrado.");
}
