namespace EasyBoot;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var page = new MainPage();
        var navigation = new NavigationPage(page)
        {
            BarBackgroundColor = Color.FromArgb("#14263D"),
            BarTextColor = Colors.White
        };
        return new Window(navigation)
        {
            Width = 640,
            Height = 960,
            MinimumWidth = 560,
            MinimumHeight = 840
        };
    }
}