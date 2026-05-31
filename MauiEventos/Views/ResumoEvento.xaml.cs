namespace MauiEventos.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento()
    {
        InitializeComponent();
    }

    // Volta para a raiz da pilha de navegação (tela de cadastro)
    private async void OnNovoCadastroClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}
