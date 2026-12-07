using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Grupos.ObterGrupo;
public sealed record ObterGrupoQuery(string nome) : IQuery<GrupoResponse>;
