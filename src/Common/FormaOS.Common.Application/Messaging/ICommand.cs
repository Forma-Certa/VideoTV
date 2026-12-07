using FormaOS.Common.Application.Resultados;

namespace FormaOS.Common.Application.Messaging;

public interface ICommand : IRequest<Resultado>, IBaseCommand;
public interface ICommand<TResponse> : IRequest<Resultado<TResponse>>, IBaseCommand;
public interface IBaseCommand;

