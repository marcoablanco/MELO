namespace Notelo.App;

using Notelo.App.AppConfiguration;
using CommunityToolkit.Maui;
using Syncfusion.Maui.Toolkit.Hosting;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		return MauiApp.CreateBuilder()
					  .UseMauiApp<App>()
					  .UseMauiCommunityToolkit()
					  .ConfigureSyncfusionToolkit()
					  .Configure()
					  .Build();
	}
}