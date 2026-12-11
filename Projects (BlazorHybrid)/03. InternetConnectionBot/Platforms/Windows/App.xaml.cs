
using Microsoft.UI.Xaml;
using Microsoft.UI.Windowing;
using WinRT.Interop;
using Microsoft.UI;

namespace InternetConnectionBot.WinUI;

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

		// Remove title bar and disable resizing
		if (appWindow.Presenter is OverlappedPresenter presenter)
		{
			presenter.SetBorderAndTitleBar(false, false);
			presenter.IsResizable = false;
			presenter.IsMaximizable = false;
			presenter.IsMinimizable = false;
		}

		// Position window at top-right corner
		var displayArea = DisplayArea.GetFromWindowId(
			windowId,
			DisplayAreaFallback.Nearest);

		var workArea = displayArea.WorkArea;
		var windowSize = appWindow.Size;

		appWindow.Move(new Windows.Graphics.PointInt32(
		workArea.X + 10,
		workArea.Y + 10
		));
	}
}
