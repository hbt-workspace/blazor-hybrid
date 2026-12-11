namespace CalculatorBot;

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
			Title = "Calculator Bot",
			Width = 300,
			Height = 430
		};
		return window;
	}
}
