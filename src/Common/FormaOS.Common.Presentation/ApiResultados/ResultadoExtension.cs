namespace FormaOS.Common.Presentation.ApiResultados;
public static class ResultadoExtension
{
    public static TOut Match<TOut>(this Resultado result, Func<TOut> onSucces, Func<Resultado, TOut> onFailure) =>
        result.BemSucedido ? onSucces() : onFailure(result);
    public static TOut Match<TIn, TOut>(this Resultado<TIn> result, Func<TIn, TOut> onSucces, Func<Resultado<TIn>, TOut> onFailure) =>
        result.BemSucedido ? onSucces(result.Valor) : onFailure(result);
}

