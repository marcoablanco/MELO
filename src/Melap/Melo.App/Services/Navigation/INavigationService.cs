namespace Melo.App.Services.Navigation;

public interface INavigationService
{
	Task GoToCreateProfileAsync();
	Task GoToDashboardAsync();
	Task GoToSelectActiveProfileAsync();
}
