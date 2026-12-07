using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormaOS.Modulo.VideoTV.Application.Videos.DeletarVideo;
public sealed record DeletarVideoCommand(Guid Id) : ICommand;
