namespace MauiEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Usa NavigationPage para habilitar Navigation.PushAsync entre as telas
        MainPage = new NavigationPage(new Views.CadastroEvento())
        {
            BarBackgroundColor = Color.FromArgb("#0F1C2E"),
            BarTextColor = Color.FromArgb("#ECEFF1")
        };
    }
}