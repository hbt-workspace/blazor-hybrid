namespace SimpleWatchBot;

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
			Title = "Simple Watch Bot",
			Width = 400,
			Height = 150
		};

		return window;
	}
}
