namespace Melo.App;

using Melo.App.Features.Main;

public partial class App : Application
{
	private readonly AppShell shell;

	public App(IServiceProvider serviceProvider)
	{
		shell = serviceProvider.GetRequiredService<AppShell>();
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(shell);
	}
}