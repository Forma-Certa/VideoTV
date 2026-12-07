using FormaOS.Common.Application.Resultados;

namespace FormaOS.Common.Application.Messaging;
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Resultado> where TCommand : ICommand;
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Resultado<TResponse>> where TCommand : ICommand<TResponse>;

