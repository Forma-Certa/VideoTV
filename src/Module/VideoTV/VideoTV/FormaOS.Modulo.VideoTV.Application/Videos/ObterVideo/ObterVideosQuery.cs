using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FormaOS.Modulo.VideoTV.Application.Share.Videos;

namespace FormaOS.Modulo.VideoTV.Application.Videos.ObterVideo;
public sealed record ObterVideosQuery : IQuery<ListaVideosFileResponse>;
public sealed record ObterVideoPorNomeQuery(string FileName) : IQuery<VideoFileResponse>;
