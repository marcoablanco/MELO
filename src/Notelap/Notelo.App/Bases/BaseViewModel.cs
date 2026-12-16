namespace Notelo.App.Bases;

using Microsoft.Extensions.Logging;
using Notelo.App.Controls.Validations;
using Notelo.Logic.Services.Analytics;
using ReactiveUI.SourceGenerators;

public abstract partial class BaseViewModel : ReactiveObject
{
	private readonly ILogger<BaseViewModel> logger;
	private readonly IAnalyticsService analyticsService;
	private List<IValidatableControl> validationControls;

	protected BaseViewModel(IServiceProvider serviceProvider)
	{
		logger = serviceProvider.GetRequiredService<ILogger<BaseViewModel>>();
		analyticsService = serviceProvider.GetRequiredService<IAnalyticsService>();
		validationControls = new List<IValidatableControl>();
		IsAppearing = false;
	}

	[Reactive]
	protected partial bool IsAppearing { get; private set; }

	public void SetValidationControls(List<IValidatableControl> controls)
	{
		validationControls = controls;
	}

	public virtual Task OnAppearingAsync()
	{
		logger.LogDebug("Appearing.");
		IsAppearing = true;
		return Task.CompletedTask;
	}

	public virtual Task OnDisappearingAsync()
	{
		logger.LogDebug("Disappearing.");
		IsAppearing = false;
		return Task.CompletedTask;
	}

	public virtual void OnActivated(MultipleDisposable disposables)
	{
	}

	protected bool ValidateControls()
	{
		var allValid = true;
		foreach (var control in validationControls)
		{
			if (!control.ForceValidate())
				allValid = false;
		}
		return allValid;
	}

	protected ReactiveCommand<RxVoid, RxVoid> CreateCommand(Action action, IObservable<bool>? canExecute = null)
	{
		var command = ReactiveCommand.Create(action, canExecute);
		return LogCommandErrors(command);
	}

	protected ReactiveCommand<T, RxVoid> CreateCommand<T>(Action<T> action, IObservable<bool>? canExecute = null)
	{
		var command = ReactiveCommand.Create(action, canExecute);
		return LogCommandErrors(command);
	}

	protected ReactiveCommand<RxVoid, RxVoid> CreateCommand(Func<Task> action, IObservable<bool>? canExecute = null)
	{
		var command = ReactiveCommand.CreateFromTask(action, canExecute);
		return LogCommandErrors(command);
	}

	protected ReactiveCommand<T, RxVoid> CreateCommand<T>(Func<T, Task> action, IObservable<bool>? canExecute = null)
	{
		var command = ReactiveCommand.CreateFromTask(action, canExecute);
		return LogCommandErrors(command);
	}

	private ReactiveCommand<T, RxVoid> LogCommandErrors<T>(ReactiveCommand<T, RxVoid> command)
	{
		command.ThrownExceptions.Subscribe(exception => analyticsService.SendError(exception));

		return command;
	}
}