namespace Melo.App.Services.MainThread;

public interface IMainThreadService
{
	Task InvokeAsync(Func<Task> action);

	Task<T> InvokeAsync<T>(Func<Task<T>> action);
}
