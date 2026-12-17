namespace Notelo.App.Features.Federations.SearchFederation;

using Notelo.App.Bases;
using Notelo.App.Features.Federations.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Federations;
using ReactiveUI.SourceGenerators;

public partial class SearchFederationViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IFederationsService federationsService;
	private readonly INavigationService navigationService;
	private List<FederationModel> federations;

	public SearchFederationViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		federationsService = serviceProvider.GetRequiredService<IFederationsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		federations = new List<FederationModel>();
		FederationNames = new List<string>();
		SelectedIndex = -1;
		CreateFederationCommand = CreateCommand(CreateAsync);
		EditCommand = CreateCommand(EditAsync);
		DeleteCommand = CreateCommand(DeleteAsync);
	}

	[Reactive]
	public partial List<string> FederationNames { get; private set; }

	[Reactive]
	public partial int SelectedIndex { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> CreateFederationCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> EditCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> DeleteCommand { get; }

	public override async Task OnAppearingAsync()
	{
		await base.OnAppearingAsync();
		await LoadAsync();
	}

	private async Task LoadAsync()
	{
		try
		{
			federations = await federationsService.GetAllAsync();
			FederationNames = federations.Select(federation => federation.Name).ToList();
			SelectedIndex = -1;
		}
		catch (Exception exception)
		{
			federations = new List<FederationModel>();
			FederationNames = new List<string>();
			SelectedIndex = -1;
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.LoadError);
		}
	}

	private Task CreateAsync()
	{
		return navigationService.GoToEditFederationAsync(null);
	}

	private async Task EditAsync()
	{
		if (!HasSelectedFederation())
		{
			await alertService.ShowToastAsync(Text.SelectFederation);
			return;
		}

		await navigationService.GoToEditFederationAsync(federations[SelectedIndex]);
	}

	private async Task DeleteAsync()
	{
		if (!HasSelectedFederation())
		{
			await alertService.ShowToastAsync(Text.SelectFederation);
			return;
		}

		var confirmed = await alertService.ShowConfirmationAsync(Text.SearchTitle, Text.DeleteConfirm,
																 Text.DeleteFederation, Text.Cancel);
		if (!confirmed)
			return;

		try
		{
			await federationsService.DeleteAsync(federations[SelectedIndex].Id);
			await LoadAsync();
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			var message = exception is Notelo.Logic.Services.Database.Exceptions.DbException
				{ Error: Notelo.Logic.Services.Database.Exceptions.DbErrorEnum.InUse }
				? Text.DeleteInUse
				: Text.DeleteError;
			await alertService.ShowToastAsync(message);
		}
	}

	private bool HasSelectedFederation()
	{
		return SelectedIndex >= 0 && SelectedIndex < federations.Count;
	}
}
