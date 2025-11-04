namespace AppShoppingCenter;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell(); // or your main page
    }
}
