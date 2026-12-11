namespace InternetConnectionBot;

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
			// Title = "Internet Connection Bot",
			Width = 200,
			Height = 200
		};

		return window;
	}
}
