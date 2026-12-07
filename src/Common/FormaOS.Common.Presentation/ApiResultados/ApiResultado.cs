namespace FormaOS.Common.Presentation.ApiResultados;

public static class ApiResultado
{
    public static IResult Problema(Resultado resultado)
    {
        if (resultado.BemSucedido)
        {
            throw new InvalidOperationException();

        }
        return Results.Problem(title: ObterTitulo(resultado.Erro),
                                detail: ObterDetalhes(resultado.Erro),
                                type: ObterTipo(resultado.Erro.Tipo),
                                statusCode: ObterStatus(resultado.Erro.Tipo),
                                extensions: ObterErros(resultado));

        static string ObterTitulo(Erro erro) =>
            erro.Tipo switch
            {
                TipoErro.Validacao => erro.Codigo,
                TipoErro.Problema => erro.Codigo,
                TipoErro.NaoEncontrado => erro.Codigo,
                TipoErro.Conflito => erro.Codigo,
                _ => "Falha no servidor"
            };
        static string ObterDetalhes(Erro erro) =>
           erro.Tipo switch
           {
               TipoErro.Validacao => erro.Descricao,
               TipoErro.Problema => erro.Descricao,
               TipoErro.NaoEncontrado => erro.Descricao,
               TipoErro.Conflito => erro.Descricao,
               _ => "Erro inesperado"
           };
        static string ObterTipo(TipoErro tipoErro) =>
           tipoErro switch
           {
               TipoErro.Validacao => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
               TipoErro.Problema => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
               TipoErro.NaoEncontrado => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
               TipoErro.Conflito => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
               _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
           };
        static int ObterStatus(TipoErro errorType) =>
            errorType switch
            {
                TipoErro.Validacao => StatusCodes.Status400BadRequest,
                TipoErro.Problema => StatusCodes.Status400BadRequest,
                TipoErro.NaoEncontrado => StatusCodes.Status404NotFound,
                TipoErro.Conflito => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };
        static Dictionary<string, object?>? ObterErros(Resultado resultado)
        {
            if (resultado.Erro is not ErroValidacao erroValidacao)
            {
                return null;
            }

            return new Dictionary<string, object?>
        {
            { "erros", erroValidacao.Erros }
        };
        }
    }
}
