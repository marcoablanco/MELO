namespace Notelo.App.Services.MainThread;

public interface IMainThreadService
{
	Task EnqueueAsync(Func<Task> action);

	Task InvokeAsync(Func<Task> action);

	Task<T> InvokeAsync<T>(Func<Task<T>> action);
}
