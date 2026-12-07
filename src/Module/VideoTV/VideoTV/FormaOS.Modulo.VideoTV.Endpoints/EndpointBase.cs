using FormaOS.Modulo.VideoTV.Presentation;

namespace FormaOS.Modulo.VideoTV.Endpoints;
internal abstract class EndpointBase : IEndpoint
{
    public string Group => Tags.Grupo;

    public string Tag => Tags.VideoTV;

    public abstract void MapEndpoint(IEndpointRouteBuilder app);
}
