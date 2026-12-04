namespace Melo.App.Features.Main;

using ExtendedSplash;
using Profiles;
using Dashboard;
using Profiles.SelectActiveProfile;

public partial class AppShell : Shell
{
	public AppShell(IServiceProvider services)
	{
		InitializeComponent();
		SplashContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<ExtendedSplashPage>());
		ProfileContent.Route = nameof(ProfilePage);
		ProfileContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<ProfilePage>());
		SelectActiveProfileContent.Route = nameof(SelectActiveProfilePage);
		SelectActiveProfileContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<SelectActiveProfilePage>());
		DashboardContent.Route = nameof(DashboardPage);
		DashboardContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<DashboardPage>());
	}
}
