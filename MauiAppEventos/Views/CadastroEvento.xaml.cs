using MauiAppEventos.Models;

namespace MauiAppEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public Evento EventoAtual { get; set; } = new Evento();

    public CadastroEvento()
    {
        InitializeComponent();
        BindingContext = EventoAtual;
    }

    private async void Cadastrar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ResumoEvento), true, new Dictionary<string, object>
        {
            { "Evento", EventoAtual }
        });
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}