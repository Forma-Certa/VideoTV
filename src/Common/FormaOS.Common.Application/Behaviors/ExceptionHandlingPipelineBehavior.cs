namespace FormaOS.Common.Application.Behaviors;
internal sealed class ExceptionHandlingPipelineBehavior<TRequest, TResponse>(
    ILogger<ExceptionHandlingPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : class
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception exception)
        {

            logger.LogError(exception, "Exceção não tratada para a requisição: {RequestName}", typeof(TRequest).Name);
            throw new FormatException(typeof(TRequest).Name, innerException: exception);
        }
    }
}
