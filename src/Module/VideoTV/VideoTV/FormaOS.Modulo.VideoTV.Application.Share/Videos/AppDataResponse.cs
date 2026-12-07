using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Share.Grupos;

namespace FormaOS.Modulo.VideoTV.Application.Share.Videos;
public record AppDataResponse(List<ListaGrupoResponse> Groups, string LastVideoPathForAll = "/images/logoformav1.png");
