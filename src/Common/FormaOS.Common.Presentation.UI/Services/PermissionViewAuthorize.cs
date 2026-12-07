using FormaOS.Common.Application.Shared.Authorization;

namespace FormaOS.Common.Presentation.UI.Services;
public class PermissionViewAuthorize
{
    private readonly HashSet<string> _permissoesAdicionais;
    public string Descricao { get; }

    public PermissionRequirement? PermissionRequirement { get; }

    public PermissionViewAuthorize(string descricao, string acesso, Permissao permissao) : this(descricao)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(acesso);

        PermissionRequirement = new(acesso, permissao);
    }
    public PermissionViewAuthorize(string descricao, string acesso, Permissao permissao, params string[] permissoesAdicionais) : this(descricao, acesso, permissao)
    {
        _permissoesAdicionais = new HashSet<string>(permissoesAdicionais);
    }

    public PermissionViewAuthorize(string descricao)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(descricao);
        Descricao = descricao;
    }
    public string[] ObterPermissoesAdicionasi() => _permissoesAdicionais.ToArray();

    public static implicit operator PermissionRequirement?(PermissionViewAuthorize permissionViewAuthorize) => permissionViewAuthorize.PermissionRequirement;

}
