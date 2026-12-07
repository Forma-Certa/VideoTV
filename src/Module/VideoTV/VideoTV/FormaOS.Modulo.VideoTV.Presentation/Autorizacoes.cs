using FormaOS.Common.Application.Shared.Authorization;

namespace FormaOS.Modulo.VideoTV.Presentation;
public static class Autorizacoes
{
    public static PermissionRequirement GerenciadorTVLer => new("TV", Permissao.Ler);
    public static PermissionRequirement GerenciadorTVCriar => new("exemplo", Permissao.Criar);
    
}
