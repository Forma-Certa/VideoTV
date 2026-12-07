using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;
using Microsoft.AspNetCore.Http;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ReproduzirVideo;
public record ReproduzirVideoQuery(Guid Id) : IQuery<ReproduzirVideoResponse>
{
}
