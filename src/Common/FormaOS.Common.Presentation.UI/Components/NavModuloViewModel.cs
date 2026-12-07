using Blazing.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace FormaOS.Common.Presentation.UI.Components;
public sealed partial class NavModuloViewModel : RecipientViewModelBase
{
    [RelayCommand]
    public async Task EnviarNotificacaoTitulo(string mensagem)
    {
        await Task.FromResult(Messenger.Send(new PaginaMessage(mensagem), 0));
    }

}
