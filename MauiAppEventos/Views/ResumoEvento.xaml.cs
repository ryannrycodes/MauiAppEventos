namespace MauiAppEventos.Views;

[QueryProperty(nameof(EventoSelecionado), "Evento")]
public partial class ResumoEvento : ContentPage
{
    private Evento eventoSelecionado;

    public Evento EventoSelecionado
    {
        get => eventoSelecionado;
        set
        {
            eventoSelecionado = value;
            BindingContext = eventoSelecionado;
        }
    }

    public ResumoEvento()
    {
        InitializeComponent();
    }

    private async void Voltar_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}