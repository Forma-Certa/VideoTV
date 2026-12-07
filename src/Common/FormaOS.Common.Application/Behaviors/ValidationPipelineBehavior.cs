using FormaOS.Common.Application.Resultados;
using FormaOS.Common.Domain.Erros;

namespace FormaOS.Common.Application.Behaviors;
internal sealed class ValidationPipelineBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validadores)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IBaseCommand
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ValidationFailure[] falhasValidacao = await ValidarAsync(request);
        if (falhasValidacao.Length == 0)
        {
            return await next(cancellationToken);

        }
        if (typeof(TResponse).IsGenericType &&
            typeof(TResponse).GetGenericTypeDefinition() == typeof(Resultado<>))
        {
            Type tiporesultado = typeof(TResponse).GetGenericArguments()[0];
            MethodInfo? metodoFalha = typeof(Resultado<>)
                .MakeGenericType(tiporesultado)
                .GetMethod(nameof(Resultado<object>.ValidacaoFalha));

            if (metodoFalha is not null)
            {
                return (TResponse)metodoFalha.Invoke(null, [CriarErroValidacao(falhasValidacao)]);
            }
        }
        else if (typeof(TResponse) == typeof(Resultado))
        {
            return (TResponse)(object)Resultado.Falha(CriarErroValidacao(falhasValidacao));
        }
        throw new ValidationException(falhasValidacao);

    }
    private async Task<ValidationFailure[]> ValidarAsync(TRequest request)
    {
        if (!validadores.Any())
        {
            return [];
        }
        var context = new ValidationContext<TRequest>(request);
        ValidationResult[] resultados = await Task.WhenAll(validadores.Select(validador => validador.ValidateAsync(context)));
        ValidationFailure[] falhas = resultados
          .Where(resultado => !resultado.IsValid)
          .SelectMany(resultado => resultado.Errors)
          .ToArray();

        return falhas;
    }
    private static ErroValidacao CriarErroValidacao(ValidationFailure[] erros) =>
        new(erros.Select(f => Erro.Problema(f.ErrorCode, f.ErrorMessage)).ToArray());
}
