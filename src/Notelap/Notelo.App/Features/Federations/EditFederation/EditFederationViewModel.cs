namespace Notelo.App.Features.Federations.EditFederation;

using Notelo.App.Bases;
using Notelo.App.Features.Federations.Strings;
using Notelo.App.Services.Alerts;
using Notelo.App.Services.Navigation;
using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using Notelo.Logic.Services.Database.Exceptions;
using Notelo.Logic.Services.Federations;
using ReactiveUI.SourceGenerators;

public partial class EditFederationViewModel : BaseViewModel
{
	private readonly IAlertService alertService;
	private readonly IAnalyticsService analyticsService;
	private readonly IFederationsService federationsService;
	private readonly INavigationService navigationService;
	private uint federationId;

	public EditFederationViewModel(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		alertService = serviceProvider.GetRequiredService<IAlertService>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		federationsService = serviceProvider.GetRequiredService<IFederationsService>();
		navigationService = serviceProvider.GetRequiredService<INavigationService>();
		Name = string.Empty;
		SaveCommand = CreateCommand(SaveAsync);
		CancelCommand = CreateCommand(navigationService.GoBackAsync);
	}

	[Reactive]
	public partial string Name { get; set; }

	public ReactiveCommand<RxVoid, RxVoid> SaveCommand { get; }
	public ReactiveCommand<RxVoid, RxVoid> CancelCommand { get; }

	public void SetData(FederationModel? federation)
	{
		federationId = federation?.Id ?? 0;
		Name = federation?.Name ?? string.Empty;
	}

	private async Task SaveAsync()
	{
		if (!ValidateControls())
			return;

		try
		{
			federationId = await federationsService.SaveAsync(new FederationModel(federationId, Name.Trim()));
			await navigationService.GoBackAsync();
		}
		catch (DbException exception)
		{
			analyticsService.SendError(exception);
			var message = exception.Error switch
			{
				DbErrorEnum.Duplicate => Text.DuplicateError,
				DbErrorEnum.NotFound => Text.LoadError,
				_ => Text.SaveError
			};
			await alertService.ShowToastAsync(message);
		}
		catch (Exception exception)
		{
			analyticsService.SendError(exception);
			await alertService.ShowToastAsync(Text.SaveError);
		}
	}
}
