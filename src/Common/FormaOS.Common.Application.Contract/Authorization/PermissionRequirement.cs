namespace FormaOS.Common.Application.Shared.Authorization;
public sealed class PermissionRequirement : IAuthorizationRequirement, IEquatable<PermissionRequirement>
{
    public PermissionRequirement(string acesso, Permissao permissao)
    {
        Acesso = acesso;
        Permissao = permissao;
    }
    public PermissionRequirement()
    {

    }
    public PermissionRequirement(string concatenado)
    {
        ReadOnlySpan<char> split = concatenado.AsSpan();
        int index = concatenado.IndexOf(':');

        if (index == -1)
        {
            throw new ArgumentException("Argumento inválido");
        }
        Acesso = split.Slice(0, index).ToString();
        if (int.TryParse(split.Slice(index + 1), out int result))
        {
            Permissao = (Permissao)result;
            return;
        }

        throw new ArgumentException("Acesso inválido");
    }

    public string Acesso { get; set; }
    public Permissao Permissao { get; set; }
    public override string ToString() => $"{Acesso}:{(int)Permissao}";

    public bool Equals(PermissionRequirement? other)
    {
        if (other is null)
        {
            return false;
        }

        if (Acesso != other.Acesso)
        {
            return false;
        }
        if (Permissao >= other.Permissao)
        {
            return true;
        }
        return false;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
        {
            return false;
        }
        return Equals(obj! as PermissionRequirement);
    }

    public override int GetHashCode()
    {
        return Acesso.GetHashCode();
    }
}
