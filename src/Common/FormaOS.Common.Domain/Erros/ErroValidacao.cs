namespace FormaOS.Common.Domain.Erros;
public sealed record ErroValidacao : Erro
{
    public ErroValidacao(Erro[] errors) : base(
                                                "Geral.Validação",
                                                "Um ou mais erro de validação ocorreu",
                                                TipoErro.Validacao)
    {
        Erros = errors;
    }

    public Erro[] Erros { get; }

}
