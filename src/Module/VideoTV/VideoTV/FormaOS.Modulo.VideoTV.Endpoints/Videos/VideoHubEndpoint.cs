using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Hubs;

namespace FormaOS.Modulo.VideoTV.Endpoints.Videos;
internal sealed class VideoHubEndpoint : EndpointBase
{
    public override void MapEndpoint(IEndpointRouteBuilder app) => app.MapHub<VideoHub>("/videohub");
}
