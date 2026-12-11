
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using System.IO;

namespace CalculatorBot.WinUI;

public partial class App : MauiWinUIApplication
{
	public App()
	{
		InitializeComponent();
	}

	protected override MauiApp CreateMauiApp() =>
		MauiProgram.CreateMauiApp();

	protected override void OnLaunched(LaunchActivatedEventArgs args)
	{
		base.OnLaunched(args);

		var mauiWindow = Microsoft.Maui.Controls.Application.Current?
			.Windows.FirstOrDefault();

		if (mauiWindow?.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
			return;

		var handle = WindowNative.GetWindowHandle(nativeWindow);
		var windowId = Microsoft.UI.Win32Interop.GetWindowIdFromWindow(handle);

		var appWindow = AppWindow.GetFromWindowId(windowId);

		appWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "calculator.ico"));

		if (appWindow.Presenter is OverlappedPresenter presenter)
		{
			presenter.IsResizable = true;
			presenter.IsMaximizable = true;
		}
	}
}
