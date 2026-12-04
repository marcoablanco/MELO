namespace Melo.App.Services.MainThread;

public sealed class MainThreadService : IMainThreadService
{
	public Task InvokeAsync(Func<Task> action)
	{
		return Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(action);
	}
}
