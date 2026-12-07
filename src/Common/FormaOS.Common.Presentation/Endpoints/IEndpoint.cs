namespace FormaOS.Common.Presentation.Endpoints;
public interface IEndpoint
{
    string Group { get; }
    string Tag { get; }
    void MapEndpoint(IEndpointRouteBuilder app);
}
