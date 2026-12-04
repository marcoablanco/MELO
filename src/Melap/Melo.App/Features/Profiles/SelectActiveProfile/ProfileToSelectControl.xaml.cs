namespace Melo.App.Features.Profiles.SelectActiveProfile;

using CommunityToolkit.Maui;
using ReactiveUI;
using ReactiveUI.Primitives;
using System.Globalization;

public partial class ProfileToSelectControl
{
	public ProfileToSelectControl()
	{
		InitializeComponent();
	}

	[BindableProperty]
	public partial string? ProfileName { get; set; }

	[BindableProperty]
	public partial DateTimeOffset? CreatedAt { get; set; }

	[BindableProperty]
	public partial ReactiveCommand<ProfileToSelectModel, RxVoid>? SelectCommand { get; set; }

	[BindableProperty]
	public partial ProfileToSelectModel SelectCommandParameter { get; set; }


	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();

		if (BindingContext is not ProfileToSelectModel profileToSelectModel)
			return;

		ProfileName = profileToSelectModel.Profile.Name;
		CreatedAt = profileToSelectModel.Profile.CreatedAt;
		SelectCommand = profileToSelectModel.SelectCommand;
		SelectCommandParameter = profileToSelectModel;
	}


	protected override void OnPropertyChanged(string? propertyName = null)
	{
		base.OnPropertyChanged(propertyName);

		if (propertyName == ProfileNameProperty.PropertyName)
			LblName.Text = ProfileName.OrEmpty();
		else if (propertyName == CreatedAtProperty.PropertyName)
			LblCreatedAt.Text = CreatedAt?.ToLocalTime().ToString("d", CultureInfo.CurrentUICulture) ?? string.Empty;
		else if (propertyName == SelectCommandProperty.PropertyName)
			BtnSelect.Command = SelectCommand;
		else if (propertyName == SelectCommandParameterProperty.PropertyName)
			BtnSelect.CommandParameter = SelectCommandParameter;
	}
}