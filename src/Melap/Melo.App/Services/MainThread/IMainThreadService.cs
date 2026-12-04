namespace Melo.App.Services.MainThread;

public interface IMainThreadService
{
	Task InvokeAsync(Func<Task> action);
}
