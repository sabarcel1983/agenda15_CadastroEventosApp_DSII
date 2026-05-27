using agenda15_CadastroEventosApp_DSII.Models;

namespace agenda15_CadastroEventosApp_DSII;

public partial class ResumoPage : ContentPage
{
    public ResumoPage(Evento evento)
    {
        InitializeComponent();
        BindingContext = evento;
    }
}
