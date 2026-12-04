namespace EasyBoot;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#14263D"),
            BarTextColor = Colors.White
        })
        {
            Width = 640,
            Height = 480,
            MinimumWidth = 560,
            MinimumHeight = 420
        };
    }
}