namespace Melo.App.Bases;

using Microsoft.Extensions.Logging;
using ReactiveUI.SourceGenerators;

public abstract partial class BaseViewModel : ReactiveObject
{
	private readonly ILogger<BaseViewModel> logger;

	protected BaseViewModel(IServiceProvider serviceProvider)
	{
		logger = serviceProvider.GetRequiredService<ILogger<BaseViewModel>>();
		IsAppearing = false;
	}

	[Reactive]
	protected partial bool IsAppearing { get; private set; }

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
}