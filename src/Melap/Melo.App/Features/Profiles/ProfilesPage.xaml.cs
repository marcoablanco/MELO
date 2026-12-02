namespace Melo.App.Features.Profiles;

using System.Resources;

public partial class ProfilesPage : ContentPage
{
	private static readonly ResourceManager ProfileResources = new("Melo.App.Features.Profiles.ProfilesResources", typeof(ProfilesPage).Assembly);

	public ProfilesPage()
	{
		InitializeComponent();
		Title = ProfileResources.GetString("Title") ?? throw new InvalidOperationException("The profiles title resource is missing.");
		MessageLabel.Text = ProfileResources.GetString("Placeholder") ?? throw new InvalidOperationException("The profiles placeholder resource is missing.");
	}
}
