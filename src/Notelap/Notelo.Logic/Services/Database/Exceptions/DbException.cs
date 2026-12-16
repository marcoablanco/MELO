namespace Notelo.Logic.Services.Database.Exceptions;

public class DbException : Exception
{
	public DbException(DbErrorEnum error, string message) : base(message)
	{
		Error = error;
	}

	public DbException(DbErrorEnum error, string message, Exception innerException) : base(message, innerException)
	{
		Error = error;
	}

	public DbErrorEnum Error { get; }
}
