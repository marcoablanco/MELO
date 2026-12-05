namespace Melo.App.Services.MainThread;

public class MainThreadService : IMainThreadService
{
	public Task InvokeAsync(Func<Task> action)
	{
		return Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(action);
	}

	public Task<T> InvokeAsync<T>(Func<Task<T>> action)
	{
		return Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(action);
	}
}
