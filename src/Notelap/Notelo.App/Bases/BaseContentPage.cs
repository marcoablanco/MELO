namespace Notelo.App.Bases;

using Notelo.App.Controls.Validations;
using Notelo.Logic.Services.Analytics;
using ReactiveUI.Maui;

public class BaseContentPage<TViewModel> : ReactiveContentPage<TViewModel>
	where TViewModel : BaseViewModel
{
	private readonly IAnalyticsService analyticsService;
	private readonly string pageName;

	protected BaseContentPage(IServiceProvider serviceProvider)
	{
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		ViewModel = serviceProvider.GetRequiredService<TViewModel>();

		pageName = GetType().Name;

		var app = Application.Current.EnsureNotNull();
		BackgroundColor = (Color)app.Resources["PageBackgroundColor"];
		this.WhenActivated(OnActivated);
	}

	public new TViewModel ViewModel
	{
		get => base.ViewModel!;
		set => base.ViewModel = value;
	}

	public void SetValidationControls(params IValidatableControl[] controls)
	{
		ViewModel.SetValidationControls(controls.ToList());
	}

	protected virtual void OnActivated(MultipleDisposable disposables)
	{
		ViewModel.OnActivated(disposables);
	}

	protected override async void OnAppearing()
	{
		try
		{
			base.OnAppearing();
			analyticsService.TrackPage(pageName);
			await ViewModel.OnAppearingAsync();
		}
		catch (Exception e)
		{
			analyticsService.SendError(e);
		}
	}

	protected override async void OnDisappearing()
	{
		try
		{
			base.OnDisappearing();
			await ViewModel.OnDisappearingAsync();
		}
		catch (Exception e)
		{
			analyticsService.SendError(e);
		}
	}
}