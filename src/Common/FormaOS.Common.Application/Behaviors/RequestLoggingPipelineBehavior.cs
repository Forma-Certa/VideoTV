

using FormaOS.Common.Application.Resultados;

namespace FormaOS.Common.Application.Behaviors;
internal sealed class RequestLoggingPipelineBehavior<TRequest, TResponse>(
    ILogger<RequestLoggingPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : class
    where TResponse : Resultado
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        string nomeModulo = ObterNomeModulo(typeof(TRequest).FullName!);
        string nomeRequisicao = typeof(TRequest).FullName;
        using (LogContext.PushProperty("Modulo", nomeModulo))
        {
            logger.LogInformation("Processando a requisição {RequestName}", nomeRequisicao);
            TResponse resultado = await next(cancellationToken);
            if (resultado.BemSucedido)
            {
                logger.LogInformation("Requisição {RequestName} concluída", nomeRequisicao);
            }
            else
            {
                using (LogContext.PushProperty("Erro", resultado.Erro, true))
                {
                    logger.LogError("Requisição {RequestName} concluída com erro", nomeRequisicao);
                }
            }
            return resultado;
        }
    }
    private static string ObterNomeModulo(string nomeRequisicao) => nomeRequisicao.Split('.')[2];
}
