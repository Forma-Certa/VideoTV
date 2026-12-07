namespace FormaOS.Common.Domain.Erros;
public record class Erro
{
    public static readonly Erro Nenhum = new(string.Empty, string.Empty, TipoErro.Falha);
    public static readonly Erro ValorNulo = new("Geral.Nulo", "Valor nulo foi fornecido", TipoErro.Falha);
    public Erro(string codigo, string descricao, TipoErro tipo)
    {
        Codigo = codigo;
        Descricao = descricao;
        Tipo = tipo;
    }

    public string Codigo { get; }
    public string Descricao { get; }
    public TipoErro Tipo { get; }

    public static Erro Falha(string codigo, string descricao) => new Erro(codigo, descricao, TipoErro.Falha);
    public static Erro NaoEncontrado(string codigo, string descricao) => new Erro(codigo, descricao, TipoErro.NaoEncontrado);
    public static Erro Problema(string codigo, string descricao) => new Erro(codigo, descricao, TipoErro.Problema);
    public static Erro Conflito(string codigo, string descricao) => new Erro(codigo, descricao, TipoErro.Conflito);
}
