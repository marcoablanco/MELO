namespace Melo.App.Features.Profiles.SelectActiveProfile;

using Melo.Logic.Models;
using ReactiveUI;
using ReactiveUI.Primitives;

public class ProfileToSelectModel
{
	private ProfileToSelectModel(ProfileModel profile, ReactiveCommand<ProfileToSelectModel, RxVoid> selectCommand)
	{
		Profile = profile;
		SelectCommand = selectCommand;
	}

	public ReactiveCommand<ProfileToSelectModel, RxVoid> SelectCommand { get; set; }
	public ProfileModel Profile { get; set; }

	public static ProfileToSelectModel From(ProfileModel profile, ReactiveCommand<ProfileToSelectModel, RxVoid> selectCommand)
	{
		return new ProfileToSelectModel(profile, selectCommand);
	}
}