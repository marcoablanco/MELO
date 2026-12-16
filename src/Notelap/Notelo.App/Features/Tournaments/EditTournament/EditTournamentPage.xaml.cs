namespace Notelo.App.Features.Tournaments.EditTournament;

using Notelo.Logic.Models;
using Notelo.Logic.Services.Analytics;
using System.Globalization;

public partial class EditTournamentPage
{
	private readonly IAnalyticsService analyticsService;
	private List<FederationModel> nationalFederations;

	public EditTournamentPage(IServiceProvider serviceProvider) : base(serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		nationalFederations = new List<FederationModel>();

		InitializeComponent();
		PckNationalFederation.ValidationRules = new List<Func<int, string>> { ValidateFederation };
	}

	protected override void OnActivated(MultipleDisposable disposables)
	{
		base.OnActivated(disposables);
		nationalFederations = ViewModel.NationalFederations;
		var federationNames = new List<string> { Strings.Text.NoNationalFederation };
		federationNames.AddRange(nationalFederations.Select(federation => federation.Name));
		PckNationalFederation.ItemsSource = federationNames;

		disposables.Add(ViewModel.WhenAnyValue(vm => vm.IsCreating)
								 .Subscribe(UpdateTitle, analyticsService.SendError));

		disposables.Add(this.Bind(ViewModel, vm => vm.Name, v => v.TxtName.Text));
		disposables.Add(this.Bind(ViewModel, vm => vm.StartDate, v => v.DtpStartDate.InputDate,
			date => date?.ToDateTime(TimeOnly.MinValue),
			date => date.HasValue ? DateOnly.FromDateTime(date.Value) : null));
		disposables.Add(this.Bind(ViewModel, vm => vm.EndDate, v => v.DtpEndDate.InputDate,
			date => date?.ToDateTime(TimeOnly.MinValue),
			date => date.HasValue ? DateOnly.FromDateTime(date.Value) : null));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.StartDate, v => v.DtpEndDate.ValidationParam,
			date => date?.ToDateTime(TimeOnly.MinValue)));
		disposables.Add(this.Bind(ViewModel, vm => vm.Location, v => v.TxtLocation.Text));
		BindNumber(disposables, TxtGameDuration,
			ViewModel.WhenAnyValue(vm => vm.GameDuration).Select(value => value?.TotalMinutes),
			ViewModel.SetGameDuration);
		BindNumber(disposables, TxtGameIncrement,
			ViewModel.WhenAnyValue(vm => vm.GameIncrement).Select(value => value?.TotalSeconds),
			ViewModel.SetGameIncrement);
		disposables.Add(this.Bind(ViewModel, vm => vm.IsFide, v => v.SwtIsFide.IsToggled));
		disposables.Add(this.Bind(ViewModel, vm => vm.NationalFederationId, v => v.PckNationalFederation.SelectedIndex,
			GetFederationIndex, GetFederation));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.IsFide, v => v.PckNationalFederation.ValidationParam,
			isFide => isFide));
		BindNumber(disposables, TxtNationalKFactor,
			ViewModel.WhenAnyValue(vm => vm.NationalKFactor).Select(value => (double?)value),
			ViewModel.SetNationalKFactor);
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.NationalFederationId, v => v.TxtNationalKFactor.IsEnabled,
			id => id.HasValue));

		disposables.Add(this.OneWayBind(ViewModel, vm => vm.SaveCommand, v => v.BtnDetail.Command));
		disposables.Add(this.OneWayBind(ViewModel, vm => vm.CancelCommand, v => v.BtnCancel.Command));

		SetValidationControls(TxtName, DtpStartDate, DtpEndDate, TxtLocation, TxtGameDuration, TxtGameIncrement, PckNationalFederation, TxtNationalKFactor);
	}

	private void UpdateTitle(bool isCreating)
	{
		Title = isCreating ? Strings.Text.CreateTitle : Strings.Text.EditTitle;
		LblTitle.Text = Title;
	}

	private void BindNumber(MultipleDisposable disposables, Controls.EntryControl control, IObservable<double?> values, Action<int?> update)
	{
		var updating = false;
		var initialText = true;
		disposables.Add(values.Subscribe(value =>
		{
			if (!updating)
			{
				updating = true;
				try
				{
					control.Text = value?.ToString(CultureInfo.CurrentUICulture) ?? string.Empty;
				}
				finally
				{
					updating = false;
				}
			}
		}, analyticsService.SendError));
		disposables.Add(control.WhenAnyValue(entry => entry.Text).Subscribe(text =>
		{
			if (initialText)
			{
				initialText = false;
				return;
			}
			if (updating)
				return;
			updating = true;
			try
			{
				update(text.ParseNonNegativeInteger());
			}
			finally
			{
				updating = false;
			}
		}, analyticsService.SendError));
	}

	private int GetFederationIndex(uint? federationId)
	{
		if (!federationId.HasValue)
			return 0;
		var index = nationalFederations.FindIndex(federation => federation.Id == federationId.Value);
		if (index < 0)
			throw new ArgumentOutOfRangeException(nameof(federationId), federationId, null);
		return index + 1;
	}

	private uint? GetFederation(int index)
	{
		uint? id = index <= 0 ? null : nationalFederations[index - 1].Id;
		if (id != ViewModel.NationalFederationId)
		{
			TxtNationalKFactor.Text = string.Empty;
			ViewModel.ChangeNationalFederation(id);
		}
		return id;
	}

	private string ValidateFederation(int index)
	{
		if (PckNationalFederation.ValidationParam is not true &&
			index <= 0)
			return Strings.Text.RatingSystemRequired;

		return string.Empty;
	}
}