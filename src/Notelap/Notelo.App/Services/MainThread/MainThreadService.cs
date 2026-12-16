namespace Notelo.App.Services.MainThread;

public class MainThreadService : IMainThreadService
{
	public Task EnqueueAsync(Func<Task> action)
	{
		var dispatcher = Application.Current?.Dispatcher
			?? throw new InvalidOperationException("The application dispatcher is unavailable.");
		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		var dispatched = dispatcher.Dispatch(() => _ = ExecuteAsync(action, completion));
		if (!dispatched)
			throw new InvalidOperationException("The action could not be dispatched to the UI thread.");

		return completion.Task;
	}

	public Task InvokeAsync(Func<Task> action)
	{
		return Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(action);
	}

	public Task<T> InvokeAsync<T>(Func<Task<T>> action)
	{
		return Microsoft.Maui.ApplicationModel.MainThread.InvokeOnMainThreadAsync(action);
	}

	private async Task ExecuteAsync(Func<Task> action, TaskCompletionSource completion)
	{
		try
		{
			await action();
			completion.SetResult();
		}
		catch (Exception exception)
		{
			completion.SetException(exception);
		}
	}
}
