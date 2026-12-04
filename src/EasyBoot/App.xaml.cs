namespace EasyBoot;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#14263D"),
            BarTextColor = Colors.White
        };
    }
}