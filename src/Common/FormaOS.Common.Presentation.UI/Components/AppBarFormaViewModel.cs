using Blazing.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;

namespace FormaOS.Common.Presentation.UI.Components;
public sealed partial class AppBarFormaViewModel : RecipientViewModelBase<PaginaMessage>
{
    [ObservableProperty]
    private string tituloPagina;
    public AppBarFormaViewModel()
    {
        WeakReferenceMessenger.Default.Register<AppBarFormaViewModel, PaginaMessage, int>(
               this, 0, static (r, m) => r.Receive(m));
    }
    public override Task OnInitializedAsync()
    {
        IsActive = true;
        return base.OnInitializedAsync();
    }
    public override void Receive(PaginaMessage message)
    {
        TituloPagina = message.Message;
    }
}
