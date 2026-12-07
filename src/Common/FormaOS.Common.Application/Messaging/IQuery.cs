using FormaOS.Common.Application.Resultados;

namespace FormaOS.Common.Application.Messaging;
public interface IQuery<TResponse> : IRequest<Resultado<TResponse>>;
