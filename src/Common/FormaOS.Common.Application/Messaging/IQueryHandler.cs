using FormaOS.Common.Application.Resultados;

namespace FormaOS.Common.Application.Messaging;
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Resultado<TResponse>> where TQuery : IQuery<TResponse>
{
}
