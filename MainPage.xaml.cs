using agenda15_CadastroEventosApp_DSII.Models;

namespace agenda15_CadastroEventosApp_DSII;

public partial class MainPage : ContentPage
{
    Evento evento = new Evento();

    public MainPage()
    {
        InitializeComponent();
        BindingContext = evento;
    }

    async void CadastrarEvento(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumoPage(evento));
    }
}