using FormaOS.Common.Domain.Erros;

namespace FormaOS.Common.Application.Shared.Exceptions;
public class FormaOSException : Exception
{
    public FormaOSException(string nomeRequisicao, Erro? erro = default, Exception? innerException = default) : base("Application exception", innerException)
    {
        NomeRequisicao = nomeRequisicao;
        Erro = erro;
    }

    public string NomeRequisicao { get; }
    public Erro? Erro { get; }
}
