namespace FormaOS.Common.Application.Resultados;
public class Resultado
{
    public Resultado(bool sucesso, Erro erro)
    {
        if (sucesso && erro != Erro.Nenhum || !sucesso && erro == Erro.Nenhum)
        {
            throw new ArgumentException("Erro Inválido", nameof(erro));
        }
        BemSucedido = sucesso;
        Erro = erro;
    }

    public bool BemSucedido { get; }
    public Erro Erro { get; }
    public bool Falhou => !BemSucedido;

    public static Resultado Sucesso() => new(true, Erro.Nenhum);
    public static Resultado Falha(Erro erro) => new(false, erro);
    public static Resultado<TValor> Sucesso<TValor>(TValor valor) => new(valor, true, Erro.Nenhum);
    public static Resultado<TValor> Falha<TValor>(Erro erro) => new(default, false, erro);

}
public class Resultado<TValor> : Resultado
{
    private readonly TValor? _valor;
    public Resultado(TValor? valor, bool sucesso, Erro erro) : base(sucesso, erro)
    {
        _valor = valor;
    }
    public static implicit operator Resultado<TValor>(TValor? valor) => valor is not null ? Sucesso(valor) : Falha<TValor>(Erro.ValorNulo);
    [NotNull]
    public TValor? Valor => BemSucedido ? _valor : throw new InvalidOperationException("O valor do resultado de erro não está acessível.");
    public static Resultado<TValor> ValidacaoFalha(Erro erro) => new(default, false, erro);

}
