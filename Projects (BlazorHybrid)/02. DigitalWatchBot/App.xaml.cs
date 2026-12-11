namespace DigitalWatchBot;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new MainPage())
		{
			Title = "Digital Watch Bot",
			Width = 410,
			Height = 210
		};
		return window;
	}
}
